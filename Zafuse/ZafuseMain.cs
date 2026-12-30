// ======================================================================================================
// Zafuse - Multi INI File Content Analysis Software
// © Copyright 2025-2027, Eray Türkay.
// Publisher: Türkaysoft
// Project Type: Open Source
// License: MIT License
// Website: https://turkaysoft.com
// GitHub: https://github.com/turkaysoft/zafuse
// ======================================================================================================

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSUpdaterIntegration;
using Zafuse.Properties;
// TS Modules
using static Zafuse.AnalyzerModule;
using static Zafuse.TSModules;

namespace Zafuse
{
    public partial class ZafuseMain : Form
    {
        public ZafuseMain()
        {
            InitializeComponent();
            //
            caPlaceholders.Click += async (s, e) => { caPlaceholders.Checked = !caPlaceholders.Checked; await RenderResults(); Analysis_mode_settings(); };
            caPunctuationMarks.Click += async (s, e) => { caPunctuationMarks.Checked = !caPunctuationMarks.Checked; await RenderResults(); Analysis_mode_settings(); };
            caNailSigns.Click += async (s, e) => { caNailSigns.Checked = !caNailSigns.Checked; await RenderResults(); Analysis_mode_settings(); };
            caNumbers.Click += async (s, e) => { caNumbers.Checked = !caNumbers.Checked; await RenderResults(); Analysis_mode_settings(); };
            caCommentLines.Click += async (s, e) => { caCommentLines.Checked = !caCommentLines.Checked; await RenderResults(); Analysis_mode_settings(); };
            // LANGUAGE SET TAGS
            // ==================
            arabicToolStripMenuItem.Tag = "ar";
            chineseToolStripMenuItem.Tag = "zh";
            englishToolStripMenuItem.Tag = "en";
            dutchToolStripMenuItem.Tag = "nl";
            frenchToolStripMenuItem.Tag = "fr";
            germanToolStripMenuItem.Tag = "de";
            hindiToolStripMenuItem.Tag = "hi";
            italianToolStripMenuItem.Tag = "it";
            japaneseToolStripMenuItem.Tag = "ja";
            koreanToolStripMenuItem.Tag = "ko";
            polishToolStripMenuItem.Tag = "pl";
            portugueseToolStripMenuItem.Tag = "pt";
            russianToolStripMenuItem.Tag = "ru";
            spanishToolStripMenuItem.Tag = "es";
            turkishToolStripMenuItem.Tag = "tr";
            // LANGUAGE SET EVENTS
            // ==================
            arabicToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            chineseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            englishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            dutchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            frenchToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            germanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            hindiToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            italianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            japaneseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            koreanToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            polishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            portugueseToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            russianToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            spanishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            turkishToolStripMenuItem.Click += LanguageToolStripMenuItem_Click;
            // DYNAMIC THEME LISTENER
            // ==================
            SystemEvents.UserPreferenceChanged += SystemEvents_UserPreferenceChanged;
        }
        // GLOBAL VARIABLES
        // ======================================================================================================
        public static string lang, lang_path;
        public static int theme, themeSystem;
        // VARIABLES
        // ======================================================================================================
        private int startup_status;
        // MAIN PROCCESS FIELDS
        // ======================================================================================================
        private int _analysisVersion;
        private string _completedAnalysisPath;
        private bool _exportInProgress, _folderAddInProgress;
        private CancellationTokenSource _analysisCancellation;
        private readonly Dictionary<string, string> LangPaths = new Dictionary<string, string>();
        private readonly Dictionary<string, string> ManuelLangPaths = new Dictionary<string, string>();
        private readonly SemaphoreSlim _renderSemaphore = new SemaphoreSlim(1, 1);
        private bool _suppressSelectionChanged = false;
        private bool _isSelectionProcessing = false;
        private string selectedProccessPath = null;
        // ======================================================================================================
        // UI COLORS
        private static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
        // HEADER SETTINGS
        // ======================================================================================================
        private class HeaderMenuColors : ToolStripProfessionalRenderer
        {
            public HeaderMenuColors() : base(new HeaderColors()) { }
            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = header_colors[1]; base.OnRenderArrow(e); }
            protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float dpiScale = TSDpiHelper.Scale(g.DpiX);
                Rectangle rect = e.ImageRectangle;
                using (Pen anti_alias_pen = new Pen(header_colors[2], 2.2f * dpiScale))
                {
                    anti_alias_pen.StartCap = LineCap.Round;
                    anti_alias_pen.EndCap = LineCap.Round;
                    anti_alias_pen.LineJoin = LineJoin.Round;
                    PointF p1 = new PointF(rect.Left + rect.Width * 0.18f, rect.Top + rect.Height * 0.52f);
                    PointF p2 = new PointF(rect.Left + rect.Width * 0.38f, rect.Top + rect.Height * 0.72f);
                    PointF p3 = new PointF(rect.Left + rect.Width * 0.78f, rect.Top + rect.Height * 0.28f);
                    g.DrawLines(anti_alias_pen, new[] { p1, p2, p3 });
                }
            }
        }
        private class HeaderColors : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin => header_colors[0];
            public override Color MenuStripGradientEnd => header_colors[0];
            public override Color MenuItemSelected => header_colors[0];
            public override Color ToolStripDropDownBackground => header_colors[0];
            public override Color ImageMarginGradientBegin => header_colors[0];
            public override Color ImageMarginGradientEnd => header_colors[0];
            public override Color ImageMarginGradientMiddle => header_colors[0];
            public override Color MenuItemSelectedGradientBegin => header_colors[0];
            public override Color MenuItemSelectedGradientEnd => header_colors[0];
            public override Color MenuItemPressedGradientBegin => header_colors[0];
            public override Color MenuItemPressedGradientMiddle => header_colors[0];
            public override Color MenuItemPressedGradientEnd => header_colors[0];
            public override Color MenuItemBorder => header_colors[0];
            public override Color CheckBackground => header_colors[0];
            public override Color ButtonSelectedBorder => header_colors[0];
            public override Color CheckSelectedBackground => header_colors[0];
            public override Color CheckPressedBackground => header_colors[0];
            public override Color MenuBorder => header_colors[0];
            public override Color SeparatorLight => header_colors[1];
            public override Color SeparatorDark => header_colors[1];
        }
        // LOAD SOFTWARE SETTINGS
        // ======================================================================================================
        private void RunSoftwareEngine()
        {
            try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
            HeaderMenu.Cursor = Cursors.Hand;
            //
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, SelDGV, new object[] { true });
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, MainDGV, new object[] { true });
            //
            // THEME - LANG - STARTUP - HIDIN MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
            //
            string lang_mode = software_read_settings.TSReadSettings(ts_settings_container, "LanguageStatus");
            var languageFiles = new Dictionary<string, (object langResource, ToolStripMenuItem menuItem, bool fileExists)>{
                { "ar", (ts_lang_ar, arabicToolStripMenuItem, File.Exists(ts_lang_ar)) },
                { "zh", (ts_lang_zh, chineseToolStripMenuItem, File.Exists(ts_lang_zh)) },
                { "en", (ts_lang_en, englishToolStripMenuItem, File.Exists(ts_lang_en)) },
                { "nl", (ts_lang_nl, dutchToolStripMenuItem, File.Exists(ts_lang_nl)) },
                { "fr", (ts_lang_fr, frenchToolStripMenuItem, File.Exists(ts_lang_fr)) },
                { "de", (ts_lang_de, germanToolStripMenuItem, File.Exists(ts_lang_de)) },
                { "hi", (ts_lang_hi, hindiToolStripMenuItem, File.Exists(ts_lang_hi)) },
                { "it", (ts_lang_it, italianToolStripMenuItem, File.Exists(ts_lang_it)) },
                { "ja", (ts_lang_ja, japaneseToolStripMenuItem, File.Exists(ts_lang_ja)) },
                { "ko", (ts_lang_ko, koreanToolStripMenuItem, File.Exists(ts_lang_ko)) },
                { "pl", (ts_lang_pl, polishToolStripMenuItem, File.Exists(ts_lang_pl)) },
                { "pt", (ts_lang_pt, portugueseToolStripMenuItem, File.Exists(ts_lang_pt)) },
                { "ru", (ts_lang_ru, russianToolStripMenuItem, File.Exists(ts_lang_ru)) },
                { "es", (ts_lang_es, spanishToolStripMenuItem, File.Exists(ts_lang_es)) },
                { "tr", (ts_lang_tr, turkishToolStripMenuItem, File.Exists(ts_lang_tr)) },
            };
            foreach (var langLoader in languageFiles) { langLoader.Value.menuItem.Enabled = langLoader.Value.fileExists; }
            if (string.IsNullOrEmpty(lang_mode) || !languageFiles.TryGetValue(lang_mode, out var savedLanguage) || !savedLanguage.fileExists) lang_mode = "en";
            var (langResource, selectedMenuItem, _) = languageFiles[lang_mode];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int str_status) && (str_status == 0 || str_status == 1) ? str_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
            //
            string analysis_status = software_read_settings.TSReadSettings(ts_settings_container, "AnalysisStatus");
            var selectedItems = analysis_status?.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries) ?? new string[0];
            caPlaceholders.Checked = selectedItems.Contains("Placeholders");
            caPunctuationMarks.Checked = selectedItems.Contains("Punctuation");
            caNailSigns.Checked = selectedItems.Contains("NailSigns");
            caNumbers.Checked = selectedItems.Contains("Numbers");
            caCommentLines.Checked = selectedItems.Contains("CommentLines");
        }
        // TOOLTIP SETTINGS
        // ======================================================================================================
        private void MainToolTip_Draw(object sender, DrawToolTipEventArgs e) { e.DrawBackground(); e.DrawBorder(); e.DrawText(); }
        // DPI SCALING
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            try
            {
                TSDpiHelper.ScaleDataGridView(SelDGV, new[] { 85, -1, 75, 120 }, 32, 5);
                TSDpiHelper.ScaleDataGridView(MainDGV, new[] { 65, 150, 200, -1 }, 32, 5);
                TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
                int pad = TSDpiHelper.ScalePx(5, this.DeviceDpi);
                foreach (var tableMod in new[] { SelDGV, MainDGV })
                {
                    if (tableMod == null || tableMod.IsDisposed) continue;
                    foreach (DataGridViewColumn columnPadding in tableMod.Columns)
                    {
                        columnPadding.DefaultCellStyle.Padding = new Padding(pad);
                    }
                }
            }
            catch { }
        }
        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            try
            {
                this.SuspendLayout();
                ApplyDpiScaling();
                if (e.DeviceDpiNew != e.DeviceDpiOld)
                    Theme_engine(theme);
                this.ResumeLayout(true);
                this.PerformLayout();
                this.Invalidate(true);
            }
            catch { }
        }
        // LOAD
        // ====================================================================================================== 
        private async void ZafuseMain_Load(object sender, EventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            // LAUNCH PROCESS 
            // ====================================
            RunSoftwareEngine();
            // SETUP DGV
            // ====================================
            SetupDGV();
            await PreloadLangFilePaths();
            if (IsDisposed || Disposing) return;
            // LOAD DATA
            // ====================================
            await RenderResults();
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
        }
        // SETUP SEL DGV
        // ====================================================================================================== 
        private void SetupDGV()
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            //
            SelDGV.Columns.Clear();
            SelDGV.Columns.Add("Name", software_lang.TSReadLangs("ZafuseMain", "zm_s_name"));
            SelDGV.Columns.Add("Path", software_lang.TSReadLangs("ZafuseMain", "zm_s_path"));
            SelDGV.Columns.Add("IniCount", software_lang.TSReadLangs("ZafuseMain", "zm_s_count"));
            SelDGV.Columns.Add("TotalSize", software_lang.TSReadLangs("ZafuseMain", "zm_s_size"));
            foreach (DataGridViewColumn SelDGV_Column in SelDGV.Columns) SelDGV_Column.SortMode = DataGridViewColumnSortMode.NotSortable;

            //
            MainDGV.Columns.Clear();
            MainDGV.Columns.Add("Line", software_lang.TSReadLangs("ZafuseMain", "zm_h_row"));
            MainDGV.Columns.Add("Type", software_lang.TSReadLangs("ZafuseMain", "zm_h_error_type"));
            MainDGV.Columns.Add("Key", software_lang.TSReadLangs("ZafuseMain", "zm_h_key_section"));
            MainDGV.Columns.Add("Details", software_lang.TSReadLangs("ZafuseMain", "zm_h_detailed_analysis"));
            MainDGV.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            foreach (DataGridViewColumn MainDGV_Column in MainDGV.Columns) MainDGV_Column.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            ApplyDpiScaling();
        }
        // HELPERS
        // ======================================================================================================
        public class LangFolderItem
        {
            public string Name { get; set; }
            public string Path { get; set; }
            public int IniCount { get; set; }
            public double TotalSizeBytes { get; set; }
        }
        private static string NormalizeFolderPath(string folderPath)
        {
            string full = Path.GetFullPath(folderPath);
            string root = Path.GetPathRoot(full);
            return string.Equals(full, root, StringComparison.OrdinalIgnoreCase) ? root :
                full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
        private static string FolderDisplayName(string path)
        {
            string trimmed = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string name = Path.GetFileName(trimmed);
            return string.IsNullOrWhiteSpace(name) ? trimmed : name;
        }
        private void GetIniStats(string folderPath, out int iniCount, out double totalBytes)
        {
            var files = EnumerateIniFiles(folderPath, CancellationToken.None);
            long size = 0;
            foreach (var file in files)
            {
                long length = new FileInfo(file).Length;
                if (length > MaxFileBytes || size > MaxTotalBytes - length)
                    throw new AnalysisInputException(AnalysisMessage.InputLimit);
                size += length;
            }
            iniCount = files.Count;
            totalBytes = size;
        }
        private async Task PreloadLangFilePaths()
        {
            _suppressSelectionChanged = true;
            BtnAddFolder.Enabled = BtnRemoveFolder.Enabled = false;
            SelDGV.Rows.Clear();
            LangPaths.Clear();
            try
            {
                var items = await Task.Run(() =>
                {
                    Dictionary<string, string> paths = new Dictionary<string, string>{
                        { "Astel", @"E:\TSApps\Astel\bin\x64\Release\a_langs" },
                        { "Encryphix", @"E:\TSApps\Encryphix\bin\x64\Release\e_langs" },
                        { "Glow", @"E:\TSApps\Glow\bin\x64\Release\g_langs" },
                        { "VCardix", @"E:\TSApps\VCardix\bin\x64\Release\vc_langs" },
                        { "Vimera", @"E:\TSApps\Vimera\bin\x64\Release\v_langs" },
                        { "Walpa", @"E:\TSApps\Walpa\bin\x64\Release\w_langs" },
                        { "Yamira", @"E:\TSApps\Yamira\bin\x64\Release\y_langs" },
                        { "Zafuse", @"E:\TSApps\Zafuse\bin\x64\Release\z_langs" },
                    };
                    if (!Program.debug_mode) paths.Clear();
                    LoadManuelPaths();
                    foreach (var item in ManuelLangPaths)
                        if (!paths.ContainsKey(item.Key)) paths.Add(item.Key, item.Value);
                    var result = new List<LangFolderItem>();
                    var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    foreach (var pair in paths)
                    {
                        try
                        {
                            string path = NormalizeFolderPath(pair.Value);
                            if (!Directory.Exists(path) || !seen.Add(path)) continue;
                            GetIniStats(path, out int count, out double bytes);
                            if (count >= 2) result.Add(new LangFolderItem { Name = pair.Key, Path = path, IniCount = count, TotalSizeBytes = bytes });
                        }
                        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException || ex is SecurityException)
                        {
                            // An unavailable saved folder must never abort startup.
                            Debug.WriteLine(ex);
                        }
                    }
                    return result;
                });
                if (IsDisposed || Disposing) return;
                var rows = new List<DataGridViewRow>();
                foreach (var item in items)
                {
                    LangPaths[item.Name] = item.Path;
                    var row = new DataGridViewRow();
                    row.CreateCells(SelDGV, item.Name, item.Path, item.IniCount, TS_FormatSize(item.TotalSizeBytes));
                    rows.Add(row);
                }
                if (rows.Count != 0) SelDGV.Rows.AddRange(rows.ToArray());
                SelDGV.ClearSelection();
            }
            finally
            {
                _suppressSelectionChanged = false;
                if (!IsDisposed && !Disposing) BtnAddFolder.Enabled = BtnRemoveFolder.Enabled = true;
            }
        }
        // SELECT FOLDER & DRAG AND DROP
        // ======================================================================================================
        private async void BtnAddFolder_Click(object sender, EventArgs e)
        {
            TSGetLangs lang = new TSGetLangs(lang_path);
            using (FolderBrowserDialog dialog = new FolderBrowserDialog
            {
                SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                ShowNewFolderButton = false,
                Description = lang.TSReadLangs("ZafuseMain", "zm_b_add_msg")
            })
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                await TryAddLangFolder(dialog.SelectedPath);
            }
        }
        private void ZafuseMain_DragEnter(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.None;
                return;
            }
            string[] items = (string[])e.Data.GetData(DataFormats.FileDrop);
            //
            if (items.Length != 1 || !Directory.Exists(items[0]))
            {
                e.Effect = DragDropEffects.None;
                return;
            }
            e.Effect = DragDropEffects.Copy;
        }
        private async void ZafuseMain_DragDrop(object sender, DragEventArgs e)
        {
            TSGetLangs lang = new TSGetLangs(lang_path);
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                return;
            }
            string[] items = (string[])e.Data.GetData(DataFormats.FileDrop);
            //
            if (items.Length != 1)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, lang.TSReadLangs("ZafuseMain", "zm_drag_only_one_folder"));
                return;
            }
            string path = items[0];
            if (!Directory.Exists(path))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, lang.TSReadLangs("ZafuseMain", "zm_drag_not_folder"));
                return;
            }
            await TryAddLangFolder(path);
        }
        private async Task<bool> TryAddLangFolder(string folderPath)
        {
            if (_suppressSelectionChanged || _folderAddInProgress || IsDisposed || Disposing) return false;
            var language = new TSGetLangs(lang_path);
            string L(string key) => language.TSReadLangs("ZafuseMain", key);
            _folderAddInProgress = true;
            BtnAddFolder.Enabled = BtnRemoveFolder.Enabled = false;
            try
            {
                string path = NormalizeFolderPath(folderPath);
                if (LangPaths.Values.Any(v => string.Equals(v, path, StringComparison.OrdinalIgnoreCase)))
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L("zm_b_add_available_msg"));
                    return false;
                }
                var stats = await Task.Run(() =>
                {
                    if (!Directory.Exists(path)) return (exists: false, count: 0, size: 0d);
                    GetIniStats(path, out int count, out double size);
                    return (exists: true, count, size);
                });
                if (IsDisposed || Disposing) return false;
                if (!stats.exists)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L("zm_drag_not_folder"));
                    return false;
                }
                if (stats.count < 2)
                {
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, L("zm_drag_ini_not_found"));
                    return false;
                }
                string baseName = FolderDisplayName(path);
                string name = baseName;
                int suffix = 1;
                while (LangPaths.ContainsKey(name)) name = $"{baseName} ({suffix++})";
                SaveManuelPath(name, path);
                LangPaths.Add(name, path);
                int rowIndex = SelDGV.Rows.Add(name, path, stats.count, TS_FormatSize(stats.size));
                SelDGV.ClearSelection();
                SelDGV.Rows[rowIndex].Selected = true;
                await RenderResults();
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException || ex is SecurityException)
            {
                if (!IsDisposed && !Disposing)
                {
                    string detail = ex is AnalysisInputException input ?
                        FormatAnalyzerText(ReadAnalyzerTemplate(language, input.MessageId), input.Argument) :
                        FormatAnalyzerText(ReadAnalyzerTemplate(language, AnalysisMessage.FileReadError), ex.Message);
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, detail);
                }
                return false;
            }
            finally
            {
                _folderAddInProgress = false;
                if (!IsDisposed && !Disposing) BtnAddFolder.Enabled = BtnRemoveFolder.Enabled = true;
            }
        }
        // SEL DGV SELECTION
        // ======================================================================================================
        private async void SelDGV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (_suppressSelectionChanged) return;
            if (SelDGV.SelectedRows.Count == 0) return;
            string selectedPath = SelDGV.SelectedRows[0].Cells["Path"].Value?.ToString();
            if (string.IsNullOrEmpty(selectedPath)) return;
            // if (selectedPath == selectedProccessPath) return;
            await RenderResults();
        }
        // FORM-LEVEL KEY DOWN
        // ======================================================================================================
        private async void ZafuseMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (_isSelectionProcessing)
            {
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                if (MainDGV.Focused || this.ActiveControl == MainDGV)
                {
                    MainDGV.ClearSelection();
                }
                else
                {
                    SelDGV.ClearSelection();
                    selectedProccessPath = null;
                    await RenderResults();
                }
                return;
            }
            if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) && e.Modifiers == Keys.None &&
                !SelDGV.ContainsFocus && !MainDGV.ContainsFocus && ActiveControl != MainDGV && !HeaderMenu.ContainsFocus)
            {
                if (this.ActiveControl is TextBox)
                {
                    return;
                }
                e.Handled = true;
                e.SuppressKeyPress = true;
                SelDGV.Focus();
                SelDGV_KeyDown(SelDGV, e);
            }
        }
        // SEL DGV KEYBOARD NAVIGATION
        // ======================================================================================================
        private async void SelDGV_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode != Keys.Up && e.KeyCode != Keys.Down) || e.Modifiers != Keys.None) return;
            int rowCount = SelDGV.Rows.Count;
            if (rowCount == 0) return;
            e.Handled = e.SuppressKeyPress = true;
            if (_isSelectionProcessing) return;
            Task analysis;
            try
            {
                _isSelectionProcessing = true;
                int direction = e.KeyCode == Keys.Down ? 1 : -1;
                int current = SelDGV.SelectedRows.Count == 0 ? -1 : SelDGV.SelectedRows[0].Index;
                int next = current < 0 ? (direction > 0 ? 0 : rowCount - 1) :
                    (current + direction + rowCount) % rowCount;
                SelDGV.CurrentCell = SelDGV.Rows[next].Cells[0];
                SelDGV.ClearSelection();
                SelDGV.Rows[next].Selected = true;
                if (!SelDGV.Rows[next].Displayed) SelDGV.FirstDisplayedScrollingRowIndex = next;
                analysis = PerformSelDGVSelection(next);
            }
            finally
            {
                _isSelectionProcessing = false;
            }
            await analysis;
        }
        // SEL DGV SELECTION HELPER
        // ======================================================================================================
        private async Task PerformSelDGVSelection(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= SelDGV.RowCount) return;
            string selectedPath = SelDGV.Rows[rowIndex].Cells["Path"].Value?.ToString();
            if (string.IsNullOrEmpty(selectedPath)) return;
            await RenderResults();
        }
        // REMOVE FOLDER
        // ======================================================================================================
        private async void BtnRemoveFolder_Click(object sender, EventArgs e)
        {
            if (_suppressSelectionChanged || _folderAddInProgress) return;
            TSGetLangs langObj = new TSGetLangs(lang_path);
            if (SelDGV.SelectedRows.Count == 0)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, langObj.TSReadLangs("ZafuseMain", "zm_b_remove_select_msg"));
                return;
            }
            DataGridViewRow row = SelDGV.SelectedRows[0];
            string folderName = row.Cells["Name"].Value.ToString();
            string[] defaultApps = { "Astel", "Encryphix", "Glow", "VCardix", "Vimera", "Walpa", "Yamira", "Zafuse" };
            if (Program.debug_mode && defaultApps.Contains(folderName))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, langObj.TSReadLangs("ZafuseMain", "zm_b_remove_default_msg"));
                return;
            }
            DialogResult accept_warnings = TS_MessageBoxEngine.TS_MessageBox(this, 6, string.Format(langObj.TSReadLangs("ZafuseMain", "zm_b_remove_msg"), "\n\n"));
            if (accept_warnings != DialogResult.Yes) return;
            LangPaths.Remove(folderName);
            SelDGV.Rows.Remove(row);
            RemovePathFromSettings(folderName);
            if (SelDGV.Rows.Count > 0)
            {
                SelDGV.FirstDisplayedScrollingRowIndex = 0;
            }
            SelDGV.ClearSelection();
            selectedProccessPath = null;
            await RenderResults();
        }
        // MANUAL PATH SAVE AND LOADA
        // ======================================================================================================
        private const string EncodedManualPathPrefix = "v2:";

        private static string PackManualPath(string name, string path)
        {
            if (name.IndexOf(';') < 0 && path.IndexOf(';') < 0) return name + "|" + path;
            return EncodedManualPathPrefix + Convert.ToBase64String(Encoding.UTF8.GetBytes(name + "\0" + path));
        }

        private static bool TryUnpackManualPath(string entry, out string name, out string path)
        {
            name = path = "";
            int separator = entry.IndexOf('|');
            if (separator > 0 && separator < entry.Length - 1)
            {
                name = entry.Substring(0, separator);
                path = entry.Substring(separator + 1);
                return path.IndexOf('|') < 0;
            }
            if (!entry.StartsWith(EncodedManualPathPrefix, StringComparison.Ordinal)) return false;
            try
            {
                string data = Encoding.UTF8.GetString(Convert.FromBase64String(entry.Substring(EncodedManualPathPrefix.Length)));
                int split = data.IndexOf('\0');
                if (split <= 0 || split >= data.Length - 1 || data.IndexOf('\0', split + 1) >= 0) return false;
                name = data.Substring(0, split);
                path = data.Substring(split + 1);
                return true;
            }
            catch (FormatException) { return false; }
        }

        private void SaveManuelPath(string name, string path)
        {
            TSSettingsModule save = new TSSettingsModule(ts_sf);
            string existing = save.TSReadSettings(ts_settings_container, "ManuelPaths");
            string newValue = existing + (string.IsNullOrEmpty(existing) ? "" : ";") + PackManualPath(name, path);
            save.TSWriteSettings(ts_settings_container, "ManuelPaths", newValue);
        }
        private void LoadManuelPaths()
        {
            ManuelLangPaths.Clear();
            try
            {
                TSSettingsModule read = new TSSettingsModule(ts_sf);
                string rawPaths = read.TSReadSettings(ts_settings_container, "ManuelPaths");
                if (string.IsNullOrEmpty(rawPaths)) return;
                foreach (var entry in rawPaths.Split(';'))
                {
                    if (TryUnpackManualPath(entry, out string name, out string path))
                    {
                        try
                        {
                            path = NormalizeFolderPath(path);
                            if (Directory.Exists(path)) ManuelLangPaths[name] = path;
                        }
                        catch (Exception ex) when (ex is ArgumentException || ex is IOException || ex is NotSupportedException || ex is UnauthorizedAccessException)
                        {
                            Debug.WriteLine(ex);
                        }
                    }
                }
            }
            catch { }
        }
        private void RemovePathFromSettings(string nameToRemove)
        {
            try
            {
                TSSettingsModule settings = new TSSettingsModule(ts_sf);
                string rawPaths = settings.TSReadSettings(ts_settings_container, "ManuelPaths");
                if (string.IsNullOrEmpty(rawPaths)) return;
                var entries = rawPaths.Split(';').Where(entry => !TryUnpackManualPath(entry, out string name, out _) ||
                    !string.Equals(name, nameToRemove, StringComparison.Ordinal)).ToList();
                if (entries.Count > 0)
                {
                    settings.TSWriteSettings(ts_settings_container, "ManuelPaths", string.Join(";", entries));
                }
                else
                {
                    settings.TSDeleteSetting(ts_settings_container, "ManuelPaths");
                }
            }
            catch { }
        }
        // RENDER ANALYSIS ERROR TYPE
        // ======================================================================================================
        public enum AnalysisErrorType
        {
            None,                    // No error or informational message
            MissingKey,              // Keys missing in one language but present in another
            DuplicateKey,            // Keys defined multiple times within the same file
            SectionMismatch,         // Same key exists under different section headers in different files
            PlaceholderSymbolError,  // Mismatch in number of placeholders ({0}, %s), punctuation (. , ! ?), or quotes (" ')
            CommentMismatch,         // Comments (;) differ between languages for the same line
            LineCountDifference,
            InvalidInput
        }
        // RENDER RESULTS
        // ======================================================================================================
        private void MainDGVAddRowHelper(int line, AnalysisErrorType type, string key, string details, string typeText)
        {
            int rowIndex = MainDGV.Rows.Add(line == -1 ? "-" : line.ToString(), typeText, key, details);
            MainDGV.Rows[rowIndex].Tag = type;
        }
        private sealed class AnalysisRow
        {
            internal int Line;
            internal AnalysisErrorType Type;
            internal string Key, Details, Title;
            internal AnalysisRow(int line, AnalysisErrorType type, string key, string details, string title)
            {
                Line = line; Type = type; Key = key; Details = details; Title = title;
            }
        }

        private static string ReadAnalyzerTemplate(TSGetLangs language, AnalysisMessage message) =>
            language.TSReadLangs("ZafuseAnalyzer", "za_" + message);

        private static Dictionary<AnalysisMessage, string> ReadAnalyzerTemplates(TSGetLangs language) =>
            Enum.GetValues(typeof(AnalysisMessage)).Cast<AnalysisMessage>()
                .ToDictionary(message => message, message => ReadAnalyzerTemplate(language, message));

        private static string FormatAnalyzerText(string template, object argument) =>
            argument == null ? template : string.Format(template, argument);

        private async Task RenderResults()
        {
            if (IsDisposed || Disposing || MainDGV.Columns.Count == 0) return;
            int version = ++_analysisVersion;
            var previous = _analysisCancellation;
            var cancellation = new CancellationTokenSource();
            _analysisCancellation = cancellation;
            previous?.Cancel();
            var token = cancellation.Token;

            selectedProccessPath = SelDGV.SelectedRows.Count > 0 ? SelDGV.SelectedRows[0].Cells["Path"].Value?.ToString() : null;
            string path = selectedProccessPath;
            bool placeholders = caPlaceholders.Checked, punctuation = caPunctuationMarks.Checked, quotes = caNailSigns.Checked;
            bool numbers = caNumbers.Checked, comments = caCommentLines.Checked;
            string languagePath = lang_path;

            _completedAnalysisPath = null;
            BtnGenReport.Enabled = false;
            MainDGV.Rows.Clear();
            bool acquired = false;
            string oldTitle = null;
            TSGetLangs language = null;
            try
            {
                await _renderSemaphore.WaitAsync(token);
                acquired = true;
                token.ThrowIfCancellationRequested();
                if (version != _analysisVersion || IsDisposed || Disposing) return;
                language = new TSGetLangs(languagePath);
                string T(string key) => language.TSReadLangs("ZafuseMain", key);
                if (string.IsNullOrEmpty(path))
                {
                    MainDGVAddRowHelper(-1, AnalysisErrorType.None, T("zm_e_info"), T("zm_e_select_pending_msg"), T("zm_e_select_pending"));
                    return;
                }
                oldTitle = this.Text;
                this.Text = string.Format(T("zm_t_analysis"), oldTitle);
                var labels = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (string key in new[]{
                    "zm_e_missing_key","zm_e_repeat_key","zm_e_different_section","zm_e_placeholder","zm_e_number",
                    "zm_e_punctuation","zm_e_quote","zm_e_different_comment","zm_e_different_row_count",
                    "zm_ep_placeholder","zm_e_target_file_null","zm_e_file","zm_e_row_total"
                }) labels.Add(key, T(key));
                var templates = ReadAnalyzerTemplates(language);
                var rows = await Task.Run(() => AnalyzeFolder(path, placeholders, punctuation, quotes, numbers, comments, labels, templates, token), token);
                token.ThrowIfCancellationRequested();
                if (IsDisposed || Disposing || version != _analysisVersion) return;
                MainDGV.SuspendLayout();
                try
                {
                    if (rows.Count == 0)
                        MainDGVAddRowHelper(-1, AnalysisErrorType.None, T("zm_e_info"), T("zm_e_no_issue_detected"), T("zm_e_no_issue"));
                    else
                    {
                        var display = new DataGridViewRow[rows.Count];
                        for (int i = 0; i < rows.Count; i++)
                        {
                            var row = rows[i];
                            var visual = new DataGridViewRow();
                            visual.CreateCells(MainDGV, row.Line == -1 ? "-" : row.Line.ToString(), row.Title, row.Key, row.Details);
                            visual.Tag = row.Type;
                            display[i] = visual;
                        }
                        MainDGV.Rows.AddRange(display);
                    }
                    _completedAnalysisPath = path;
                    BtnGenReport.Enabled = true;
                }
                finally
                {
                    MainDGV.ResumeLayout();
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing && version == _analysisVersion)
                {
                    MainDGV.Rows.Clear();
                    var reader = language ?? new TSGetLangs(languagePath);
                    string detail = !(ex is AnalysisInputException input) ? ex.Message :
                        FormatAnalyzerText(ReadAnalyzerTemplate(reader, input.MessageId), input.Argument);
                    MainDGVAddRowHelper(-1, AnalysisErrorType.InvalidInput, path ?? "", detail,
                        ReadAnalyzerTemplate(reader, AnalysisMessage.AnalysisFailed));
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    if (oldTitle != null) this.Text = oldTitle;
                    if (version == _analysisVersion) MainDGV.ClearSelection();
                }
                if (ReferenceEquals(_analysisCancellation, cancellation)) _analysisCancellation = null;
                cancellation.Dispose();
                if (acquired) _renderSemaphore.Release();
            }
        }

        private static List<AnalysisRow> AnalyzeFolder(string path, bool placeholders, bool punctuation, bool quotes, bool numbers,
            bool comments, Dictionary<string, string> labels, Dictionary<AnalysisMessage, string> templates, CancellationToken token)
        {
            var comparer = new TS_Comparer();
            comparer.LoadFolder(path, token);
            var rows = new List<AnalysisRow>();
            long resultChars = 0;
            void AddRow(AnalysisRow row)
            {
                token.ThrowIfCancellationRequested();
                resultChars += (row.Key?.Length ?? 0) + (row.Details?.Length ?? 0) + (row.Title?.Length ?? 0);
                if (rows.Count >= MaxResultRows || resultChars > MaxResultChars)
                    throw new AnalysisInputException(AnalysisMessage.InputLimit);
                rows.Add(row);
            }
            string L(string key) => labels[key];
            string M(AnalysisMessage key, object argument = null) => FormatAnalyzerText(templates[key], argument);
            string Detail(IniIssue issue, string separator)
            {
                string text = M(issue.MessageId, issue.Argument);
                return string.IsNullOrEmpty(issue.File) ? text : issue.File + separator + text;
            }
            foreach (var issue in comparer.GetIssues())
            {
                var type = issue.Kind == "Duplicate" ? AnalysisErrorType.DuplicateKey : AnalysisErrorType.InvalidInput;
                string title;
                switch (issue.Kind)
                {
                    case "Duplicate": title = L("zm_e_repeat_key"); break;
                    case "Empty": title = M(AnalysisMessage.EmptyValue); break;
                    case "Syntax": title = M(AnalysisMessage.SyntaxError); break;
                    default: title = M(AnalysisMessage.FileIncomplete); break;
                }
                string detail = Detail(issue, ": ");
                AddRow(new AnalysisRow(issue.Line, type, issue.Key, detail, title));
            }
            if (!comparer.CanCompare) return rows;
            var lineMap = comparer.GetKeyLineNumbers();
            int FirstLine(string key) => lineMap.TryGetValue(key, out var lines) ? lines.Values.First() : -1;
            string KeyLines(string key) => lineMap.TryGetValue(key, out var lines)
                ? " | " + string.Join(", ", lines.Select(v => v.Key + ":" + v.Value)) : "";
            foreach (var kv in comparer.GetMissingKeys())
                AddRow(new AnalysisRow(FirstLine(kv.Key), AnalysisErrorType.MissingKey, kv.Key,
                    string.Format(L("zm_e_target_file_null"), string.Join(", ", kv.Value)) + KeyLines(kv.Key), L("zm_e_missing_key")));
            foreach (var kv in comparer.GetSectionMismatches())
                AddRow(new AnalysisRow(-1, AnalysisErrorType.SectionMismatch, kv.Key,
                    string.Join(" | ", kv.Value.Select(v => v.Key + ": " + string.Join(", ",
                        v.Value.Select(section => section.Length == 0 ? M(AnalysisMessage.GlobalSection) : "[" + section + "]")))),
                    L("zm_e_different_section")));
            foreach (var kv in comparer.GetPlaceholderMismatches(placeholders, punctuation, quotes, numbers))
            {
                var cs = kv.Value.Values;
                var first = cs.First();
                bool p = placeholders && cs.Any(v => v.PlaceholderSignature != first.PlaceholderSignature || v.FormatIssue != null);
                bool n = numbers && HasNumberMismatch(cs);
                bool uncertain = numbers && !n && HasNumberAmbiguity(cs);
                bool s = punctuation && cs.Any(v => v.PunctuationSignature != first.PunctuationSignature);
                bool q = quotes && cs.Any(v => v.QuoteIssue != null);
                var titles = new List<string>();
                if (p) titles.Add(L("zm_e_placeholder"));
                if (n) titles.Add(L("zm_e_number"));
                if (uncertain) titles.Add(M(AnalysisMessage.NumberAmbiguous));
                if (s) titles.Add(L("zm_e_punctuation"));
                if (q) titles.Add(L("zm_e_quote"));
                if (titles.Count == 0) continue;
                var detail = new List<string>();
                foreach (var pair in kv.Value)
                {
                    var m = pair.Value;
                    var metrics = new List<string>();
                    string Tokens(string value) => string.IsNullOrEmpty(value) ? "∅" : value;
                    if (p)
                    {
                        metrics.Add(L("zm_ep_placeholder") + ": " + Tokens(m.PlaceholderSignature));
                        if (m.FormatIssue != null) metrics.Add(M(m.FormatIssue.Value));
                    }
                    if (n || uncertain) metrics.Add(L("zm_e_number") + ": " + Tokens(m.NumberSignature));
                    if (s) metrics.Add(L("zm_e_punctuation") + ": " + Tokens(m.PunctuationSignature));
                    if (q) metrics.Add(L("zm_e_quote") + ": " + (m.QuoteIssue.HasValue ? M(m.QuoteIssue.Value, m.QuoteToken) : "✓"));
                    string location = lineMap.TryGetValue(kv.Key, out var lines) && lines.TryGetValue(pair.Key, out int line)
                        ? pair.Key + ":" + line : pair.Key;
                    detail.Add(location + " [" + string.Join("; ", metrics) + "]");
                }
                AddRow(new AnalysisRow(FirstLine(kv.Key), AnalysisErrorType.PlaceholderSymbolError, kv.Key,
                    string.Join(" | ", detail), string.Join(", ", titles)));
            }
            if (comments)
            {
                foreach (var issue in comparer.GetCommentIssues())
                    AddRow(new AnalysisRow(issue.Line, AnalysisErrorType.CommentMismatch, issue.Key ?? M(AnalysisMessage.EndOfFile),
                        Detail(issue, " | "), L("zm_e_different_comment")));
            }
            var lineCounts = comparer.GetLineCountDifferences();
            string reference = comparer.LineCountReference.HasValue ?
                M(AnalysisMessage.MostCommonCount, comparer.LineCountReference.Value) : M(AnalysisMessage.NoConsensus);
            foreach (var kv in lineCounts)
                AddRow(new AnalysisRow(-1, AnalysisErrorType.LineCountDifference, kv.Key,
                    string.Format(L("zm_e_row_total"), kv.Value) + " (" + reference + ")", L("zm_e_different_row_count")));
            return rows;
        }
        // CELL FORMATTINGS
        // ======================================================================================================
        private void MainDGV_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || MainDGV.Rows[e.RowIndex].Tag == null) return;
            if (MainDGV.Rows[e.RowIndex].Selected)
            {
                e.CellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFE");
                return;
            }
            if (MainDGV.Rows[e.RowIndex].Tag is AnalysisErrorType errorType)
            {
                switch (errorType)
                {
                    case AnalysisErrorType.MissingKey:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "AccentBlue");
                        break;
                    case AnalysisErrorType.DuplicateKey:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "AccentPurple");
                        break;
                    case AnalysisErrorType.PlaceholderSymbolError:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "AccentRed");
                        break;
                    case AnalysisErrorType.SectionMismatch:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "AccentGreen");
                        break;
                    case AnalysisErrorType.CommentMismatch:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "AccentOrange");
                        break;
                    case AnalysisErrorType.InvalidInput:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "AccentRed");
                        break;
                    case AnalysisErrorType.LineCountDifference:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        break;
                    default:
                        e.CellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                        break;
                }
            }
        }
        // GENERATE REPORT (ASYNC VERSION)
        // ======================================================================================================
        private static void WriteReportAtomically(string path, string[] report)
        {
            string full = Path.GetFullPath(path);
            if (!string.Equals(Path.GetExtension(full), ".txt", StringComparison.OrdinalIgnoreCase) ||
                Path.GetFileName(full).IndexOf(':') >= 0)
                throw new AnalysisInputException(AnalysisMessage.ReportTargetInvalid);
            string directory = Path.GetDirectoryName(full);
            bool replace = File.Exists(full);
            long size = 0;
            DateTime modified = default(DateTime);
            if (replace)
            {
                var existing = new FileInfo(full);
                if ((existing.Attributes & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0)
                    throw new AnalysisInputException(AnalysisMessage.ReportTargetInvalid);
                size = existing.Length;
                modified = existing.LastWriteTimeUtc;
            }
            string stage = Path.Combine(directory, ".zafuse-report-" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var fs = new FileStream(stage, FileMode.CreateNew, FileAccess.Write, FileShare.None, 65536, FileOptions.SequentialScan))
                {
                    using (var writer = new StreamWriter(fs, new UTF8Encoding(true), 65536, true))
                    {
                        for (int i = 0; i < report.Length; i++)
                        {
                            if (i != 0) writer.WriteLine();
                            writer.Write(report[i]);
                        }
                        writer.Flush();
                    }
                    fs.Flush(true);
                }
                if (replace)
                {
                    var current = new FileInfo(full);
                    if (!current.Exists || current.Length != size || current.LastWriteTimeUtc != modified ||
                        (current.Attributes & (FileAttributes.ReparsePoint | FileAttributes.Directory)) != 0)
                        throw new AnalysisInputException(AnalysisMessage.ReportTargetInvalid);
                    File.Replace(stage, full, null);
                }
                else
                {
                    // A newly appeared file must never be overwritten.
                    File.Move(stage, full);
                }
            }
            finally
            {
                try { if (File.Exists(stage)) File.Delete(stage); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        private async void BtnGenReport_Click(object sender, EventArgs e)
        {
            if (_exportInProgress) return;
            var software_lang = new TSGetLangs(lang_path);
            string path = _completedAnalysisPath;
            if (string.IsNullOrEmpty(path))
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 2, software_lang.TSReadLangs("ZafuseGenReport", "zgr_pending_select_msg"));
                return;
            }
            _exportInProgress = true;
            try
            {
                // Snapshot the completed analysis on the UI thread before opening the save dialog.
                var report = new List<string>{
                    string.Format(software_lang.TSReadLangs("ZafuseGenReport", "zgr_report_title"), Application.ProductName),
                    string.Format(software_lang.TSReadLangs("ZafuseGenReport", "zgr_analysis_path"), path),
                    Environment.NewLine + new string('-', 100)
                };
                for (int i = 0; i < MainDGV.Rows.Count; i++)
                {
                    var row = MainDGV.Rows[i];
                    if (row.IsNewRow) continue;
                    var fields = Enumerable.Range(0, 4).Select(c => MainDGV.Columns[c].HeaderText + ": " + Convert.ToString(row.Cells[c].Value));
                    report.Add(Environment.NewLine + string.Join(Environment.NewLine, fields) + Environment.NewLine +
                        Environment.NewLine + new string('-', i == MainDGV.Rows.Count - 1 ? 100 : 25));
                }
                // FOOTER
                report.Add(Environment.NewLine + Application.ProductName + " " + software_lang.TSReadLangs("ZafuseGenReport", "zgr_version") + " " + TS_VersionEngine.TS_SoftwareVersion(1));
                report.Add(TS_SoftwareCopyrightDate.ts_scd_preloader);
                report.Add(software_lang.TSReadLangs("ZafuseGenReport", "zgr_process_time") + " " + DateTime.Now.ToString("dd.MM.yyyy - HH:mm:ss"));
                report.Add(software_lang.TSReadLangs("ZafuseGenReport", "zgr_website") + " " + TS_LinkSystem.website_link);
                report.Add(software_lang.TSReadLangs("ZafuseGenReport", "zgr_github") + " " + TS_LinkSystem.github_link);
                report.Add(software_lang.TSReadLangs("ZafuseGenReport", "zgr_donate") + " " + TS_LinkSystem.ts_donate);
                // SAVE DIALOG
                using (SaveFileDialog saveDlg = new SaveFileDialog
                {
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    Title = Application.ProductName + " - " + software_lang.TSReadLangs("ZafuseGenReport", "zgr_save_directory"),
                    DefaultExt = "txt",
                    FileName = string.Format(software_lang.TSReadLangs("ZafuseGenReport", "zgr_export_name"), Application.ProductName, DateTime.Now.ToString("dd.MM.yyyy - HH.mm.ss")),
                    Filter = software_lang.TSReadLangs("ZafuseGenReport", "zgr_save_txt") + " (*.txt)|*.txt"
                })
                {
                    if (saveDlg.ShowDialog(this) == DialogResult.OK)
                    {
                        string destination = saveDlg.FileName;
                        await Task.Run(() => WriteReportAtomically(destination, report.ToArray()));
                        var response_success = TS_MessageBoxEngine.TS_MessageBox(this, 5, string.Format(software_lang.TSReadLangs("ZafuseGenReport", "zgr_save_success") + Environment.NewLine + Environment.NewLine + software_lang.TSReadLangs("ZafuseGenReport", "zgr_save_info_open"), Application.ProductName, saveDlg.FileName));
                        if (response_success == DialogResult.Yes)
                        {
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = saveDlg.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                TS_MessageBoxEngine.TS_MessageBox(this, 3, string.Format(software_lang.TSReadLangs("ZafuseGenReport", "zgr_save_failed"), "\n\n", ex is AnalysisInputException input ? FormatAnalyzerText(ReadAnalyzerTemplate(software_lang, input.MessageId), input.Argument) : ex.Message));
            }
            finally
            {
                _exportInProgress = false;
            }
        }
        // THEME SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_theme = null;
        private void Select_theme_active(object target_theme)
        {
            if (target_theme == null)
                return;
            ToolStripMenuItem clicked_theme = (ToolStripMenuItem)target_theme;
            if (selected_theme == clicked_theme)
                return;
            Select_theme_deactive();
            selected_theme = clicked_theme;
            selected_theme.Checked = true;
        }
        private void Select_theme_deactive()
        {
            foreach (ToolStripMenuItem theme in themeToolStripMenuItem.DropDownItems)
            {
                theme.Checked = false;
            }
        }
        // THEME SWAP
        // ======================================================================================================
        private void SystemThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); SaveTheme(2); Select_theme_active(sender);
        }
        private void LightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(1); SaveTheme(1); Select_theme_active(sender);
        }
        private void DarkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            themeSystem = 0; Theme_engine(0); SaveTheme(0); Select_theme_active(sender);
        }
        private void SystemEvents_UserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            TSUseSystemTheme();
        }
        private void TSUseSystemTheme()
        {
            if (themeSystem != 2) return;
            if (IsDisposed || Disposing) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => TSUseSystemTheme())); } catch { }
                return;
            }
            Theme_engine(TSThemeModeHelper.GetSystemTheme(2));
        }
        private void SaveTheme(int ts)
        {
            // SAVE CURRENT THEME
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "ThemeStatus", Convert.ToString(ts));
            }
            catch (Exception) { }
        }
        // THEME ENGINE
        // ======================================================================================================
        private void Theme_engine(int ts)
        {
            try
            {
                try { TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi); } catch { }
                theme = ts;
                //
                TSThemeModeHelper.SetThemeMode(ts == 0);
                TSThemeModeHelper.InitializeThemeForForm(this);
                //
                if (theme == 1)
                {
                    // TOP MENU LOGO CHANGE
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(contentAnalysis, Resources.tm_analysis_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    // DONATE
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    // ABOUT
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    // UI
                    TSImageRenderer(BtnAddFolder, Resources.ct_add_light, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnRemoveFolder, Resources.ct_remove_light, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnGenReport, Resources.ct_generate_light, 17, ContentAlignment.MiddleRight);
                }
                else if (theme == 0)
                {
                    // TOP MENU LOGO CHANGE
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(contentAnalysis, Resources.tm_analysis_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    // DONATE
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    // ABOUT
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    // UI
                    TSImageRenderer(BtnAddFolder, Resources.ct_add_dark, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnRemoveFolder, Resources.ct_remove_dark, 17, ContentAlignment.MiddleRight);
                    TSImageRenderer(BtnGenReport, Resources.ct_generate_dark, 17, ContentAlignment.MiddleRight);
                }
                // OTHER PAGE DYNAMIC UI
                Zafuse_other_page_dynamic_ui();
                // HEADER
                header_colors[0] = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                header_colors[1] = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                header_colors[2] = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                HeaderMenu.Renderer = new HeaderMenuColors();
                // TOOLTIP
                MainToolTip.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                MainToolTip.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                // HEADER MENU
                var bg = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                var fg = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                HeaderMenu.ForeColor = fg;
                HeaderMenu.BackColor = bg;
                SetMenuStripColors(HeaderMenu, bg, fg);
                // UI
                BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                BackPanel.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                foreach (Control ui_buttons in BackPanel.Controls)
                {
                    if (ui_buttons is Button ui_button)
                    {
                        ui_button.ForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFE");
                        ui_button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        ui_button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                    }
                }
                //
                Color headerBG = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderBG");
                Color headerFE = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFE");
                //
                SelDGV.BackgroundColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                SelDGV.GridColor = TS_ThemeEngine.ColorMode(theme, "DataGridColor");
                SelDGV.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                SelDGV.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                SelDGV.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                SelDGV.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                SelDGV.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFE");
                SelDGV.ColumnHeadersDefaultCellStyle.BackColor = headerBG;
                SelDGV.ColumnHeadersDefaultCellStyle.ForeColor = headerFE;
                SelDGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBG;
                SelDGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = headerFE;
                //
                MainDGV.BackgroundColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                MainDGV.GridColor = TS_ThemeEngine.ColorMode(theme, "DataGridColor");
                MainDGV.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                MainDGV.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                MainDGV.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                MainDGV.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                MainDGV.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "DataGridHeaderFE");
                MainDGV.ColumnHeadersDefaultCellStyle.BackColor = headerBG;
                MainDGV.ColumnHeadersDefaultCellStyle.ForeColor = headerFE;
                MainDGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBG;
                MainDGV.ColumnHeadersDefaultCellStyle.SelectionForeColor = headerFE;
                //
                MainDGV.Invalidate();
            }
            catch (Exception) { }
        }
        private void SetMenuStripColors(MenuStrip menuStrip, Color bgColor, Color fgColor)
        {
            if (menuStrip == null) return;
            foreach (ToolStripItem item in menuStrip.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    SetMenuItemColors(menuItem, bgColor, fgColor);
                }
            }
        }
        private void SetMenuItemColors(ToolStripMenuItem menuItem, Color bgColor, Color fgColor)
        {
            if (menuItem == null) return;
            menuItem.BackColor = bgColor;
            menuItem.ForeColor = fgColor;
            foreach (ToolStripItem item in menuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem subMenuItem)
                {
                    SetMenuItemColors(subMenuItem, bgColor, fgColor);
                }
            }
        }
        // MODULES PAGE DYNAMIC UI
        // ======================================================================================================
        private void Zafuse_other_page_dynamic_ui()
        {
            try
            {
                if (Application.OpenForms["zafuse_about"] is ZafuseAbout about) about.About_Preloader();
            }
            catch (Exception ex) { Debug.WriteLine(ex); }
        }
        // ======================================================================================================
        // LANGUAGES SETTINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_lang = null;
        private void Select_lang_active(object target_lang)
        {
            if (target_lang == null)
                return;
            ToolStripMenuItem clicked_lang = (ToolStripMenuItem)target_lang;
            if (selected_lang == clicked_lang)
                return;
            Select_lang_deactive();
            selected_lang = clicked_lang;
            selected_lang.Checked = true;
        }
        private void Select_lang_deactive()
        {
            foreach (ToolStripMenuItem disabled_lang in languageToolStripMenuItem.DropDownItems)
            {
                disabled_lang.Checked = false;
            }
        }
        // LANG SWAP
        // ======================================================================================================
        private void LanguageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem menuItem && menuItem.Tag is string langCode)
            {
                if (lang != langCode && AllLanguageFiles.ContainsKey(langCode))
                {
                    Lang_preload(AllLanguageFiles[langCode], langCode);
                    Select_lang_active(sender);
                }
            }
        }
        private void Lang_preload(string lang_type, string lang_code)
        {
            Lang_engine(lang_type, lang_code);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "LanguageStatus", lang_code);
            }
            catch (Exception) { }
        }
        private async void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                // SETTINGS
                settingsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_settings");
                // THEMES
                themeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_theme");
                lightThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_light");
                darkThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_dark");
                systemThemeToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderThemes", "theme_system");
                // LANGS
                languageToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_language");
                arabicToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ar");
                chineseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_zh");
                englishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_en");
                dutchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_nl");
                frenchToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_fr");
                germanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_de");
                hindiToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_hi");
                italianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_it");
                japaneseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ja");
                koreanToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ko");
                polishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pl");
                portugueseToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_pt");
                russianToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_ru");
                spanishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_es");
                turkishToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderLangs", "lang_tr");
                // STARTUP VIEW
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // ANALYSIS MODE
                contentAnalysis.Text = software_lang.TSReadLangs("HeaderMenu", "header_analysis_mode");
                caPlaceholders.Text = software_lang.TSReadLangs("HeaderAnalysisMode", "has_placeholders");
                caPunctuationMarks.Text = software_lang.TSReadLangs("HeaderAnalysisMode", "has_punctuation_marks");
                caNailSigns.Text = software_lang.TSReadLangs("HeaderAnalysisMode", "has_nail_signs");
                caNumbers.Text = software_lang.TSReadLangs("HeaderAnalysisMode", "has_numbers");
                caCommentLines.Text = software_lang.TSReadLangs("HeaderAnalysisMode", "has_comment_lines");
                // UPDATE CHECK
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                // CONTENT
                BtnAddFolder.Text = software_lang.TSReadLangs("ZafuseMain", "zm_b_add") + " ";
                BtnRemoveFolder.Text = software_lang.TSReadLangs("ZafuseMain", "zm_b_remove") + " ";
                BtnGenReport.Text = software_lang.TSReadLangs("ZafuseMain", "zm_b_generate") + " ";
                if (SelDGV.Columns.Count > 0)
                {
                    SelDGV.Columns[0].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_s_name");
                    SelDGV.Columns[1].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_s_path");
                    SelDGV.Columns[2].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_s_count");
                    SelDGV.Columns[3].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_s_size");
                }
                if (MainDGV.Columns.Count > 0)
                {
                    MainDGV.Columns[0].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_h_row");
                    MainDGV.Columns[1].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_h_error_type");
                    MainDGV.Columns[2].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_h_key_section");
                    MainDGV.Columns[3].HeaderText = software_lang.TSReadLangs("ZafuseMain", "zm_h_detailed_analysis");
                }
                if (MainDGV.Columns.Count != 0 && !_suppressSelectionChanged) await RenderResults();
                // OTHER PAGE DYNAMIC UI
                Zafuse_other_page_dynamic_ui();
            }
            catch (Exception) { }
        }
        // STARTUP SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_startup_mode = null;
        private void Select_startup_mode_active(object target_startup_mode)
        {
            if (target_startup_mode == null)
                return;
            ToolStripMenuItem clicked_startup_mode = (ToolStripMenuItem)target_startup_mode;
            if (selected_startup_mode == clicked_startup_mode)
                return;
            Select_startup_mode_deactive();
            selected_startup_mode = clicked_startup_mode;
            selected_startup_mode.Checked = true;
        }
        private void Select_startup_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_startup in startupToolStripMenuItem.DropDownItems)
            {
                disabled_startup.Checked = false;
            }
        }
        private void WindowedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 0) { startup_status = 0; Startup_mode_settings("0"); Select_startup_mode_active(sender); }
        }
        private void FullScreenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (startup_status != 1) { startup_status = 1; Startup_mode_settings("1"); Select_startup_mode_active(sender); }
        }
        private void Startup_mode_settings(string get_startup_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "StartupStatus", get_startup_value);
            }
            catch (Exception) { }
        }
        // ANALYSIS MODE SETTINGS
        // ======================================================================================================
        private void Analysis_mode_settings()
        {
            bool isPlaceholdersChecked = caPlaceholders.Checked;
            bool isPunctuationChecked = caPunctuationMarks.Checked;
            bool isNailSignsChecked = caNailSigns.Checked;
            bool isNumbersChecked = caNumbers.Checked;
            bool isCommentLinesChecked = caCommentLines.Checked;
            //
            List<string> selectedItems = new List<string>();
            if (isPlaceholdersChecked) selectedItems.Add("Placeholders");
            if (isPunctuationChecked) selectedItems.Add("Punctuation");
            if (isNailSignsChecked) selectedItems.Add("NailSigns");
            if (isNumbersChecked) selectedItems.Add("Numbers");
            if (isCommentLinesChecked) selectedItems.Add("CommentLines");
            //
            string analysis_result = string.Join(",", selectedItems);
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "AnalysisStatus", analysis_result);
            }
            catch (Exception) { }
        }
        // UPDATE CHECK ENGINE
        // ======================================================================================================
        private void CheckForUpdatesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                _ = Software_update_check(1);
            }
            catch (Exception) { }
        }
        private int _tsUpdateCheckActive;

        private bool CanRunUpdateCheck() => !IsDisposed && !Disposing && !_exportInProgress;

        public async Task Software_update_check(int _check_update_ui)
        {
            if (!CanRunUpdateCheck() || Interlocked.Exchange(ref _tsUpdateCheckActive, 1) != 0) return;
            try
            {
                var language = new TSGetLangs(lang_path);
                SetUpdateMenuEnabled(false);
                if (!TSUpdaterBridge.TryVersion(Application.ProductVersion, out Version local))
                    throw new InvalidDataException();
                Version online = await TSUpdaterBridge.CheckOnlineAsync(Application.ProductName, TS_LinkSystem.github_link_lv);
                if (!CanRunUpdateCheck()) return;
                string current = TSUpdaterBridge.DisplayVersion(local);
                string latest = TSUpdaterBridge.DisplayVersion(online);
                string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                if (online > local)
                {
                    DialogResult answer = TS_MessageBoxEngine.TS_MessageBox(this, 5,
                        string.Format(language.TSReadLangs("SoftwareUpdate", "su_available"), Application.ProductName, "\n\n", current, "\n", latest, "\n\n"), title);
                    if (answer != DialogResult.Yes || !CanRunUpdateCheck()) return;
                    var launch = await TSUpdaterBridge.LaunchAsync(Application.StartupPath, Program.updater_exe_name, Application.ProductName);
                    if (!CanRunUpdateCheck()) return;
                    switch (launch)
                    {
                        case UpdaterLaunchResult.Ready:
                            Application.Exit();
                            return;
                        case UpdaterLaunchResult.Busy:
                            TS_MessageBoxEngine.TS_MessageBox(this, 1, language.TSReadLangs("SoftwareUpdate", "su_ts_updater_c_running"), title);
                            return;
                        case UpdaterLaunchResult.Missing:
                            TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(language.TSReadLangs("SoftwareUpdate", "su_ts_updater_not_available"), Program.updater_exe_name), title);
                            Process.Start(new ProcessStartInfo(TS_LinkSystem.github_link_lr) { UseShellExecute = true });
                            return;
                        case UpdaterLaunchResult.Untrusted:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_release_integrity"), title);
                            return;
                        default:
                            TS_MessageBoxEngine.TS_MessageBox(this, 3, language.TSReadLangs("TSUpdater", "tsu_error_during_operation"), title);
                            return;
                    }
                }
                if (_check_update_ui == 1)
                {
                    string result = local == online
                        ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_available"), Application.ProductName, "\n", current)
                        : string.Format(language.TSReadLangs("SoftwareUpdate", "su_newer"), "\n\n", $"v{current}");
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, result, title);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex, "Software_update_check()");
                if (_check_update_ui == 1 && CanRunUpdateCheck())
                {
                    var language = new TSGetLangs(lang_path);
                    string title = string.Format(language.TSReadLangs("SoftwareUpdate", "su_title"), Application.ProductName);
                    string message = ex is InvalidDataException
                        ? language.TSReadLangs("TSUpdater", "tsu_error_version_invalid")
                        : (ex is HttpRequestException || ex is TaskCanceledException
                            ? string.Format(language.TSReadLangs("SoftwareUpdate", "su_not_connection"), "\n\n")
                            : language.TSReadLangs("TSUpdater", "tsu_error_during_operation"));
                    TS_MessageBoxEngine.TS_MessageBox(this, 3, message, title);
                }
            }
            finally
            {
                Interlocked.Exchange(ref _tsUpdateCheckActive, 0);
                if (!IsDisposed && !Disposing) SetUpdateMenuEnabled(true);
            }
        }
        private void SetUpdateMenuEnabled(bool enabled)
        {
            try
            {
                if (IsDisposed || Disposing) return;
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => checkForUpdatesToolStripMenuItem.Enabled = enabled));
                }
                else
                {
                    checkForUpdatesToolStripMenuItem.Enabled = enabled;
                }
            }
            catch { }
        }
        // DONATE LINK
        // ======================================================================================================
        private void DonateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(TS_LinkSystem.ts_donate) { UseShellExecute = true });
            }
            catch (Exception) { }
        }
        // TS TOOL LAUNCHER MODULE
        // ======================================================================================================
        private void TSToolLauncher<T>(string formName, string langKey) where T : Form, new()
        {
            try
            {
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                T tool = new T { Name = formName };
                if (Application.OpenForms[formName] == null)
                {
                    tool.Show();
                }
                else
                {
                    if (Application.OpenForms[formName].WindowState == FormWindowState.Minimized)
                    {
                        Application.OpenForms[formName].WindowState = FormWindowState.Normal;
                    }
                    string public_message = string.Format(software_lang.TSReadLangs("HeaderHelp", "header_help_info_notification"), software_lang.TSReadLangs("HeaderMenu", langKey));
                    TS_MessageBoxEngine.TS_MessageBox(this, 1, public_message);
                    Application.OpenForms[formName].Activate();
                }
            }
            catch (Exception) { }
        }
        // ABOUT
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<ZafuseAbout>("zafuse_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void ZafuseMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_exportInProgress && (e.CloseReason == CloseReason.UserClosing || e.CloseReason == CloseReason.ApplicationExitCall))
            {
                e.Cancel = true;
                TS_MessageBoxEngine.TS_MessageBox(this, 2, ReadAnalyzerTemplate(new TSGetLangs(lang_path), AnalysisMessage.ReportBusy));
                return;
            }
            _analysisCancellation?.Cancel();
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
        }
    }
}