using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Zafuse
{
    internal class AnalyzerModule
    {
        private static readonly StringComparer Names = StringComparer.OrdinalIgnoreCase;
        internal const int MaxFiles = 256;
        internal const long MaxFileBytes = 16L * 1024 * 1024;
        internal const long MaxTotalBytes = 64L * 1024 * 1024;
        internal const int MaxLineChars = 65536;
        internal const int MaxTotalLines = 250000;
        internal const int MaxResultRows = 20000;
        internal const long MaxResultChars = 32L * 1024 * 1024;

        internal static List<string> EnumerateIniFiles(string folder, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var files = new List<string>();
            foreach (string path in Directory.EnumerateFiles(folder, "*.ini", SearchOption.TopDirectoryOnly))
            {
                token.ThrowIfCancellationRequested();
                if (!Names.Equals(Path.GetExtension(path), ".ini")) continue;
                if (files.Count >= MaxFiles) throw new AnalysisInputException(AnalysisMessage.InputLimit);
                files.Add(path);
            }
            files.Sort((a, b) => { int c = Names.Compare(a, b); return c != 0 ? c : StringComparer.Ordinal.Compare(a, b); });
            return files;
        }

        // Keep the section and key boundary unambiguous, even if either contains a dot or backslash.
        private static string Part(string text) => text.Replace(@"\", @"\\").Replace(".", @"\.");
        private static string Identity(string section, string key) => Part(section) + "." + Part(key);

        public enum AnalysisMessage
        {
            AnalysisFailed, EmptyValue, SyntaxError, FileIncomplete, NumberAmbiguous, InvalidSection,
            ExpectedAssignment, EmptyKey, FirstDefinition, InvalidEncoding, NullEncoding, FolderMissing,
            NoEntries, FileReadError, TwoFiles, EmptySomewhere, GlobalSection, EndOfFile, NoConsensus,
            MostCommonCount, CommentVariants, CommentCommon, BadPlaceholder, UnescapedBrace, MixedPrintf,
            UnexpectedQuote, UnclosedQuote, InputLimit, ReportTargetInvalid, ReportBusy
        }

        public sealed class AnalysisInputException : IOException
        {
            public AnalysisMessage MessageId { get; }
            public object Argument { get; }
            public AnalysisInputException(AnalysisMessage messageId, object argument = null) : base(messageId.ToString())
            {
                MessageId = messageId; Argument = argument;
            }
        }

        public struct ContentCounts : IEquatable<ContentCounts>
        {
            public int Placeholders, Punctuation, Quotes, Numbers;
            public string PlaceholderSignature, NumberSignature, PunctuationSignature;
            public AnalysisMessage? FormatIssue, QuoteIssue;
            public char QuoteToken;
            public bool Equals(ContentCounts other) =>
                Placeholders == other.Placeholders && Punctuation == other.Punctuation &&
                Quotes == other.Quotes && Numbers == other.Numbers &&
                PlaceholderSignature == other.PlaceholderSignature && NumberSignature == other.NumberSignature &&
                PunctuationSignature == other.PunctuationSignature && FormatIssue == other.FormatIssue && QuoteIssue == other.QuoteIssue && QuoteToken == other.QuoteToken;
            public override bool Equals(object obj) => obj is ContentCounts other && Equals(other);
            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    foreach (int count in new[] { Placeholders, Punctuation, Quotes, Numbers }) hash = hash * 31 + count;
                    foreach (var text in new[] { PlaceholderSignature, NumberSignature, PunctuationSignature })
                        hash = hash * 31 + (text == null ? 0 : StringComparer.Ordinal.GetHashCode(text));
                    return ((hash * 31 + FormatIssue.GetHashCode()) * 31 + QuoteIssue.GetHashCode()) * 31 + QuoteToken.GetHashCode();
                }
            }
        }

        private static bool IsEmptyValue(string value) => value.Length == 0 || value == "\"\"" || value == "''";

        public class IniEntry
        {
            public string Section { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public int Line { get; set; }
            public string FullKey => Identity(Section, Key);
        }

        public class IniIssue
        {
            public string File { get; }
            public int Line { get; }
            public string Key { get; }
            public string Kind { get; }
            public AnalysisMessage MessageId { get; }
            public object Argument { get; }
            public IniIssue(string file, int line, string key, string kind, AnalysisMessage messageId, object argument = null)
            {
                File = file; Line = line; Key = key; Kind = kind; MessageId = messageId; Argument = argument;
            }
        }

        private class CommentBlock
        {
            public int Line { get; set; }
            public List<string> Text { get; } = new List<string>();
        }

        public class TS_FileParser
        {
            public string Files { get; }
            public Dictionary<string, IniEntry> ByIdentity { get; } = new Dictionary<string, IniEntry>(Names);
            public List<IniEntry> Entries { get; } = new List<IniEntry>();
            public List<IniIssue> Issues { get; } = new List<IniIssue>();
            public int TotalLineCount { get; private set; }
            internal Dictionary<string, List<string>> CommentText { get; } = new Dictionary<string, List<string>>(Names);
            internal Dictionary<string, int> CommentLine { get; } = new Dictionary<string, int>(Names);

            public TS_FileParser(string filePath) : this(filePath, CancellationToken.None, MaxTotalLines, MaxFileBytes) { }

            internal TS_FileParser(string filePath, CancellationToken token, int remainingLines, long remainingBytes)
            {
                token.ThrowIfCancellationRequested();
                Files = Path.GetFileNameWithoutExtension(filePath);
                string text;
                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 65536, FileOptions.SequentialScan))
                {
                    long length = stream.Length;
                    if (length > MaxFileBytes || length > remainingBytes)
                        throw new AnalysisInputException(AnalysisMessage.InputLimit);
                    var bytes = new byte[checked((int)length)];
                    int offset = 0;
                    while (offset < bytes.Length)
                    {
                        token.ThrowIfCancellationRequested();
                        int read = stream.Read(bytes, offset, Math.Min(65536, bytes.Length - offset));
                        if (read == 0) throw new IOException();
                        offset += read;
                    }
                    if (stream.ReadByte() != -1 || stream.Length != length) throw new IOException();
                    text = Decode(bytes);
                }
                using (var reader = new StringReader(text))
                {
                    string section = "", raw;
                    bool unusableSection = false;
                    var pending = new CommentBlock();
                    while ((raw = reader.ReadLine()) != null)
                    {
                        token.ThrowIfCancellationRequested();
                        if (TotalLineCount >= remainingLines || raw.Length > MaxLineChars)
                            throw new AnalysisInputException(AnalysisMessage.InputLimit);
                        int lineNumber = ++TotalLineCount;
                        string line = raw.Trim();
                        if (line.Length == 0) continue;
                        if (line[0] == ';' || line[0] == '#')
                        {
                            if (pending.Text.Count == 0) pending.Line = lineNumber;
                            pending.Text.Add(line);
                            continue;
                        }
                        if (line[0] == '[')
                        {
                            int close = line.IndexOf(']');
                            string name = close > 0 ? line.Substring(1, close - 1).Trim() : "";
                            string tail = close > 0 ? line.Substring(close + 1).TrimStart() : "";
                            unusableSection = name.Length == 0 || name.IndexOf('[') >= 0 ||
                                (tail.Length > 0 && tail[0] != ';' && tail[0] != '#');
                            if (unusableSection) AddIssue(lineNumber, line, "Syntax", AnalysisMessage.InvalidSection);
                            else
                            {
                                section = name;
                                AttachComment("S:" + section, pending);
                            }
                            continue;
                        }
                        int equal = line.IndexOf('=');
                        if (equal < 0)
                        {
                            AddIssue(lineNumber, line, "Syntax", AnalysisMessage.ExpectedAssignment);
                            continue;
                        }
                        if (unusableSection) continue;
                        var entry = new IniEntry
                        {
                            Section = section,
                            Key = line.Substring(0, equal).Trim(),
                            Value = line.Substring(equal + 1).Trim(),
                            Line = lineNumber
                        };
                        if (entry.Key.Length == 0) { AddIssue(lineNumber, line, "Syntax", AnalysisMessage.EmptyKey); continue; }
                        string id = entry.FullKey;
                        if (ByIdentity.TryGetValue(id, out var first))
                        {
                            AddIssue(lineNumber, id, "Duplicate", AnalysisMessage.FirstDefinition, first.Line);
                        }
                        else
                        {
                            Entries.Add(entry);
                            ByIdentity.Add(id, entry);

                        }
                        AttachComment("K:" + id, pending);
                    }
                    AttachComment("EOF", pending);
                }
            }

            private void AddIssue(int line, string key, string kind, AnalysisMessage messageId, object argument = null) =>
                Issues.Add(new IniIssue(Files, line, key, kind, messageId, argument));

            private void AttachComment(string anchor, CommentBlock pending)
            {
                if (pending.Text.Count == 0) return;
                if (!CommentText.TryGetValue(anchor, out var existing))
                {
                    CommentText.Add(anchor, existing = new List<string>());
                    CommentLine.Add(anchor, pending.Line);
                }
                existing.AddRange(pending.Text);
                pending.Text.Clear();
            }

            private static string Decode(byte[] bytes)
            {
                Encoding encoding = new UTF8Encoding(false, true);
                int offset = 0;
                if (bytes.Length >= 4 && bytes[0] == 255 && bytes[1] == 254 && bytes[2] == 0 && bytes[3] == 0)
                { encoding = new UTF32Encoding(false, false, true); offset = 4; }
                else if (bytes.Length >= 4 && bytes[0] == 0 && bytes[1] == 0 && bytes[2] == 254 && bytes[3] == 255)
                { encoding = new UTF32Encoding(true, false, true); offset = 4; }
                else if (bytes.Length >= 3 && bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191) offset = 3;
                else if (bytes.Length >= 2 && bytes[0] == 255 && bytes[1] == 254)
                { encoding = new UnicodeEncoding(false, false, true); offset = 2; }
                else if (bytes.Length >= 2 && bytes[0] == 254 && bytes[1] == 255)
                { encoding = new UnicodeEncoding(true, false, true); offset = 2; }
                string text = encoding.GetString(bytes, offset, bytes.Length - offset);
                if (text.IndexOf('\0') >= 0) throw new AnalysisInputException(AnalysisMessage.NullEncoding);
                return text;
            }
        }

        public class TS_Comparer
        {
            public List<TS_FileParser> Parsers { get; } = new List<TS_FileParser>();
            public List<IniIssue> FileIssues { get; } = new List<IniIssue>();
            public bool CanCompare => Parsers.Count >= 2;
            public int? LineCountReference { get; private set; }
            private TS_FileParser Reference => Parsers.FirstOrDefault();
            private readonly Dictionary<string, List<string>> presence = new Dictionary<string, List<string>>(Names);
            private CancellationToken cancellation;

            public void LoadFolder(string folderPath, CancellationToken token)
            {
                cancellation = token;
                cancellation.ThrowIfCancellationRequested();
                Parsers.Clear(); FileIssues.Clear(); presence.Clear(); LineCountReference = null;
                if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
                    throw new AnalysisInputException(AnalysisMessage.FolderMissing, folderPath);
                long remainingBytes = MaxTotalBytes;
                int remainingLines = MaxTotalLines;
                foreach (string path in EnumerateIniFiles(folderPath, token))
                {
                    token.ThrowIfCancellationRequested();
                    var file = Path.GetFileNameWithoutExtension(path);
                    try
                    {
                        long advertised = new FileInfo(path).Length;
                        if (advertised > MaxFileBytes || advertised > remainingBytes)
                            throw new AnalysisInputException(AnalysisMessage.InputLimit);
                        remainingBytes -= advertised;
                        var parser = new TS_FileParser(path, token, remainingLines, advertised);

                        remainingLines -= parser.TotalLineCount;
                        if (parser.Entries.Count == 0)
                        {
                            FileIssues.AddRange(parser.Issues);
                            FileIssues.Add(new IniIssue(file, -1, file, "File", AnalysisMessage.NoEntries));
                            continue;
                        }
                        Parsers.Add(parser);
                        foreach (var entry in parser.Entries)
                        {
                            if (!presence.TryGetValue(entry.FullKey, out var files))
                                presence.Add(entry.FullKey, files = new List<string>());
                            files.Add(file);
                        }
                    }
                    catch (AnalysisInputException ex) when (ex.MessageId == AnalysisMessage.InputLimit) { throw; }
                    catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                        ex is DecoderFallbackException || ex is InvalidDataException)
                    {
                        var input = ex as AnalysisInputException;
                        var message = input?.MessageId ?? (ex is DecoderFallbackException ? AnalysisMessage.InvalidEncoding : AnalysisMessage.FileReadError);
                        FileIssues.Add(new IniIssue(file, -1, file, "File", message,
                            message == AnalysisMessage.FileReadError ? ex.Message : input?.Argument));
                    }
                }
                if (!CanCompare)
                    FileIssues.Add(new IniIssue("", -1, folderPath, "File", AnalysisMessage.TwoFiles));
            }

            public IEnumerable<IniIssue> GetIssues()
            {
                cancellation.ThrowIfCancellationRequested();
                foreach (var issue in FileIssues) yield return issue;
                foreach (var parser in Parsers)
                    foreach (var issue in parser.Issues) yield return issue;
                if (!CanCompare) yield break;
                // Empty values are legal INI. Report only a blank where another file gives the same key a value.
                var populated = new HashSet<string>(Parsers.SelectMany(p => p.Entries)
                    .Where(e => !IsEmptyValue(e.Value)).Select(e => e.FullKey), Names);
                foreach (var parser in Parsers)
                    foreach (var entry in parser.Entries)
                        if (IsEmptyValue(entry.Value) && populated.Contains(entry.FullKey))
                            yield return new IniIssue(parser.Files, entry.Line, entry.FullKey, "Empty", AnalysisMessage.EmptySomewhere);
            }

            public Dictionary<string, List<string>> GetMissingKeys()
            {
                cancellation.ThrowIfCancellationRequested();
                var result = new Dictionary<string, List<string>>(Names);
                if (!CanCompare) return result;
                foreach (var pair in presence)
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (pair.Value.Count == Parsers.Count) continue;
                    var present = new HashSet<string>(pair.Value, Names);
                    result.Add(pair.Key, Parsers.Select(p => p.Files).Where(file => !present.Contains(file)).ToList());
                }
                return result;
            }

            public Dictionary<string, Dictionary<string, int>> GetKeyLineNumbers()
            {
                cancellation.ThrowIfCancellationRequested();
                var result = new Dictionary<string, Dictionary<string, int>>(Names);
                foreach (var parser in Parsers.OrderBy(p => p == Reference ? 0 : 1))
                {
                    cancellation.ThrowIfCancellationRequested();
                    foreach (var entry in parser.Entries)
                    {
                        if (!result.TryGetValue(entry.FullKey, out var lines))
                            result.Add(entry.FullKey, lines = new Dictionary<string, int>(Names));
                        lines.Add(parser.Files, entry.Line);
                    }
                }
                return result;
            }

            public Dictionary<string, Dictionary<string, string[]>> GetSectionMismatches()
            {
                cancellation.ThrowIfCancellationRequested();
                var result = new Dictionary<string, Dictionary<string, string[]>>(Names);
                if (!CanCompare) return result;
                var locations = new Dictionary<string, Dictionary<string, HashSet<string>>>(Names);
                foreach (var parser in Parsers)
                {
                    foreach (var group in parser.Entries.GroupBy(e => e.Key, Names))
                    {
                        if (!locations.TryGetValue(group.Key, out var files))
                            locations.Add(group.Key, files = new Dictionary<string, HashSet<string>>(Names));
                        files.Add(parser.Files, new HashSet<string>(group.Select(e => e.Section), Names));
                    }
                }
                foreach (var pair in locations)
                {
                    cancellation.ThrowIfCancellationRequested();
                    var files = pair.Value;
                    var first = files.Values.First();
                    if (files.Values.All(s => s.SetEquals(first))) continue;
                    result.Add(pair.Key, files.ToDictionary(p => p.Key, p =>
                        p.Value.OrderBy(s => s, Names).ToArray(), Names));
                }
                return result;
            }

            public Dictionary<string, Dictionary<string, ContentCounts>> GetPlaceholderMismatches(bool chkPlc, bool chkPnc, bool chkQt, bool chkNum)
            {
                cancellation.ThrowIfCancellationRequested();
                var result = new Dictionary<string, Dictionary<string, ContentCounts>>(Names);
                if (!chkPlc && !chkPnc && !chkQt && !chkNum) return result;
                var values = new Dictionary<string, Dictionary<string, ContentCounts>>(Names);
                foreach (var parser in Parsers)
                {

                    foreach (var entry in parser.Entries)
                    {
                        if (!values.TryGetValue(entry.FullKey, out var counts))
                            values.Add(entry.FullKey, counts = new Dictionary<string, ContentCounts>(Names));
                        cancellation.ThrowIfCancellationRequested();
                        try
                        {
                            counts.Add(parser.Files, GetContentCounts(entry.Value, chkPlc, chkPnc, chkQt, chkNum, cancellation));
                        }
                        catch (RegexMatchTimeoutException)
                        {
                            throw new AnalysisInputException(AnalysisMessage.InputLimit);
                        }
                    }
                }
                foreach (var pair in values)
                {
                    cancellation.ThrowIfCancellationRequested();
                    var counts = pair.Value.Values;
                    var first = counts.First();
                    if (HasNumberMismatch(counts) || HasNumberAmbiguity(counts) || counts.Any(c => c.FormatIssue != null || c.QuoteIssue != null ||
                        c.PlaceholderSignature != first.PlaceholderSignature || c.PunctuationSignature != first.PunctuationSignature))
                        result.Add(pair.Key, pair.Value);
                }
                return result;
            }

            public Dictionary<string, int> GetLineCountDifferences()
            {
                cancellation.ThrowIfCancellationRequested();
                var result = new Dictionary<string, int>(Names);
                LineCountReference = null;
                if (!CanCompare) return result;
                var groups = Parsers.GroupBy(p => p.TotalLineCount).OrderByDescending(g => g.Count()).ToList();
                if (groups.Count == 1) return result;
                bool noConsensus = groups[0].Count() <= Parsers.Count / 2;
                int count = groups[0].Key;
                LineCountReference = noConsensus ? (int?)null : count;
                foreach (var parser in Parsers.Where(p => noConsensus || p.TotalLineCount != count))
                    result.Add(parser.Files, parser.TotalLineCount);
                return result;
            }

            public List<IniIssue> GetCommentIssues()
            {
                cancellation.ThrowIfCancellationRequested();
                var result = new List<IniIssue>();
                if (!CanCompare) return result;
                var anchors = Parsers.SelectMany(p => p.CommentText.Keys).Distinct(Names);
                foreach (var anchor in anchors)
                {
                    cancellation.ThrowIfCancellationRequested();
                    var variants = Parsers.GroupBy(p => p.CommentText.TryGetValue(anchor, out var block)
                        ? string.Join("\n", block.Select(NormalizeComment)) : "", StringComparer.Ordinal)
                        .OrderByDescending(g => g.Count()).ToList();
                    if (variants.Count == 1) continue;
                    string key = anchor == "EOF" ? null : anchor.Substring(2);
                    if (variants[0].Count() <= Parsers.Count / 2)
                    {
                        var locations = variants.Select(g => string.Join(", ", g.Select(p => p.Files +
                            (p.CommentLine.TryGetValue(anchor, out int line) ? ":" + line : ""))));
                        result.Add(new IniIssue("", -1, key, "Comment", AnalysisMessage.CommentVariants,
                            string.Join(" | ", locations)));
                        continue;
                    }
                    string baseline = string.Join(", ", variants[0].Select(p => p.Files));
                    foreach (var parser in variants.Skip(1).SelectMany(g => g))
                    {
                        int line = parser.CommentLine.TryGetValue(anchor, out int actualLine) ? actualLine : -1;
                        if (line == -1 && anchor.StartsWith("K:", StringComparison.Ordinal) &&
                            parser.ByIdentity.TryGetValue(anchor.Substring(2), out var entry)) line = entry.Line;
                        result.Add(new IniIssue(parser.Files, line, key, "Comment", AnalysisMessage.CommentCommon, baseline));
                    }
                }
                return result;
            }

            private static string NormalizeComment(string value)
            {
                return Regex.Replace(value.TrimStart(';', '#').Trim(), @"\s+", " ");
            }
        }

        private static readonly Regex Composite = new Regex(
            @"^(?<index>[0-9]+|[\p{L}_][\p{L}\p{Nd}_.-]*)(?:\s*,\s*(?<align>[+-]?[0-9]+))?(?<format>:[^{}]*)?$",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));

        private static bool TryComposite(string body, out string canonical)
        {
            canonical = null;
            var match = Composite.Match(body);
            if (!match.Success) return false;
            string key = match.Groups["index"].Value;
            if (key[0] >= '0' && key[0] <= '9')
            {
                if (!int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out int numeric)) return false;
                key = numeric.ToString(CultureInfo.InvariantCulture);
            }
            if (match.Groups["align"].Success)
            {
                if (!int.TryParse(match.Groups["align"].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int alignment))
                    return false;
                key += "," + alignment.ToString(CultureInfo.InvariantCulture);
            }
            canonical = "{" + key + match.Groups["format"].Value + "}";
            return true;
        }
        private static readonly Regex Printf = new Regex(
            @"\G%(?<position>[1-9][0-9]*\$)?[-+0#' ]*(?:[0-9]+|\*(?:[1-9][0-9]*\$)?)?(?:\.(?:[0-9]*|\*(?:[1-9][0-9]*\$)?))?(?:hh|ll|[hlLzjt])?[diouxXeEfFgGaAcspn]",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));
        private static readonly Regex NumberToken = new Regex(
            @"(?:(?<![\p{L}\p{M}\p{Nd}])[+\-\u2212])?\p{Nd}+(?:(?:[.,\u066B\u066C]\p{Nd}+)|(?:[\u00A0\u202F\u2009\u0027\u2019\u02BC]\p{Nd}{3}(?!\p{Nd})))*",
            RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));

        private struct FormatSpan
        {
            public int Start, Length;
            public FormatSpan(int start, int length) { Start = start; Length = length; }
        }

        private static ContentCounts GetContentCounts(string value, bool chkPlc, bool chkPnc, bool chkQt, bool chkNum, CancellationToken token)
        {
            var counts = new ContentCounts();
            var spans = new List<FormatSpan>();
            var reorderable = new List<string>();
            var printfSequence = new List<string>();
            bool positional = false, sequential = false;
            AnalysisMessage? issue = null;
            int occurrence = 0;
            for (int i = 0; i < value.Length;)
            {
                if ((i & 255) == 0) token.ThrowIfCancellationRequested();
                char c = value[i];
                if (i + 1 < value.Length && (c == '{' || c == '}' || c == '%') && value[i + 1] == c)
                {
                    spans.Add(new FormatSpan(i, 2));
                    i += 2;
                    continue;
                }
                if (c == '{')
                {
                    // Stop at the next opening brace; malformed nested text must
                    // not repeatedly allocate the same long suffix.
                    int end = i + 1;
                    while (end < value.Length && value[end] != '}' && value[end] != '{') end++;
                    if (end < value.Length && value[end] == '}' &&
                        TryComposite(value.Substring(i + 1, end - i - 1), out string canonical))
                    {
                        spans.Add(new FormatSpan(i, end - i + 1));
                        reorderable.Add(canonical);
                        occurrence++;
                        i = end + 1;
                        continue;
                    }
                    if (issue == null) issue = AnalysisMessage.BadPlaceholder;
                }
                else if (c == '}')
                {
                    if (issue == null) issue = AnalysisMessage.UnescapedBrace;
                }
                else if (c == '%')
                {
                    var match = Printf.Match(value, i);
                    // A blank before a word is usually a literal percent in translations, not the printf space flag.
                    // An actual space-flag token is still accepted when it ends at a token boundary.
                    if (match.Success && !(i + 1 < value.Length && char.IsWhiteSpace(value[i + 1]) &&
                        i + match.Length < value.Length && char.IsLetter(value[i + match.Length])))
                    {
                        spans.Add(new FormatSpan(i, match.Length));
                        if (match.Groups["position"].Success)
                        {
                            positional = true;
                            reorderable.Add(match.Value);
                            if (Regex.IsMatch(match.Value, @"\*(?![1-9][0-9]*\$)")) sequential = true;
                        }
                        else
                        {
                            sequential = true;
                            printfSequence.Add(match.Value);
                        }
                        occurrence++;
                        i += match.Length;
                        continue;
                    }
                }
                i++;
            }
            if (positional && sequential && issue == null) issue = AnalysisMessage.MixedPrintf;
            if (chkPlc)
            {
                counts.Placeholders = occurrence;
                counts.PlaceholderSignature = string.Join(" · ", reorderable.OrderBy(s => s, StringComparer.Ordinal)
                    .Select(s => s.Replace("·", "\\u00B7")).Concat(printfSequence));
                counts.FormatIssue = issue;
            }
            var unmasked = value.ToCharArray();
            foreach (var span in spans)
                for (int j = span.Start; j < span.Start + span.Length; j++) unmasked[j] = ' ';
            if (chkPnc)
            {
                var tokens = new List<string>();
                var consumed = new HashSet<int>();
                foreach (var span in spans)
                {
                    int before = span.Start - 1, after = span.Start + span.Length;
                    while (before >= 0 && char.IsWhiteSpace(value[before])) before--;
                    while (after < value.Length && char.IsWhiteSpace(value[after])) after++;
                    if (before >= 0 && IsStructuralPunctuation(unmasked[before]) && consumed.Add(before)) tokens.Add(unmasked[before].ToString());
                    if (after < value.Length && IsStructuralPunctuation(unmasked[after]) && consumed.Add(after)) tokens.Add(unmasked[after].ToString());
                }
                counts.Punctuation = tokens.Count;
                counts.PunctuationSignature = string.Join(" ", tokens.OrderBy(s => s, StringComparer.Ordinal));
            }
            if (chkNum)
            {
                var numbers = NumberToken.Matches(AsciiDigits(unmasked)).Cast<Match>().Select(m => NormalizeNumber(m.Value)).ToArray();
                counts.Numbers = numbers.Length;
                counts.NumberSignature = string.Join(" · ", numbers);
            }
            if (chkQt)
            {
                counts.QuoteIssue = GetQuoteIssue(value, unmasked, token, out counts.QuoteToken);
                counts.Quotes = counts.QuoteIssue == null ? 0 : 1;
            }
            return counts;
        }

        private static string AsciiDigits(char[] text)
        {
            var source = new string(text);
            var result = new StringBuilder(text.Length);
            for (int i = 0; i < source.Length;)
            {
                int width = char.IsSurrogatePair(source, i) ? 2 : 1;
                int digit = CharUnicodeInfo.GetDecimalDigitValue(source, i);
                if (digit >= 0) result.Append((char)('0' + digit));
                else if (source[i] == '\uFF0E') result.Append('.');
                else if (source[i] == '\uFF0C') result.Append(',');
                else result.Append(source, i, width);
                i += width;
            }
            return result.ToString();
        }

        // Unknown decimal conventions can yield more than one reading (for example 1.234).
        // Only report a definite difference if no reading is shared by every translation at that position.
        internal static bool HasNumberMismatch(IEnumerable<ContentCounts> values)
        {
            var columns = values.Select(v => string.IsNullOrEmpty(v.NumberSignature) ? new string[0] :
                v.NumberSignature.Split(new[] { " · " }, StringSplitOptions.None)).ToArray();
            if (columns.Length < 2) return false;
            if (columns.Skip(1).Any(c => c.Length != columns[0].Length)) return true;
            for (int i = 0; i < columns[0].Length; i++)
            {
                var common = new HashSet<string>(columns[0][i].Split('/'), StringComparer.Ordinal);
                foreach (var column in columns.Skip(1)) common.IntersectWith(column[i].Split('/'));
                if (common.Count == 0) return true;
            }
            return false;
        }

        internal static bool HasNumberAmbiguity(IEnumerable<ContentCounts> values)
        {
            var signatures = values.Select(v => v.NumberSignature ?? "").Distinct(StringComparer.Ordinal).ToArray();
            return signatures.Length > 1 && signatures.Any(s => s.IndexOf('/') >= 0) && !HasNumberMismatch(values);
        }

        private static string NormalizeNumber(string number)
        {
            bool negative = number[0] == '-' || number[0] == '\u2212';
            string raw = number.TrimStart('+', '-', '\u2212');
            raw = raw.Replace("\u066C", "").Replace("\u00A0", "").Replace("\u202F", "").Replace("\u2009", "")
                .Replace("'", "").Replace("\u2019", "").Replace("\u02BC", "");
            string sign = negative ? "-" : "";
            if (raw.IndexOf('\u066B') >= 0)
                return CanonicalNumber(raw.Replace(".", "").Replace(",", "").Replace('\u066B', '.'), negative);

            int dots = raw.Count(c => c == '.'), commas = raw.Count(c => c == ',');
            if (dots + commas == 0) return CanonicalNumber(raw, negative);
            char last = raw.LastIndexOf('.') > raw.LastIndexOf(',') ? '.' : ',';
            char other = last == '.' ? ',' : '.';
            int split = raw.LastIndexOf(last);
            string integer = raw.Substring(0, split);
            string fractional = raw.Substring(split + 1);


            if (dots > 0 && commas > 0)
            {
                if (raw.Count(c => c == last) != 1 || !ValidGroups(integer, other)) return sign + raw;
                return CanonicalNumber(integer.Replace(other.ToString(), "") + "." + fractional, negative);
            }
            bool grouped = ValidGroups(raw, last);
            if (dots + commas > 1)
            {
                if (grouped) return CanonicalNumber(raw.Replace(last.ToString(), ""), negative);
                return sign + raw; // Preserve version-like forms rather than converting them to a different number.
            }
            string decimalValue = CanonicalNumber(integer + "." + fractional, negative);
            if (grouped)
            {
                string groupValue = CanonicalNumber(raw.Replace(last.ToString(), ""), negative);
                if (decimalValue != groupValue) return decimalValue + "/" + groupValue;
            }
            return decimalValue;
        }

        private static bool ValidGroups(string value, char separator)
        {
            if (value.IndexOf(separator) < 0) return value.All(c => c >= '0' && c <= '9');
            string[] groups = value.Split(separator);
            if (groups.Any(g => g.Length == 0 || g.Any(c => c < '0' || c > '9'))) return false;
            return CheckGroupSizes(groups, new[] { 3 }) || CheckGroupSizes(groups, new[] { 3, 2 });
        }

        private static bool CheckGroupSizes(string[] groups, int[] sizes)
        {
            int index = 0;
            for (int i = groups.Length - 1; i > 0; i--)
            {
                int size = sizes[index];
                if (size == 0 || groups[i].Length != size) return false;
                if (index + 1 < sizes.Length) index++;
            }
            return sizes[index] == 0 || groups[0].Length <= sizes[index];
        }

        private static string CanonicalNumber(string raw, bool negative)
        {
            string[] pieces = raw.Split('.');
            if (pieces.Length > 2 || pieces.Any(p => p.Length == 0 || p.Any(c => c < '0' || c > '9')))
                return (negative ? "-" : "") + raw;
            string whole = pieces[0].TrimStart('0');
            if (whole.Length == 0) whole = "0";
            string fraction = pieces.Length == 2 ? pieces[1].TrimEnd('0') : "";
            return (negative && (whole != "0" || fraction.Length != 0) ? "-" : "") +
                whole + (fraction.Length == 0 ? "" : "." + fraction);
        }

        private static UnicodeCategory CategoryAt(string text, int index)
        {
            if (index < 0 || index >= text.Length) return UnicodeCategory.OtherNotAssigned;
            if (index > 0 && char.IsLowSurrogate(text[index]) && char.IsHighSurrogate(text[index - 1])) index--;
            return CharUnicodeInfo.GetUnicodeCategory(text, index);
        }

        private static bool IsWord(string text, int index)
        {
            var category = CategoryAt(text, index);
            return category == UnicodeCategory.UppercaseLetter || category == UnicodeCategory.LowercaseLetter ||
                category == UnicodeCategory.TitlecaseLetter || category == UnicodeCategory.ModifierLetter ||
                category == UnicodeCategory.OtherLetter || category == UnicodeCategory.NonSpacingMark ||
                category == UnicodeCategory.SpacingCombiningMark || category == UnicodeCategory.EnclosingMark;
        }

        private static bool IsGroupingApostrophe(string text, int index)
        {
            if (CategoryAt(text, index - 1) != UnicodeCategory.DecimalDigitNumber) return false;
            int next = index + 1;
            for (int i = 0; i < 3; i++)
            {
                if (CategoryAt(text, next) != UnicodeCategory.DecimalDigitNumber) return false;
                next += char.IsSurrogatePair(text, next) ? 2 : 1;
            }
            return CategoryAt(text, next) != UnicodeCategory.DecimalDigitNumber;
        }

        private static AnalysisMessage? GetQuoteIssue(string value, char[] unmasked, CancellationToken cancellation, out char token)
        {
            token = '\0';
            var stack = new Stack<char>();
            Dictionary<char, List<(int Index, bool Closes)>> lookahead = null;
            for (int i = 0; i < value.Length; i++)
            {
                if ((i & 255) == 0) cancellation.ThrowIfCancellationRequested();
                char c = unmasked[i];
                if (!QuoteChars.Contains(c)) continue;
                int slashes = 0;
                for (int j = i - 1; j >= 0 && value[j] == '\\'; j--) slashes++;
                if ((slashes & 1) != 0) continue;
                if ((c == '\'' || c == '\u2019') && IsGroupingApostrophe(value, i)) continue;
                char prev = i > 0 ? value[i - 1] : '\0';
                char next = i + 1 < value.Length ? value[i + 1] : '\0';
                if ((c == '\'' || c == '\u2019' || c == '\u2018') && IsWord(value, i - 1))
                {
                    // A quote may attach directly to a word suffix. Inside an open pair,
                    // honor that closer unless there is another closing quote ahead (e.g. 'don't stop').
                    if (IsWord(value, i + 1) && (stack.Count == 0 ||
                        !Closes(stack.Peek(), c) || HasLaterCloser(value, unmasked, i + 1, stack.Peek(), cancellation, ref lookahead))) continue;
                    if (next == '{' || next == '%')
                    {
                        int end = i + 1;
                        while (end < value.Length && unmasked[end] == ' ' && !char.IsWhiteSpace(value[end])) end++;
                        bool explicitlyQuoted = end > i + 1 && end < value.Length && Closes(c == '\u2019' ? '\u2018' : c, unmasked[end]);
                        bool latin = (prev >= 'A' && prev <= 'Z') || (prev >= 'a' && prev <= 'z') || (prev >= '\u00C0' && prev <= '\u024F');
                        if (latin && !explicitlyQuoted) continue;
                    }
                }
                if (stack.Count != 0 && Closes(stack.Peek(), c))
                {
                    stack.Pop();
                    continue;
                }
                // A trailing possessive apostrophe is not a missing quotation mark, unless a single quote is already open.
                if ((c == '\'' || c == '\u2019') && IsWord(value, i - 1) && !stack.Any(q => q == '\'' || q == '\u2018' || q == '\u201A') &&
                    (prev == 's' || prev == 'S') && (next == '\0' || char.IsWhiteSpace(next) || char.IsPunctuation(next))) continue;
                if (QuoteOpeners.Contains(c)) stack.Push(c);
                else { token = c; return AnalysisMessage.UnexpectedQuote; }
            }
            if (stack.Count == 0) return null;
            token = stack.Peek();
            return AnalysisMessage.UnclosedQuote;
        }

        private static bool HasLaterCloser(string value, char[] unmasked, int start, char opener, CancellationToken cancellation,
            ref Dictionary<char, List<(int Index, bool Closes)>> cache)
        {
            if (cache == null) cache = new Dictionary<char, List<(int Index, bool Closes)>>();
            if (!cache.TryGetValue(opener, out var decisions))
            {
                // Build the decisive positions once per opener, then look up the
                // nearest decision. Long apostrophe-heavy quotations remain bounded.
                decisions = new List<(int Index, bool Closes)>();
                for (int j = 0; j < unmasked.Length; j++)
                {
                    if ((j & 255) == 0) cancellation.ThrowIfCancellationRequested();
                    char candidate = unmasked[j];
                    if (!Closes(opener, candidate)) continue;
                    int escapes = 0;
                    for (int k = j - 1; k >= 0 && value[k] == '\\'; k--) escapes++;
                    if ((escapes & 1) != 0 || IsGroupingApostrophe(value, j)) continue;
                    bool left = IsWord(value, j - 1), right = IsWord(value, j + 1);
                    if (!left && right) decisions.Add((j, false));
                    else if (j > 0 && !char.IsWhiteSpace(unmasked[j - 1]) && !right) decisions.Add((j, true));
                }
                cache.Add(opener, decisions);
            }
            int low = 0, high = decisions.Count;
            while (low < high)
            {
                int mid = low + (high - low) / 2;
                if (decisions[mid].Index < start) low = mid + 1;
                else high = mid;
            }
            return low < decisions.Count && decisions[low].Closes;
        }
        private const string QuoteOpeners = "'\"\u00AB\u00BB\u2018\u201A\u201C\u201D\u201E\u201F\u2039\u203A\u3008\u300A\u300C\u300E\u301D";
        private const string QuoteChars = QuoteOpeners + "\u2019\u3009\u300B\u300D\u300F\u301E\u301F";
        private static bool Closes(char open, char close)
        {
            switch (open)
            {
                case '\'': return close == '\'';
                case '"': return close == '"';
                case '\u00AB': return close == '\u00BB';
                case '\u00BB': return close == '\u00AB';
                case '\u2039': return close == '\u203A';
                case '\u203A': return close == '\u2039';
                case '\u2018': return close == '\u2019';
                case '\u201A': return close == '\u2018' || close == '\u2019';
                case '\u201C': return close == '\u201D';
                case '\u201D': return close == '\u201D' || close == '\u201C';
                case '\u201E': return close == '\u201C' || close == '\u201D';
                case '\u201F': return close == '\u201D';
                case '\u3008': return close == '\u3009';
                case '\u300A': return close == '\u300B';
                case '\u300C': return close == '\u300D';
                case '\u300E': return close == '\u300F';
                case '\u301D': return close == '\u301E' || close == '\u301F';
                default: return false;
            }
        }
        private static bool IsStructuralPunctuation(char c) => @"/\|_=@&<>*[]".Contains(c);
    }
}

