// ======================================================================================================
// Encryphix - File and Folder Encryption Software
// © Copyright 2025-2027, Eray Türkay.
// Publisher: Türkaysoft
// Project Type: Open Source
// License: MIT License
// Website: https://turkaysoft.com
// GitHub: https://github.com/turkaysoft/encryphix
// ======================================================================================================

using Encryphix.Properties;
using Microsoft.Win32;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TSUpdaterIntegration;
// TS MODULES
using static Encryphix.TSModules;
using static Encryphix.TSProtection;

namespace Encryphix
{
    public partial class EncryphixMain : Form
    {
        public EncryphixMain()
        {
            InitializeComponent();
            TSClipboardSecurity.ProtectTextBox(TextBox_Password,
                () => ShowClipboardCopyFailure(this), key => new TSGetLangs(lang_path).TSReadLangs("SecurityMessages", key),
                () => !_isProcessing && !IsDisposed && !Disposing && Enabled);
            // LANGUAGE SET MODES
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
        public static int theme;
        // TS PROTECTION ERROR MESSAGES
        // ======================================================================================================
        public static class TSProtectionErrorMessages
        {
            private static readonly TSGetLangs InitialLanguage = new TSGetLangs(lang_path);
            public static ConcurrentDictionary<string, string> Messages = new ConcurrentDictionary<string, string>()
            {
                ["FolderEncryptionError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_folder_encryption_error"),
                ["SaltReadError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_salt_read_error"),
                ["FileTypeReadError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_file_type_read_error"),
                ["ExtLengthReadError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_ext_length_read_error"),
                ["InvalidExtensionLength"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_extension_length_error"),
                ["ExtensionReadError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_extension_read_error"),
                ["IVReadError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_iv_read_error"),
                ["InvalidPasswordOrCorruptFile"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_password_or_corrupt_file"),
                ["AccessError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_access_error"),
                ["UnknownError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_unknown_error"),
                ["InvalidFolderPath"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_folder_path"),
                ["InvalidPassword"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_password"),
                ["FolderNotFound"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_folder_not_found"),
                ["InvalidInputFile"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_input_file"),
                ["InvalidOutputFile"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_output_file"),
                ["FileNotFound"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_file_not_found"),
                ["CorruptedFileOrTampered"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_corrupted_file_or_tampered"),
                ["HMACReadError"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_hmac_read_error"),
                ["InvalidSession"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_session"),
                ["InvalidPath"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_path"),
                ["InvalidDirectory"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_directory"),
                ["UnsafePath"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_unsafe_path"),
                ["SourceChanged"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_source_changed"),
                ["UnsafeLink"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_unsafe_link"),
                ["ExistingOutput"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_existing_output"),
                ["CleanupFailed"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_cleanup_failed"),
                ["InvalidMetadata"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_invalid_metadata"),
                ["UnsupportedFormat"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_unsupported_format"),
                ["UnsafeArchive"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_unsafe_archive"),
                ["ArchiveLimit"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_archive_limit"),
                ["OutputInsideSource"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_output_inside_source"),
                ["OperationCancelled"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_operation_cancelled"),
                ["FileUnreadable"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_file_unreadable"),
                ["OutputSavedOriginalKept"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_output_saved_original_kept"),
                ["OutputSavedCleanupFailed"] = InitialLanguage.TSReadLangs("TSProtection", "tsp_output_saved_cleanup_failed"),
            };
        }
        // LOCAL VARIABLES
        // ======================================================================================================
        int themeSystem, startup_status, safety_warnings_status;
        bool p_mode, p_visible = true;
        CompressionLevel compress_level = CompressionLevel.NoCompression;

        private bool _updatingOperationOptions;
        // ======================================================================================================
        // COLOR MODES
        static readonly List<Color> header_colors = new List<Color>() { Color.Transparent, Color.Transparent, Color.Transparent };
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
            // DOUBLE BUFFERS
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, FAF_DGV, new object[] { true });
            // ADD TEMPORT COLUMNS
            FAF_DGV.Columns.Add("FP", "Path");
            FAF_DGV.Columns.Add("FP", "Type");
            FAF_DGV.Columns.Add("FP", "Size");
            FAF_DGV.Columns.Add("FP", "Status");
            TSDpiHelper.ScaleDataGridView(FAF_DGV, null, 32);
            FAF_DGV.Columns[0].FillWeight = 5;
            FAF_DGV.Columns[1].FillWeight = 2;
            FAF_DGV.Columns[2].FillWeight = 1;
            FAF_DGV.Columns[3].FillWeight = 2;
            // NOT SORTABLE SET
            foreach (DataGridViewColumn OSD_Column in FAF_DGV.Columns)
            {
                OSD_Column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            FAF_DGV.ClearSelection();
            // DPI SET TEXTBOX BUTTONS + PANEL ROW LAYOUT (base values, idempotent)
            SyncPanelLayout();

            // THEME - LANG - STARTUP MODE PRELOADER
            // ======================================================================================================
            TSSettingsModule software_read_settings = new TSSettingsModule(ts_sf);
            //
            int theme_mode = int.TryParse(software_read_settings.TSReadSettings(ts_settings_container, "ThemeStatus"), out int the_status) && (the_status == 0 || the_status == 1 || the_status == 2) ? the_status : 1;
            if (theme_mode == 2) { themeSystem = 2; Theme_engine(TSThemeModeHelper.GetSystemTheme(2)); } else Theme_engine(theme_mode);
            darkThemeToolStripMenuItem.Checked = theme_mode == 0;
            lightThemeToolStripMenuItem.Checked = theme_mode == 1;
            systemThemeToolStripMenuItem.Checked = theme_mode == 2;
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
            var (langResource, selectedMenuItem, _) = languageFiles.ContainsKey(lang_mode) ? languageFiles[lang_mode] : languageFiles["en"];
            Lang_engine(Convert.ToString(langResource), lang_mode);
            selectedMenuItem.Checked = true;
            //
            string startup_mode = software_read_settings.TSReadSettings(ts_settings_container, "StartupStatus");
            startup_status = int.TryParse(startup_mode, out int ini_status) && (ini_status == 0 || ini_status == 1) ? ini_status : 0;
            WindowState = startup_status == 1 ? FormWindowState.Maximized : FormWindowState.Normal;
            windowedToolStripMenuItem.Checked = startup_status == 0;
            fullScreenToolStripMenuItem.Checked = startup_status == 1;
            //
            string safety_mode = software_read_settings.TSReadSettings(ts_settings_container, "SafetyWarnings");
            safety_warnings_status = int.TryParse(safety_mode, out int safetywar_status) && (safetywar_status == 0 || safetywar_status == 1) ? safetywar_status : 0;
            safetyWarningsOnToolStripMenuItem.Checked = safety_warnings_status == 1;
            safetyWarningsOffToolStripMenuItem.Checked = safety_warnings_status == 0;
            //
            TextBox_SaveFolder.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }
        // MAIN TOOLTIP SETTINGS
        // ======================================================================================================
        private void MainToolTip_Draw(object sender, DrawToolTipEventArgs e) { e.DrawBackground(); e.DrawBorder(); e.DrawText(); }
        // DPI SCALING
        // ======================================================================================================
        private void ApplyDpiScaling()
        {
            if (IsDisposed || Disposing) return;
            TSDpiHelper.ScaleDataGridView(FAF_DGV, null, 32);
            TSDpiHelper.ScaleToolStripRecursive(HeaderMenu, this.DeviceDpi);
            SyncPanelLayout();
        }
        private void SyncPanelLayout()
        {
            if (IsDisposed || Disposing) return;
            try
            {
                int d = this.DeviceDpi;
                BtnShowPassword.Height = TextBox_Password.Height + 2;
                BtnRndPssGen.Height = TextBox_Password.Height + 2;
                BtnCopyPassword.Height = TextBox_Password.Height + 2;
                BtnSavePath.Height = TextBox_SaveFolder.Height + 2;
                Label_Password.Top = TSDpiHelper.ScalePx(13, d);
                TextBox_Password.Top = TSDpiHelper.ScalePx(38, d);
                BtnShowPassword.Top = TSDpiHelper.ScalePx(37, d);
                BtnRndPssGen.Top = TSDpiHelper.ScalePx(37, d);
                BtnCopyPassword.Top = TSDpiHelper.ScalePx(37, d);
                Label_SaveFolder.Top = TSDpiHelper.ScalePx(81, d);
                TextBox_SaveFolder.Top = TSDpiHelper.ScalePx(106, d);
                BtnSavePath.Top = TSDpiHelper.ScalePx(105, d);
                Label_Compress.Top = TSDpiHelper.ScalePx(13, d);
                Combo_Compress.Top = TSDpiHelper.ScalePx(36, d);
                CheckOrjFileDelete.Top = TSDpiHelper.ScalePx(108, d);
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
        private void Encryphix_Load(object sender, EventArgs e)
        {
            Text = TS_VersionEngine.TS_SoftwareVersion(0);
            HeaderMenu.Cursor = Cursors.Hand;
            // LOAD MODULE PRELOAD
            RunSoftwareEngine();
            // SOFTWARE UPDATE CHECK NATIVE
            // ====================================
            try { _ = Software_update_check(0); } catch (Exception) { }
        }
        // CLEAR SELECTION
        // ======================================================================================================
        private void FAF_DGV_SelectionChanged(object sender, EventArgs e) { FAF_DGV.ClearSelection(); }
        // FOLDER AND FILE SELECT DRAG AND DROP
        // ====================================================================================================== 
        private void Encryphix_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
        }
        private void Encryphix_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
            var droppedPaths = (string[])e.Data.GetData(DataFormats.FileDrop);
            ProcessSelectedPaths(droppedPaths);
        }
        // FOLDER AND FILE SELECT DIALOG
        // ====================================================================================================== 
        private void BtnSelect_Click(object sender, EventArgs e)
        {
            if (_isSelecting || _isProcessing) return;
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            var selectedPaths = new List<string>();
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            // Folder Select
            using (var fbd = new FolderBrowserDialog())
            {
                fbd.Description = software_lang.TSReadLangs("EncryphixUI", "eui_folder_select");
                fbd.ShowNewFolderButton = false;
                fbd.SelectedPath = desktopPath;
                if (fbd.ShowDialog() == DialogResult.OK && Directory.Exists(fbd.SelectedPath))
                {
                    selectedPaths.Add(fbd.SelectedPath);
                }
            }
            // File Select
            using (var ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Title = string.Format(software_lang.TSReadLangs("EncryphixUI", "eui_file_select"), Application.ProductName);
                ofd.InitialDirectory = desktopPath;
                if (ofd.ShowDialog() == DialogResult.OK && ofd.FileNames.Length > 0)
                {
                    selectedPaths.AddRange(ofd.FileNames);
                }
            }
            if (selectedPaths.Count > 0) { ProcessSelectedPaths(selectedPaths); }
        }
        // FOLDER AND FILE SELECT MODULE
        // ======================================================================================================
        private sealed class SelectionEntry
        {
            internal string Path;
            internal bool IsDirectory;
            internal bool IsEncrypted;
            internal long Size;
        }

        private sealed class SelectionPlan
        {
            internal readonly List<SelectionEntry> Entries = new List<SelectionEntry>();
            internal bool Decrypt;
        }

        private sealed class SelectionException : Exception
        {
            internal readonly string Key;
            internal SelectionException(string key) : base(key) { Key = key; }
        }

        private static SelectionPlan BuildSelection(IEnumerable<string> paths, CancellationToken cancellation)
        {
            var plan = new SelectionPlan();
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var folders = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string path in paths)
            {
                cancellation.ThrowIfCancellationRequested();
                string full = TSSafeFileSystem.Normalize(path);
                if (!seen.Add(full)) continue;
                bool isFolder = Directory.Exists(full);
                TSSafeFileSystem.EnsureExistingPath(full, isFolder);
                if (isFolder && string.IsNullOrEmpty(Path.GetFileName(full)))
                    throw new SelectionException("eui_selection_invalid");
                if (isFolder) folders.Add(full);
                plan.Entries.Add(new SelectionEntry
                {
                    Path = full,
                    IsDirectory = isFolder,
                    // A folder is an input to archive/encrypt, regardless of its contents.
                    IsEncrypted = !isFolder && string.Equals(Path.GetExtension(full), EncryptedExtension, StringComparison.OrdinalIgnoreCase)
                });
            }
            if (plan.Entries.Count == 0) throw new SelectionException("eui_selection_invalid");
            foreach (var entry in plan.Entries)
            {
                string parent = Path.GetDirectoryName(entry.Path);
                while (!string.IsNullOrEmpty(parent))
                {
                    if (folders.Contains(parent)) throw new SelectionException("eui_selection_invalid");
                    string next = Path.GetDirectoryName(parent);
                    if (next == parent) break;
                    parent = next;
                }
            }
            bool hasEncrypted = plan.Entries.Any(x => x.IsEncrypted);
            if (hasEncrypted && plan.Entries.Any(x => !x.IsEncrypted))
                throw new SelectionException("eui_multi_select");
            plan.Decrypt = hasEncrypted;
            // Only one background enumeration for file sizes; no UI-thread
            // traversal, no arrays of every descendant just to determine the mode.
            foreach (var entry in plan.Entries)
            {
                cancellation.ThrowIfCancellationRequested();
                entry.Size = entry.IsDirectory ? InspectFolderSize(entry.Path, cancellation) : new FileInfo(entry.Path).Length;
            }
            return plan;
        }

        private void ProcessSelectedPaths(IEnumerable<string> paths)
        {
            _ = ProcessSelectedPathsAsync(paths);
        }

        private async Task ProcessSelectedPathsAsync(IEnumerable<string> paths)
        {
            if (_isProcessing || _isSelecting || IsDisposed || Disposing || paths == null) return;
            string[] snapshot = paths.ToArray();
            _isSelecting = true;
            var cancellation = new CancellationTokenSource();
            _selectionCancellation = cancellation;
            TSGetLangs softwareLang = new TSGetLangs(lang_path);
            AllowDrop = false;
            BtnSelect.Enabled = BtnBurner.Enabled = false;
            Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + softwareLang.TSReadLangs("EncryphixUI", "eui_selecting");
            try
            {
                var plan = await Task.Run(() => BuildSelection(snapshot, cancellation.Token));
                if (IsDisposed || Disposing || cancellation.IsCancellationRequested) return;
                FAF_DGV.Rows.Clear();
                foreach (var entry in plan.Entries.OrderBy(item => TS_NaturalSortKey(item.Path)))
                {
                    string type = softwareLang.TSReadLangs("EncryphixUI", entry.IsDirectory ? "eui_folder" : "eui_file");
                    string status = softwareLang.TSReadLangs("EncryphixUI", entry.IsEncrypted ? "eui_encrypted_text" : "eui_decrypted_text");
                    FAF_DGV.Rows.Add(entry.Path, type, TS_FormatSize(entry.Size), status);
                }
                FAF_DGV.ClearSelection();
                p_mode = plan.Decrypt;

                UpdateOperationOptions(softwareLang);
                RestoreOperationButton(softwareLang);
            }
            catch (OperationCanceledException) { }
            catch (SelectionException ex)
            {
                if (!IsDisposed && !Disposing)
                    TS_MessageBoxEngine.TS_MessageBox(this, 2, softwareLang.TSReadLangs("EncryphixUI", ex.Key));
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                    TS_MessageBoxEngine.TS_MessageBox(this, 2,
                        softwareLang.TSReadLangs("EncryphixUI", "eui_selection_invalid") + Environment.NewLine + LocalizedOperationError(ex));
            }
            finally
            {
                _isSelecting = false;
                _selectionCancellation = null;
                cancellation.Dispose();
                if (!IsDisposed && !Disposing)
                {
                    AllowDrop = true;
                    BtnSelect.Enabled = BtnBurner.Enabled = true;
                    Text = TS_VersionEngine.TS_SoftwareVersion(0);
                }
            }
        }

        private void RestoreOperationButton(TSGetLangs softwareLang)
        {
            BtnBurner.Text = " " + softwareLang.TSReadLangs("EncryphixUI", p_mode ? "eui_decrypt_text" : "eui_encrypt_text");
            var image = theme == 0
                ? (p_mode ? Resources.ct_decrypt_dark : Resources.ct_encrypt_dark)
                : (p_mode ? Resources.ct_decrypt_light : Resources.ct_encrypt_light);
            TSImageRenderer(BtnBurner, image, 19, ContentAlignment.MiddleLeft);
        }

        // COMPRESS MODE SELECTOR
        // ======================================================================================================
        private void UpdateOperationOptions(TSGetLangs softwareLang)
        {
            _updatingOperationOptions = true;
            try
            {
                Combo_Compress.Items.Clear();
                Label_Compress.Text = softwareLang.TSReadLangs("EncryphixGraphics", "eg_compress_label");
                for (int index = 1; index <= 3; index++)
                    Combo_Compress.Items.Add(softwareLang.TSReadLangs("EncryphixGraphics", "eg_compress_" + index));
                Combo_Compress.SelectedIndex = compress_level == CompressionLevel.Optimal ? 2 :
                    compress_level == CompressionLevel.Fastest ? 1 : 0;
                Combo_Compress.Enabled = !p_mode && !_isProcessing;
            }
            finally { _updatingOperationOptions = false; }
        }
        private void Combo_Compress_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_updatingOperationOptions) return;
            if (p_mode) return;
            switch (Combo_Compress.SelectedIndex)
            {
                case 0: compress_level = CompressionLevel.NoCompression; break;
                case 1: compress_level = CompressionLevel.Fastest; break;
                case 2: compress_level = CompressionLevel.Optimal; break;
            }
        }
        // ENCRYPT AND DECRYPT START / CANCEL BUTTON
        // ======================================================================================================
        private void BtnBurner_Click(object sender, EventArgs e)
        {
            if (_isProcessing)
            {
                if (_operationCancellation != null)
                {
                    _operationCancellation.Cancel();
                    BtnBurner.Enabled = false;
                }
                return;
            }
            if (!_isSelecting) _ = SuperPursuitMode_ASYNC();
        }

        private bool _isProcessing = false;
        private bool _isSelecting = false;
        private CancellationTokenSource _operationCancellation;
        private CancellationTokenSource _selectionCancellation;

        private sealed class BatchResult
        {
            internal readonly HashSet<string> Success = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            internal readonly Dictionary<string, string> Failed = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            internal bool Cancelled;
        }

        private static BatchResult RunBatch(List<string> paths, string outputDir, string password, bool decryptMode,
            bool deleteOriginal, CompressionLevel compression, CancellationToken cancellation,
            IProgress<int> progress)
        {
            var result = new BatchResult();
            int last = -1;
            void report(int value)
            {
                value = Math.Max(0, Math.Min(100, value));
                if (value != last) { last = value; progress?.Report(value); }
            }
            // The decrypt path obtains only the actual input file's derived keys.
            // It must not create an unrelated encryption session/PBKDF2 calculation.
            using (var session = decryptMode ? null : CryptoSession.CreateFromPassword(password))
            {
                for (int index = 0; index < paths.Count; index++)
                {
                    if (cancellation.IsCancellationRequested) { result.Cancelled = true; break; }
                    string current = paths[index];
                    int currentIndex = index;
                    void itemProgress(int pc) => report((currentIndex * 100 + Math.Max(0, Math.Min(100, pc))) / paths.Count);
                    try
                    {
                        if (decryptMode)
                        {
                            if (!File.Exists(current)) throw FileError("FileUnreadable");
                            DecryptAndPublish(current, outputDir, password, deleteOriginal, cancellation, itemProgress);
                        }
                        else if (Directory.Exists(current))
                        {
                            EncryptFolderTransaction(current, outputDir, session, deleteOriginal, compression, cancellation, itemProgress);
                        }
                        else if (File.Exists(current))
                        {
                            string destination = GetUniquePath(Path.Combine(outputDir, Path.GetFileNameWithoutExtension(current) + EncryptedExtension));
                            EncryptFileTransaction(current, destination, session, deleteOriginal, cancellation, itemProgress);
                        }
                        else throw FileError("FileUnreadable");
                        result.Success.Add(current);
                    }
                    catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
                    {
                        result.Cancelled = true;
                        break;
                    }
                    catch (Exception ex)
                    {
                        result.Failed[current] = LocalizedOperationError(ex);
                        if (cancellation.IsCancellationRequested)
                        {
                            result.Cancelled = true;
                            break;
                        }
                    }
                    report(((index + 1) * 100) / paths.Count);
                }
            }
            return result;
        }

        // Translate application-owned exception keys at the UI boundary; raw
        // framework diagnostics are not localized by the application language.
        private static string LocalizedOperationError(Exception error)
        {
            Debug.WriteLine(error);
            string key = error.Data["EncryphixSecurityKey"] as string ??
                error.Data["EncryphixSafeArchiveError"] as string;
            if (string.IsNullOrEmpty(key))
            {
                if (error is UnauthorizedAccessException || error is SecurityException)
                    key = "AccessError";
                else if (error is DirectoryNotFoundException)
                    key = "FolderNotFound";
                else if (error is FileNotFoundException)
                    key = "FileNotFound";
                else if (error is OperationCanceledException)
                    key = "OperationCancelled";
                else if (error is CryptographicException)
                    key = "InvalidPasswordOrCorruptFile";
                else if (error is InvalidDataException)
                    key = "InvalidMetadata";
                else if (error is IOException)
                    key = "FileUnreadable";
                else
                    key = "UnknownError";
            }
            string message = GetErrorMessage(key);
            string cleanupPath = error.Data["EncryphixCleanupPath"] as string;
            if (!string.IsNullOrEmpty(cleanupPath) &&
                (key == "CleanupFailed" || key == "OutputSavedCleanupFailed"))
                message += Environment.NewLine + cleanupPath;
            return message;
        }

        private void SetOperationControls(bool processing, TSGetLangs softwareLang)
        {
            AllowDrop = !processing;
            Progress_BG.Visible = processing;
            Progress_FE.Width = 0;
            TextBox_Password.Enabled = !processing;
            BtnShowPassword.Enabled = !processing;
            BtnRndPssGen.Enabled = BtnCopyPassword.Enabled = !processing;
            TextBox_SaveFolder.Enabled = !processing;
            BtnSavePath.Enabled = !processing;
            CheckOrjFileDelete.Enabled = !processing;
            Combo_Compress.Enabled = !processing && !p_mode;
            BtnSelect.Enabled = !processing;
            HeaderMenu.Enabled = !processing;
            BtnBurner.Enabled = true;
            if (processing) BtnBurner.Text = " " + softwareLang.TSReadLangs("EncryphixUI", "eui_cancel_operation");
            else
            {
                RestoreOperationButton(softwareLang);
                Text = TS_VersionEngine.TS_SoftwareVersion(0);
            }
        }

        private async Task SuperPursuitMode_ASYNC()
        {
            if (_isProcessing || _isSelecting || IsDisposed || Disposing) return;
            _isProcessing = true;
            TSGetLangs softwareLang = new TSGetLangs(lang_path);
            CancellationTokenSource cancellation = null;
            bool started = false;
            string summary = null;
            string password = null;
            int messageMode = 3;
            try
            {
                var paths = FAF_DGV.Rows.Cast<DataGridViewRow>().Where(row => !row.IsNewRow)
                    .Select(row => Convert.ToString(row.Cells[0].Value)).Where(path => !string.IsNullOrEmpty(path))
                    .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (paths.Count == 0)
                {
                    summary = softwareLang.TSReadLangs("EncryphixUI", p_mode ? "eui_select_file" : "eui_import_file");
                    messageMode = 2;
                    return;
                }
                password = TextBox_Password.Text.Trim();
                if (string.IsNullOrEmpty(password))
                {
                    summary = softwareLang.TSReadLangs("EncryphixUI", "eui_input_password");
                    messageMode = 2;
                    return;
                }
                string outputDir = TextBox_SaveFolder.Text.Trim();
                if (string.IsNullOrEmpty(outputDir))
                {
                    summary = softwareLang.TSReadLangs("EncryphixUI", "eui_target_folder");
                    messageMode = 2;
                    return;
                }
                outputDir = TSSafeFileSystem.Normalize(outputDir);
                TSSafeFileSystem.EnsureExistingPath(outputDir, true);
                bool decryptMode = p_mode;
                if (!decryptMode)
                {
                    foreach (string path in paths.Where(Directory.Exists))
                    {
                        string parent = TSSafeFileSystem.Normalize(path).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
                        if (string.Equals(outputDir.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, parent, StringComparison.OrdinalIgnoreCase) ||
                            outputDir.StartsWith(parent, StringComparison.OrdinalIgnoreCase))
                            throw FileError("OutputInsideSource");
                    }
                }
                bool deleteOriginal = CheckOrjFileDelete.Checked;
                if (safety_warnings_status == 1 && deleteOriginal)
                {
                    string key = decryptMode ? "eui_decrypted_warning" : "eui_encrypted_warning";
                    if (TS_MessageBoxEngine.TS_MessageBox(this, 6,
                        string.Format(softwareLang.TSReadLangs("EncryphixUI", key), "\n\n")) != DialogResult.Yes)
                        return;
                }
                cancellation = new CancellationTokenSource();
                _operationCancellation = cancellation;
                started = true;
                CompressionLevel compression = compress_level;

                SetOperationControls(true, softwareLang);
                var activeCancellation = cancellation;
                IProgress<int> progress = new Progress<int>(value =>
                {
                    if (IsDisposed || Disposing || !_isProcessing || _operationCancellation != activeCancellation) return;
                    Progress_FE.Width = Progress_BG.Width * value / 100;
                    string action = softwareLang.TSReadLangs("EncryphixUI", decryptMode ? "eui_decrypted_process" : "eui_encrypted_process");
                    Text = TS_VersionEngine.TS_SoftwareVersion(0) + " - " + action + " - " + value + "%";
                });
                BatchResult result = await Task.Run(() => RunBatch(paths, outputDir, password, decryptMode,
                    deleteOriginal, compression, activeCancellation.Token, progress));
                if (IsDisposed || Disposing) return;
                for (int row = FAF_DGV.Rows.Count - 1; row >= 0; row--)
                {
                    var item = FAF_DGV.Rows[row];
                    string path = Convert.ToString(item.Cells[0].Value);
                    if (result.Success.Contains(path)) FAF_DGV.Rows.RemoveAt(row);
                    else if (result.Failed.TryGetValue(path, out string detail))
                    {
                        item.Cells[3].Value = string.Format(softwareLang.TSReadLangs("EncryphixUI", "eui_failed_process"), detail);
                        item.Cells[3].ToolTipText = detail;
                    }
                }
                if (result.Cancelled)
                {
                    summary = string.Format(softwareLang.TSReadLangs("EncryphixUI", "eui_cancelled_count"), result.Success.Count, result.Failed.Count);
                    messageMode = 2;
                }
                else if (result.Failed.Count == 0)
                {
                    summary = softwareLang.TSReadLangs("EncryphixUI", decryptMode ? "eui_decrypt_success" : "eui_encrypt_success");
                    messageMode = 1;
                    TextBox_SaveFolder.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                }
                else if (result.Success.Count > 0)
                    summary = string.Format(softwareLang.TSReadLangs("EncryphixUI", "eui_partial_success"), result.Success.Count, result.Failed.Count);
                else
                    summary = string.Format(softwareLang.TSReadLangs("EncryphixUI", "eui_all_failed"), result.Failed.Count);
                if (result.Failed.Count > 0)
                {
                    summary += Environment.NewLine + Environment.NewLine + softwareLang.TSReadLangs("EncryphixUI", "eui_failed_details") +
                        Environment.NewLine + string.Join(Environment.NewLine, result.Failed.Take(8).Select(x => Path.GetFileName(x.Key) + ": " + x.Value));
                }
            }
            catch (OperationCanceledException)
            {
                summary = GetErrorMessage("OperationCancelled");
                messageMode = 2;
            }
            catch (Exception ex)
            {
                summary = string.Format(softwareLang.TSReadLangs("EncryphixUI", "eui_failed_process"), LocalizedOperationError(ex));
            }
            finally
            {
                password = string.Empty;
                _operationCancellation = null;
                cancellation?.Dispose();
                DecryptSessionCache.ClearCache();
                _isProcessing = false;
                if (!IsDisposed && !Disposing)
                {
                    if (started)
                    {
                        SetOperationControls(false, softwareLang);
                        TextBox_Password.Text = string.Empty;
                        TextBox_Password.ClearUndo();
                        CheckOrjFileDelete.Checked = false;
                    }
                    if (!string.IsNullOrEmpty(summary))
                        TS_MessageBoxEngine.TS_MessageBox(this, messageMode, summary);
                }
            }
        }


        // SHOW PASSWORD
        // ======================================================================================================
        private void BtnShowPassword_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            p_visible = !p_visible;
            TextBox_Password.UseSystemPasswordChar = p_visible;
            MainToolTip.SetToolTip(BtnShowPassword, p_visible ? software_lang.TSReadLangs("EncryphixGraphics", "eg_password_show_hover") : software_lang.TSReadLangs("EncryphixGraphics", "eg_password_hide_hover"));
            TSImageRenderer(BtnShowPassword, theme == 0 ? (p_visible ? Resources.ct_hide_password_dark : Resources.ct_show_password_dark) : (p_visible ? Resources.ct_hide_password_light : Resources.ct_show_password_light), 10, ContentAlignment.MiddleCenter);
        }
        // RANDOM PASSWORD GENERATOR (CRYPTOGRAPHICALLY SECURE)
        // ======================================================================================================
        private void BtnRndPssGen_Click(object sender, EventArgs e)
        {
            GenerateRandomPassword();
        }
        private void GenerateRandomPassword(int? passwordLength = null)
        {
            if (_isProcessing || IsDisposed || Disposing) return;
            using (var generator = new EncryphixPasswordGenerator.TS_EncryphixPasswordGenerator())
            {
                int length = passwordLength ?? generator.NextIndex(5) + 12;
                TextBox_Password.Text = generator.EncryphixGeneratePassword(true, true, true, true, "random", length);
            }
        }
        // COPY PASSWORD (secure transaction and exact input)
        // ======================================================================================================
        private void BtnCopyPassword_Click(object sender, EventArgs e)
        {
            if (_isProcessing || IsDisposed || Disposing || string.IsNullOrEmpty(TextBox_Password.Text)) return;
            try
            {
                TSClipboardSecurity.CopyText(TextBox_Password.Text);
            }
            catch (Exception)
            {
                ShowClipboardCopyFailure(this);
                return;
            }
            TSGetLangs lang = new TSGetLangs(lang_path);
            TS_MessageBoxEngine.TS_MessageBox(this, 1, lang.TSReadLangs("EncryphixGraphics", "eg_password_copy_message"));
        }
        internal static void ShowClipboardCopyFailure(Form owner)
        {
            if (owner == null || owner.IsDisposed || owner.Disposing) return;
            var language = new TSGetLangs(lang_path);
            TS_MessageBoxEngine.TS_MessageBox(owner, 3, language.TSReadLangs("SecurityMessages", "clipboard_copy_failed"));
        }
        // SAVE LOCATION SET BTN
        // ======================================================================================================
        private void BtnSavePath_Click(object sender, EventArgs e)
        {
            TSGetLangs software_lang = new TSGetLangs(lang_path);
            using (FolderBrowserDialog folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = software_lang.TSReadLangs("EncryphixUI", "eui_target_folder_save");
                folderDialog.ShowNewFolderButton = true;
                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    TextBox_SaveFolder.Text = folderDialog.SelectedPath;
                }
            }
        }
        // THEME MODE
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
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(safetyWarningsToolStripMenuItem, Resources.tm_safety_warnings_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(passwordGeneratorToolStripMenuItem, Resources.tm_password_generator_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_light, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_light, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnShowPassword, p_visible ? Resources.ct_hide_password_light : Resources.ct_show_password_light, 10, ContentAlignment.MiddleCenter);
                    TSImageRenderer(BtnRndPssGen, Resources.ct_generate_light, 10, ContentAlignment.MiddleCenter);
                    TSImageRenderer(BtnCopyPassword, Resources.ct_copy_mc_light, 12, ContentAlignment.MiddleCenter);
                    TSImageRenderer(BtnSavePath, Resources.ct_folder_light, 12, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnSelect, Resources.ct_folder_light, 19, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnBurner, p_mode ? Resources.ct_decrypt_light : Resources.ct_encrypt_light, 19, ContentAlignment.MiddleLeft);
                }
                else if (theme == 0)
                {
                    // SETTINGS
                    TSImageRenderer(settingsToolStripMenuItem, Resources.tm_settings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(themeToolStripMenuItem, Resources.tm_theme_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(languageToolStripMenuItem, Resources.tm_language_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(startupToolStripMenuItem, Resources.tm_startup_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(safetyWarningsToolStripMenuItem, Resources.tm_safety_warnings_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(checkForUpdatesToolStripMenuItem, Resources.tm_update_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(passwordGeneratorToolStripMenuItem, Resources.tm_password_generator_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(donateToolStripMenuItem, Resources.tm_donate_dark, 0, ContentAlignment.MiddleCenter);
                    TSImageRenderer(aboutToolStripMenuItem, Resources.tm_about_dark, 0, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnShowPassword, p_visible ? Resources.ct_hide_password_dark : Resources.ct_show_password_dark, 10, ContentAlignment.MiddleCenter);
                    TSImageRenderer(BtnRndPssGen, Resources.ct_generate_dark, 10, ContentAlignment.MiddleCenter);
                    TSImageRenderer(BtnCopyPassword, Resources.ct_copy_mc_dark, 12, ContentAlignment.MiddleCenter);
                    TSImageRenderer(BtnSavePath, Resources.ct_folder_dark, 12, ContentAlignment.MiddleCenter);
                    //
                    TSImageRenderer(BtnSelect, Resources.ct_folder_dark, 19, ContentAlignment.MiddleLeft);
                    TSImageRenderer(BtnBurner, p_mode ? Resources.ct_decrypt_dark : Resources.ct_encrypt_dark, 19, ContentAlignment.MiddleLeft);
                }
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
                //
                FAF_DGV.BackgroundColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FAF_DGV.GridColor = TS_ThemeEngine.ColorMode(theme, "DataGridColor");
                FAF_DGV.DefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                FAF_DGV.DefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                FAF_DGV.AlternatingRowsDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FAF_DGV.ColumnHeadersDefaultCellStyle.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FAF_DGV.ColumnHeadersDefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FAF_DGV.ColumnHeadersDefaultCellStyle.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                FAF_DGV.DefaultCellStyle.SelectionBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                FAF_DGV.DefaultCellStyle.SelectionForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                Progress_BG.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                Progress_FE.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                //
                PanelControl.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                //
                Label_Password.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                TextBox_Password.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextBox_Password.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                Label_SaveFolder.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                //
                CheckOrjFileDelete.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                CheckOrjFileDelete.CheckedColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                CheckOrjFileDelete.CheckMarkColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                CheckOrjFileDelete.UncheckedBorderColor = TS_ThemeEngine.ColorMode(theme, "CheckBoxUnCheckBorderColor");
                //
                TextBox_SaveFolder.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                TextBox_SaveFolder.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                Label_Compress.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                //
                var combinedBtnsControls = PanelBtns.Controls.Cast<Control>().Concat(PanelControl.Controls.Cast<Control>());
                foreach (Control control in combinedBtnsControls)
                {
                    if (control is Button button)
                    {
                        button.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                        button.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.BorderColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.MouseDownBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                        button.FlatAppearance.MouseOverBackColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                    }
                }
                //
                Combo_Compress.BackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                Combo_Compress.ForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                Combo_Compress.HoverBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                Combo_Compress.ButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                Combo_Compress.HoverButtonColor = TS_ThemeEngine.ColorMode(theme, "AccentColorHover");
                Combo_Compress.ArrowColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                Combo_Compress.BorderColor = TS_ThemeEngine.ColorMode(theme, "DataGridColor");
                Combo_Compress.FocusedBorderColor = TS_ThemeEngine.ColorMode(theme, "DataGridColor");
                Combo_Compress.DisabledBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                Combo_Compress.DisabledForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                Combo_Compress.DisabledButtonColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                Combo_Compress.DisabledArrowColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor2");
                Combo_Compress.HoverForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_LabelColor1");
                Combo_Compress.SelectedBackColor = TS_ThemeEngine.ColorMode(theme, "TSBT_AccentColor");
                Combo_Compress.SelectedForeColor = TS_ThemeEngine.ColorMode(theme, "TSBT_BGColor");
                //
                Software_other_page_preloader();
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
        private void Software_other_page_preloader()
        {
            // PASSWORD GENERATOR
            try
            {
                EncryphixPasswordGenerator software_pass_generator = new EncryphixPasswordGenerator();
                string software_pass_generator_name = "encryphix_password_generator";
                software_pass_generator.Name = software_pass_generator_name;
                if (Application.OpenForms[software_pass_generator_name] != null)
                {
                    software_pass_generator = (EncryphixPasswordGenerator)Application.OpenForms[software_pass_generator_name];
                    software_pass_generator.Password_generator_preloader();
                }
            }
            catch (Exception) { }
            // SOFTWARE ABOUT
            try
            {
                EncryphixAbout software_about = new EncryphixAbout();
                string software_about_name = "encryphix_about";
                software_about.Name = software_about_name;
                if (Application.OpenForms[software_about_name] != null)
                {
                    software_about = (EncryphixAbout)Application.OpenForms[software_about_name];
                    software_about.About_Preloader();
                }
            }
            catch (Exception) { }
        }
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
        private void Lang_engine(string lang_type, string lang_code)
        {
            try
            {
                lang_path = lang_type;
                lang = lang_code;
                // GLOBAL ENGINE
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                // PROTECTION ERRORS
                TSProtectionErrorMessages.Messages["FolderEncryptionError"] = software_lang.TSReadLangs("TSProtection", "tsp_folder_encryption_error");
                TSProtectionErrorMessages.Messages["SaltReadError"] = software_lang.TSReadLangs("TSProtection", "tsp_salt_read_error");
                TSProtectionErrorMessages.Messages["FileTypeReadError"] = software_lang.TSReadLangs("TSProtection", "tsp_file_type_read_error");
                TSProtectionErrorMessages.Messages["ExtLengthReadError"] = software_lang.TSReadLangs("TSProtection", "tsp_ext_length_read_error");
                TSProtectionErrorMessages.Messages["InvalidExtensionLength"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_extension_length_error");
                TSProtectionErrorMessages.Messages["ExtensionReadError"] = software_lang.TSReadLangs("TSProtection", "tsp_extension_read_error");
                TSProtectionErrorMessages.Messages["IVReadError"] = software_lang.TSReadLangs("TSProtection", "tsp_iv_read_error");
                TSProtectionErrorMessages.Messages["InvalidPasswordOrCorruptFile"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_password_or_corrupt_file");
                TSProtectionErrorMessages.Messages["AccessError"] = software_lang.TSReadLangs("TSProtection", "tsp_access_error");
                TSProtectionErrorMessages.Messages["UnknownError"] = software_lang.TSReadLangs("TSProtection", "tsp_unknown_error");
                TSProtectionErrorMessages.Messages["InvalidFolderPath"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_folder_path");
                TSProtectionErrorMessages.Messages["InvalidPassword"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_password");
                TSProtectionErrorMessages.Messages["FolderNotFound"] = software_lang.TSReadLangs("TSProtection", "tsp_folder_not_found");
                TSProtectionErrorMessages.Messages["InvalidInputFile"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_input_file");
                TSProtectionErrorMessages.Messages["InvalidOutputFile"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_output_file");
                TSProtectionErrorMessages.Messages["FileNotFound"] = software_lang.TSReadLangs("TSProtection", "tsp_file_not_found");
                TSProtectionErrorMessages.Messages["CorruptedFileOrTampered"] = software_lang.TSReadLangs("TSProtection", "tsp_corrupted_file_or_tampered");
                TSProtectionErrorMessages.Messages["HMACReadError"] = software_lang.TSReadLangs("TSProtection", "tsp_hmac_read_error");
                TSProtectionErrorMessages.Messages["InvalidSession"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_session");
                TSProtectionErrorMessages.Messages["InvalidPath"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_path");
                TSProtectionErrorMessages.Messages["InvalidDirectory"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_directory");
                TSProtectionErrorMessages.Messages["UnsafePath"] = software_lang.TSReadLangs("TSProtection", "tsp_unsafe_path");
                TSProtectionErrorMessages.Messages["SourceChanged"] = software_lang.TSReadLangs("TSProtection", "tsp_source_changed");
                TSProtectionErrorMessages.Messages["UnsafeLink"] = software_lang.TSReadLangs("TSProtection", "tsp_unsafe_link");
                TSProtectionErrorMessages.Messages["ExistingOutput"] = software_lang.TSReadLangs("TSProtection", "tsp_existing_output");
                TSProtectionErrorMessages.Messages["CleanupFailed"] = software_lang.TSReadLangs("TSProtection", "tsp_cleanup_failed");
                TSProtectionErrorMessages.Messages["InvalidMetadata"] = software_lang.TSReadLangs("TSProtection", "tsp_invalid_metadata");
                TSProtectionErrorMessages.Messages["UnsupportedFormat"] = software_lang.TSReadLangs("TSProtection", "tsp_unsupported_format");
                TSProtectionErrorMessages.Messages["UnsafeArchive"] = software_lang.TSReadLangs("TSProtection", "tsp_unsafe_archive");
                TSProtectionErrorMessages.Messages["ArchiveLimit"] = software_lang.TSReadLangs("TSProtection", "tsp_archive_limit");
                TSProtectionErrorMessages.Messages["OutputInsideSource"] = software_lang.TSReadLangs("TSProtection", "tsp_output_inside_source");
                TSProtectionErrorMessages.Messages["OperationCancelled"] = software_lang.TSReadLangs("TSProtection", "tsp_operation_cancelled");
                TSProtectionErrorMessages.Messages["FileUnreadable"] = software_lang.TSReadLangs("TSProtection", "tsp_file_unreadable");
                TSProtectionErrorMessages.Messages["OutputSavedOriginalKept"] = software_lang.TSReadLangs("TSProtection", "tsp_output_saved_original_kept");
                TSProtectionErrorMessages.Messages["OutputSavedCleanupFailed"] = software_lang.TSReadLangs("TSProtection", "tsp_output_saved_cleanup_failed");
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
                // STARTUP MODE
                startupToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_start");
                windowedToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_windowed");
                fullScreenToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderViewMode", "header_view_mode_full_screen");
                // SAFETY WARNINGS
                safetyWarningsToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_safety_warnings");
                safetyWarningsOnToolStripMenuItem.Text = software_lang.TSReadLangs("SafetyWarnings", "sw_on");
                safetyWarningsOffToolStripMenuItem.Text = software_lang.TSReadLangs("SafetyWarnings", "sw_off");
                // UPDATE
                checkForUpdatesToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_update");
                // PASSWORD GENERATOR
                passwordGeneratorToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_pass_gen");
                // DONATE
                donateToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_donate");
                // ABOUT
                aboutToolStripMenuItem.Text = software_lang.TSReadLangs("HeaderMenu", "header_menu_about");
                // UI
                FAF_DGV.Columns[0].HeaderText = software_lang.TSReadLangs("EncryphixGraphics", "eg_faf_path");
                FAF_DGV.Columns[1].HeaderText = software_lang.TSReadLangs("EncryphixGraphics", "eg_faf_type");
                FAF_DGV.Columns[2].HeaderText = software_lang.TSReadLangs("EncryphixGraphics", "eg_faf_size");
                FAF_DGV.Columns[3].HeaderText = software_lang.TSReadLangs("EncryphixGraphics", "eg_faf_status");
                // DGV LAST ROW CHANGER
                if (FAF_DGV.Rows.Count > 0)
                {
                    string encryptedText = software_lang.TSReadLangs("EncryphixUI", "eui_encrypted_text");
                    string decryptedText = software_lang.TSReadLangs("EncryphixUI", "eui_decrypted_text");
                    string fileText = software_lang.TSReadLangs("EncryphixUI", "eui_file");
                    string folderText = software_lang.TSReadLangs("EncryphixUI", "eui_folder");
                    for (int i = 0; i < FAF_DGV.Rows.Count; i++)
                    {
                        var row = FAF_DGV.Rows[i];
                        string path = row.Cells[0].Value?.ToString();
                        if (!string.IsNullOrEmpty(path))
                        {
                            row.Cells[1].Value = File.Exists(path) ? fileText : folderText;
                            bool isEncrypted = string.Equals(Path.GetExtension(path), EncryptedExtension, StringComparison.OrdinalIgnoreCase);
                            row.Cells[3].Value = isEncrypted ? encryptedText : decryptedText;
                        }
                    }
                }
                //
                BtnSelect.Text = " " + software_lang.TSReadLangs("EncryphixGraphics", "eg_select");
                Label_Password.Text = software_lang.TSReadLangs("EncryphixGraphics", "eg_password_label");
                Label_SaveFolder.Text = software_lang.TSReadLangs("EncryphixGraphics", "eg_saved_folder_label");
                CheckOrjFileDelete.Text = software_lang.TSReadLangs("EncryphixGraphics", "eg_saved_orj_file_label");
                //
                UpdateOperationOptions(software_lang);
                //
                BtnBurner.Text = p_mode ? " " + software_lang.TSReadLangs("EncryphixUI", "eui_decrypt_text") : " " + software_lang.TSReadLangs("EncryphixUI", "eui_encrypt_text");
                //
                MainToolTip.RemoveAll();
                MainToolTip.SetToolTip(BtnShowPassword, p_visible ? software_lang.TSReadLangs("EncryphixGraphics", "eg_password_show_hover") : software_lang.TSReadLangs("EncryphixGraphics", "eg_password_hide_hover"));
                MainToolTip.SetToolTip(BtnRndPssGen, software_lang.TSReadLangs("EncryphixGraphics", "eg_password_generate_hover"));
                MainToolTip.SetToolTip(BtnCopyPassword, software_lang.TSReadLangs("EncryphixGraphics", "eg_password_copy_hover"));
                MainToolTip.SetToolTip(BtnSavePath, software_lang.TSReadLangs("EncryphixGraphics", "eg_saved_folder_hover"));
                MainToolTip.SetToolTip(CheckOrjFileDelete, software_lang.TSReadLangs("EncryphixGraphics", "eg_saved_orj_file_hover"));
                //
                Software_other_page_preloader();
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

        // SAFETY WARNINGS SETINGS
        // ======================================================================================================
        private ToolStripMenuItem selected_safety_mode = null;
        private void Safety_warnings_mode_active(object target_safety_mode)
        {
            if (target_safety_mode == null)
                return;
            ToolStripMenuItem clicked_safety_mode = (ToolStripMenuItem)target_safety_mode;
            if (selected_safety_mode == clicked_safety_mode)
                return;
            Safety_warnings_mode_deactive();
            selected_safety_mode = clicked_safety_mode;
            selected_safety_mode.Checked = true;
        }
        private void Safety_warnings_mode_deactive()
        {
            foreach (ToolStripMenuItem disabled_safety in safetyWarningsToolStripMenuItem.DropDownItems)
            {
                disabled_safety.Checked = false;
            }
        }
        private void SafetyOnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (safety_warnings_status != 1) { safety_warnings_status = 1; Safety_warnings_mode_settings("1"); Safety_warnings_mode_active(sender); }
        }
        private void SafetyOffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (safety_warnings_status != 0) { safety_warnings_status = 0; Safety_warnings_mode_settings("0"); Safety_warnings_mode_active(sender); }
        }
        private void Safety_warnings_mode_settings(string get_safety_warnings_value)
        {
            try
            {
                TSSettingsModule software_setting_save = new TSSettingsModule(ts_sf);
                software_setting_save.TSWriteSettings(ts_settings_container, "SafetyWarnings", get_safety_warnings_value);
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

        private bool CanRunUpdateCheck() => !IsDisposed && !Disposing;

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
        // PASSWORD GENERATOR
        // ======================================================================================================
        private void PasswordGeneratorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<EncryphixPasswordGenerator>("encryphix_password_generator", "header_menu_pass_gen");
        }
        // ABOUT
        // ======================================================================================================
        private void AboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TSToolLauncher<EncryphixAbout>("encryphix_about", "header_menu_about");
        }
        // EXIT
        // ======================================================================================================
        private void Encryphix_FormClosing(object sender, FormClosingEventArgs e)
        {
            _selectionCancellation?.Cancel();
            if (_isProcessing)
            {
                e.Cancel = true;
                TSGetLangs software_lang = new TSGetLangs(lang_path);
                TS_MessageBoxEngine.TS_MessageBox(this, 2, string.Format(software_lang.TSReadLangs("EncryphixUI", "eui_processing_close"), "\n\n"));
                return;
            }
            TextBox_Password.Text = string.Empty;
            TextBox_Password.ClearUndo();
            TSClipboardSecurity.ClearOwnClipboardIfPresent();
            try { SystemEvents.UserPreferenceChanged -= SystemEvents_UserPreferenceChanged; } catch { }
            Application.Exit();
        }
    }
}