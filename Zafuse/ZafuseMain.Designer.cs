using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Zafuse.Properties;
namespace Zafuse
{
    partial class ZafuseMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.contentAnalysis = new ToolStripMenuItem();
            this.caPlaceholders = new ToolStripMenuItem();
            this.caPunctuationMarks = new ToolStripMenuItem();
            this.caNailSigns = new ToolStripMenuItem();
            this.caNumbers = new ToolStripMenuItem();
            this.caCommentLines = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.MainToolTip = new ToolTip(this.components);
            this.BackPanel = new Panel();
            this.BtnGenReport = new TSCustomButton();
            this.SelDGV = new DataGridView();
            this.BtnRemoveFolder = new TSCustomButton();
            this.MainDGV = new DataGridView();
            this.BtnAddFolder = new TSCustomButton();
            this.HeaderMenu.SuspendLayout();
            this.BackPanel.SuspendLayout();
            ((ISupportInitialize)(this.SelDGV)).BeginInit();
            ((ISupportInitialize)(this.MainDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(0, 0);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(1008, 24);
            this.HeaderMenu.TabIndex = 0;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.contentAnalysis,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(173, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(171, 22);
            this.lightThemeToolStripMenuItem.Text = "Ligth Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(171, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(171, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(173, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(134, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(134, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(134, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(134, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(134, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(134, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(134, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(134, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(134, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(134, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(134, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(134, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(134, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(134, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(134, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(173, 22);
            this.startupToolStripMenuItem.Text = "Startup";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // contentAnalysis
            // 
            this.contentAnalysis.DropDownItems.AddRange(new ToolStripItem[] {
            this.caPlaceholders,
            this.caPunctuationMarks,
            this.caNailSigns,
            this.caNumbers,
            this.caCommentLines});
            this.contentAnalysis.Name = "contentAnalysis";
            this.contentAnalysis.Size = new Size(173, 22);
            this.contentAnalysis.Text = "İçerik Analizi";
            // 
            // caPlaceholders
            // 
            this.caPlaceholders.Name = "caPlaceholders";
            this.caPlaceholders.ShortcutKeys = Keys.F6;
            this.caPlaceholders.Size = new Size(198, 22);
            this.caPlaceholders.Text = "Yer Sağlayıcılar";
            // 
            // caPunctuationMarks
            // 
            this.caPunctuationMarks.Name = "caPunctuationMarks";
            this.caPunctuationMarks.ShortcutKeys = Keys.F7;
            this.caPunctuationMarks.Size = new Size(198, 22);
            this.caPunctuationMarks.Text = "Noktalama İşaretleri";
            // 
            // caNailSigns
            // 
            this.caNailSigns.Name = "caNailSigns";
            this.caNailSigns.ShortcutKeys = Keys.F8;
            this.caNailSigns.Size = new Size(198, 22);
            this.caNailSigns.Text = "Tırnak İşaretleri";
            // 
            // caNumbers
            // 
            this.caNumbers.Name = "caNumbers";
            this.caNumbers.ShortcutKeys = Keys.F9;
            this.caNumbers.Size = new Size(198, 22);
            this.caNumbers.Text = "Sayılar";
            // 
            // caCommentLines
            // 
            this.caCommentLines.Name = "caCommentLines";
            this.caCommentLines.ShortcutKeys = Keys.F10;
            this.caCommentLines.Size = new Size(198, 22);
            this.caCommentLines.Text = "Yorum Satırları";
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(173, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check Update";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt)
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // MainToolTip
            // 
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // BackPanel
            // 
            this.BackPanel.BackColor = Color.WhiteSmoke;
            this.BackPanel.Controls.Add(this.BtnGenReport);
            this.BackPanel.Controls.Add(this.SelDGV);
            this.BackPanel.Controls.Add(this.BtnRemoveFolder);
            this.BackPanel.Controls.Add(this.MainDGV);
            this.BackPanel.Controls.Add(this.BtnAddFolder);
            this.BackPanel.Dock = DockStyle.Fill;
            this.BackPanel.Location = new Point(0, 24);
            this.BackPanel.Name = "BackPanel";
            this.BackPanel.Padding = new Padding(5, 5, 8, 5);
            this.BackPanel.Size = new Size(1008, 577);
            this.BackPanel.TabIndex = 1;
            // 
            // BtnGenReport
            // 
            this.BtnGenReport.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.BtnGenReport.BackColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(32)))), ((int)(((byte)(81)))));
            this.BtnGenReport.BackgroundColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(32)))), ((int)(((byte)(81)))));
            this.BtnGenReport.BackgroundImageLayout = ImageLayout.Zoom;
            this.BtnGenReport.BorderColor = Color.SlateBlue;
            this.BtnGenReport.BorderRadius = 10;
            this.BtnGenReport.BorderSize = 0;
            this.BtnGenReport.Cursor = Cursors.Hand;
            this.BtnGenReport.FlatAppearance.BorderSize = 0;
            this.BtnGenReport.FlatStyle = FlatStyle.Flat;
            this.BtnGenReport.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnGenReport.ForeColor = Color.WhiteSmoke;
            this.BtnGenReport.ImageAlign = ContentAlignment.MiddleRight;
            this.BtnGenReport.Location = new Point(746, 113);
            this.BtnGenReport.Margin = new Padding(3, 10, 3, 3);
            this.BtnGenReport.Name = "BtnGenReport";
            this.BtnGenReport.Padding = new Padding(5, 0, 5, 0);
            this.BtnGenReport.Size = new Size(250, 36);
            this.BtnGenReport.TabIndex = 3;
            this.BtnGenReport.Text = "Rapor Oluştur";
            this.BtnGenReport.TextAlign = ContentAlignment.MiddleRight;
            this.BtnGenReport.TextColor = Color.WhiteSmoke;
            this.BtnGenReport.TextImageRelation = TextImageRelation.TextBeforeImage;
            this.BtnGenReport.UseVisualStyleBackColor = false;
            this.BtnGenReport.Click += new EventHandler(this.BtnGenReport_Click);
            // 
            // SelDGV
            // 
            this.SelDGV.AllowUserToAddRows = false;
            this.SelDGV.AllowUserToDeleteRows = false;
            this.SelDGV.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.SelDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.SelDGV.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Left)
            | AnchorStyles.Right)));
            this.SelDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.SelDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.SelDGV.BackgroundColor = Color.White;
            this.SelDGV.BorderStyle = BorderStyle.None;
            this.SelDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.SelDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.SelDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SelDGV.Cursor = Cursors.Hand;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            this.SelDGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.SelDGV.EnableHeadersVisualStyles = false;
            this.SelDGV.GridColor = Color.Gray;
            this.SelDGV.Location = new Point(12, 15);
            this.SelDGV.Margin = new Padding(3, 10, 10, 3);
            this.SelDGV.MultiSelect = false;
            this.SelDGV.Name = "SelDGV";
            this.SelDGV.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.SelDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.SelDGV.RowHeadersVisible = false;
            this.SelDGV.ScrollBars = ScrollBars.Vertical;
            this.SelDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.SelDGV.Size = new Size(721, 177);
            this.SelDGV.TabIndex = 0;
            this.SelDGV.CellClick += new DataGridViewCellEventHandler(this.SelDGV_CellClick);
            this.SelDGV.KeyDown += new KeyEventHandler(this.SelDGV_KeyDown);
            // 
            // BtnRemoveFolder
            // 
            this.BtnRemoveFolder.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.BtnRemoveFolder.BackColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(32)))), ((int)(((byte)(81)))));
            this.BtnRemoveFolder.BackgroundColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(32)))), ((int)(((byte)(81)))));
            this.BtnRemoveFolder.BackgroundImageLayout = ImageLayout.Zoom;
            this.BtnRemoveFolder.BorderColor = Color.SlateBlue;
            this.BtnRemoveFolder.BorderRadius = 10;
            this.BtnRemoveFolder.BorderSize = 0;
            this.BtnRemoveFolder.Cursor = Cursors.Hand;
            this.BtnRemoveFolder.FlatAppearance.BorderSize = 0;
            this.BtnRemoveFolder.FlatStyle = FlatStyle.Flat;
            this.BtnRemoveFolder.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnRemoveFolder.ForeColor = Color.WhiteSmoke;
            this.BtnRemoveFolder.ImageAlign = ContentAlignment.MiddleRight;
            this.BtnRemoveFolder.Location = new Point(746, 64);
            this.BtnRemoveFolder.Margin = new Padding(3, 10, 3, 3);
            this.BtnRemoveFolder.Name = "BtnRemoveFolder";
            this.BtnRemoveFolder.Padding = new Padding(5, 0, 5, 0);
            this.BtnRemoveFolder.Size = new Size(250, 36);
            this.BtnRemoveFolder.TabIndex = 2;
            this.BtnRemoveFolder.Text = "Klasörü Kaldır";
            this.BtnRemoveFolder.TextAlign = ContentAlignment.MiddleRight;
            this.BtnRemoveFolder.TextColor = Color.WhiteSmoke;
            this.BtnRemoveFolder.TextImageRelation = TextImageRelation.TextBeforeImage;
            this.BtnRemoveFolder.UseVisualStyleBackColor = false;
            this.BtnRemoveFolder.Click += new EventHandler(this.BtnRemoveFolder_Click);
            // 
            // MainDGV
            // 
            this.MainDGV.AllowUserToAddRows = false;
            this.MainDGV.AllowUserToDeleteRows = false;
            this.MainDGV.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.MainDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.MainDGV.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom)
            | AnchorStyles.Left)
            | AnchorStyles.Right)));
            this.MainDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.MainDGV.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.MainDGV.BackgroundColor = Color.White;
            this.MainDGV.BorderStyle = BorderStyle.None;
            this.MainDGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle6.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            this.MainDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.MainDGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.MainDGV.Cursor = Cursors.Hand;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle7.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle7.SelectionForeColor = Color.White;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            this.MainDGV.DefaultCellStyle = dataGridViewCellStyle7;
            this.MainDGV.EnableHeadersVisualStyles = false;
            this.MainDGV.GridColor = Color.Gray;
            this.MainDGV.Location = new Point(12, 205);
            this.MainDGV.Margin = new Padding(3, 10, 3, 3);
            this.MainDGV.MultiSelect = false;
            this.MainDGV.Name = "MainDGV";
            this.MainDGV.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Control;
            dataGridViewCellStyle8.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(87)))), ((int)(((byte)(160)))));
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            this.MainDGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.MainDGV.RowHeadersVisible = false;
            this.MainDGV.ScrollBars = ScrollBars.Vertical;
            this.MainDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.MainDGV.Size = new Size(984, 360);
            this.MainDGV.TabIndex = 4;
            this.MainDGV.CellFormatting += new DataGridViewCellFormattingEventHandler(this.MainDGV_CellFormatting);
            // 
            // BtnAddFolder
            // 
            this.BtnAddFolder.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Right)));
            this.BtnAddFolder.BackColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(32)))), ((int)(((byte)(81)))));
            this.BtnAddFolder.BackgroundColor = Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(32)))), ((int)(((byte)(81)))));
            this.BtnAddFolder.BackgroundImageLayout = ImageLayout.Zoom;
            this.BtnAddFolder.BorderColor = Color.SlateBlue;
            this.BtnAddFolder.BorderRadius = 10;
            this.BtnAddFolder.BorderSize = 0;
            this.BtnAddFolder.Cursor = Cursors.Hand;
            this.BtnAddFolder.FlatAppearance.BorderSize = 0;
            this.BtnAddFolder.FlatStyle = FlatStyle.Flat;
            this.BtnAddFolder.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnAddFolder.ForeColor = Color.WhiteSmoke;
            this.BtnAddFolder.ImageAlign = ContentAlignment.MiddleRight;
            this.BtnAddFolder.Location = new Point(746, 15);
            this.BtnAddFolder.Margin = new Padding(3, 10, 3, 3);
            this.BtnAddFolder.Name = "BtnAddFolder";
            this.BtnAddFolder.Padding = new Padding(5, 0, 5, 0);
            this.BtnAddFolder.Size = new Size(250, 36);
            this.BtnAddFolder.TabIndex = 1;
            this.BtnAddFolder.Text = "Klasör Ekle";
            this.BtnAddFolder.TextAlign = ContentAlignment.MiddleRight;
            this.BtnAddFolder.TextColor = Color.WhiteSmoke;
            this.BtnAddFolder.TextImageRelation = TextImageRelation.TextBeforeImage;
            this.BtnAddFolder.UseVisualStyleBackColor = false;
            this.BtnAddFolder.Click += new EventHandler(this.BtnAddFolder_Click);
            // 
            // ZafuseMain
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(30)))), ((int)(((byte)(34)))));
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.BackPanel);
            this.Controls.Add(this.HeaderMenu);
            this.DoubleBuffered = true;
            this.Icon = Resources.ZafuseLogo;
            this.KeyPreview = true;
            this.MainMenuStrip = this.HeaderMenu;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "ZafuseMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Zafuse";
            this.FormClosing += new FormClosingEventHandler(this.ZafuseMain_FormClosing);
            this.Load += new EventHandler(this.ZafuseMain_Load);
            this.DragDrop += new DragEventHandler(this.ZafuseMain_DragDrop);
            this.DragEnter += new DragEventHandler(this.ZafuseMain_DragEnter);
            this.KeyDown += new KeyEventHandler(this.ZafuseMain_KeyDown);
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.BackPanel.ResumeLayout(false);
            ((ISupportInitialize)(this.SelDGV)).EndInit();
            ((ISupportInitialize)(this.MainDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem donateToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        private ToolTip MainToolTip;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private Panel BackPanel;
        private TSCustomButton BtnAddFolder;
        private ToolStripMenuItem dutchToolStripMenuItem;
        private DataGridView MainDGV;
        private TSCustomButton BtnRemoveFolder;
        private ToolStripMenuItem contentAnalysis;
        private ToolStripMenuItem caPlaceholders;
        private ToolStripMenuItem caPunctuationMarks;
        private ToolStripMenuItem caNailSigns;
        private DataGridView SelDGV;
        private ToolStripMenuItem caCommentLines;
        private TSCustomButton BtnGenReport;
        private ToolStripMenuItem caNumbers;
    }
}
