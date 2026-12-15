using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HubeSoft.Design;

namespace HubeSoft.HEIC2AVIF
{
    /// <summary>
    /// Hauptfenster im HubeSoft-Design. Aufbau von oben nach unten:
    /// Menüzeile · Kopfbereich · Karte „Fotos“ (Werkzeugleiste + Liste bzw. Ablagefläche) ·
    /// Karte „Einstellungen“ (je Zeile: Bezeichnung | Eingaben | Hinweis) · Aktionsleiste (Status, Fortschritt, Hauptknopf).
    /// </summary>
    internal sealed class MainForm : ThemedForm
    {
        // „&“ markiert das Tastenkürzel (Alt + Buchstabe); jedes Kürzel nur einmal vergeben.
        // Vergeben: D A H (Menü) · T E L (Fotos) · O N S Q G R M (Einstellungen) · U C (Aktionsleiste)
        private const string StartText = "In AVIF &umwandeln";
        private const string CancelText = "Abbre&chen";

        /// <summary>Dateiendungen, die umgewandelt werden (AVIF selbst nicht).</summary>
        private static readonly string[] Extensions = { ".heic", ".heif", ".jpg", ".jpeg", ".png" };

        /// <summary>Verständliche Qualitätsstufe mit dem zugehörigen ImageMagick-Wert (-quality 1–100).</summary>
        private sealed class QualityLevel
        {
            public QualityLevel(string name, int value, string hint) { Name = name; Value = value; Hint = hint; }
            public string Name { get; }
            public int Value { get; }
            public string Hint { get; }
            public override string ToString() => Name;
        }

        // Gemessen an einem 18-MP-iPhone-Foto (heic:speed=8), Größen relativ zu „Sehr hoch“.
        // „Sehr hoch“ (80) entspricht in der Bildtreue (SSIM) einem JPG mit Qualität 92 bei ca. 58 % der Dateigröße.
        // Über 80 wächst die Datei deutlich (85: +11 %, 90: +33 %), ohne sichtbaren Gewinn.
        private static readonly QualityLevel[] QualityLevels =
        {
            new QualityLevel("Niedrig", 50, "kleinste Dateien (ca. ⅖) – Verluste bei genauem Hinsehen sichtbar"),
            new QualityLevel("Mittel", 60, "gut für Webseiten und E-Mail (ca. ⅗ der Dateigröße)"),
            new QualityLevel("Hoch", 70, "kaum sichtbarer Unterschied (ca. ⅘ der Dateigröße)"),
            new QualityLevel("Sehr hoch", 80, "kein sichtbarer Unterschied zum Original – empfohlen"),
        };
        private const int DefaultQualityIndex = 3;

        /// <summary>Höchstgröße (lange Kante) – es wird nur verkleinert.</summary>
        private sealed class SizeLevel
        {
            public SizeLevel(string name, int edge, string hint) { Name = name; Edge = edge; Hint = hint; }
            public string Name { get; }
            public int Edge { get; }
            public string Hint { get; }
            public override string ToString() => Name;
        }

        private static readonly SizeLevel[] SizeLevels =
        {
            new SizeLevel("Originalgröße", 0, "Bildgröße bleibt unverändert"),
            new SizeLevel("3840 Pixel", 3840, "lange Kante höchstens 3840 Pixel – 4K-Bildschirme"),
            new SizeLevel("2560 Pixel", 2560, "lange Kante höchstens 2560 Pixel – große Bilder auf Webseiten"),
            new SizeLevel("1920 Pixel", 1920, "lange Kante höchstens 1920 Pixel – Full HD, Bildergalerien"),
            new SizeLevel("1280 Pixel", 1280, "lange Kante höchstens 1280 Pixel – Bilder im Fließtext"),
        };

        // Schlüssel in einstellungen.ini
        private const string KeyQuality = "Qualitaet";
        private const string KeyMaxEdge = "MaxKante";
        private const string KeyStrip = "MetadatenEntfernen";

        /// <summary>Ein Listeneintrag: Quelldatei und Status des letzten Laufs.</summary>
        private sealed class Entry
        {
            public Entry(string path) { Path = path; }
            public string Path { get; }
            public StatusKind Kind { get; set; } = StatusKind.Ready;
            /// <summary>Erzeugte AVIF-Datei nach erfolgreicher Umwandlung, sonst null.</summary>
            public string Target { get; set; }
            public bool Done => Kind == StatusKind.Ok;
        }

        private readonly Converter converter;
        private readonly HashSet<string> known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Menü
        private readonly MenuStrip menu = new MenuStrip();
        private readonly ToolStripMenuItem mnuFile = new ToolStripMenuItem("&Datei");
        private readonly ToolStripMenuItem mnuAdd = new ToolStripMenuItem("Fotos &hinzufügen …") { ShortcutKeys = Keys.Control | Keys.O };
        private readonly ToolStripMenuItem mnuExit = new ToolStripMenuItem("&Beenden");
        private readonly ToolStripMenuItem mnuHelp = new ToolStripMenuItem("&Hilfe");
        private readonly ToolStripMenuItem mnuWebsite = new ToolStripMenuItem("HubeSoft im &Web (hubesoft.de)");
        private readonly ToolStripMenuItem mnuAbout = new ToolStripMenuItem("Ü&ber " + AppInfo.Name + " …");

        // Kopf und Karte „Fotos“
        private readonly HeaderBanner header = new HeaderBanner();
        private readonly CardPanel listCard = new CardPanel();
        private readonly HintLabel lblCount = new HintLabel();
        private readonly Button btnAdd = new Button { Text = "Fo&tos hinzufügen …" };
        private readonly Button btnRemove = new Button { Text = "Markierte &entfernen" };
        private readonly Button btnClear = new Button { Text = "Liste &leeren" };
        private readonly ThemedListView list = new ThemedListView();
        private readonly DropZone dropZone = new DropZone();

        // Karte „Einstellungen“ – Bezeichnung (mit Tastenkürzel) immer direkt vor ihrem Feld
        private readonly Label lblTarget = new Label { Text = "Speicherort:" };
        private readonly RadioButton rbOriginal = new RadioButton { Text = "Ordner des &Originals", AutoSize = true, Checked = true };
        private readonly RadioButton rbOther = new RadioButton { Text = "a&nderer Ordner:", AutoSize = true };
        private readonly TextBox txtTarget = new TextBox { BorderStyle = BorderStyle.FixedSingle };
        private readonly Button btnTarget = new Button { Text = "Durch&suchen …" };
        private readonly Label lblQuality = new Label { Text = "AVIF-&Qualität:" };
        private readonly ComboBox cboQuality = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly HintLabel lblQualityHint = new HintLabel();
        private readonly Label lblSize = new Label { Text = "Maximale &Größe:" };
        private readonly ComboBox cboSize = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly HintLabel lblSizeHint = new HintLabel();
        private readonly Label lblOptions = new Label { Text = "Optionen:" };
        private readonly CheckBox chkOverwrite = new CheckBox { Text = "vorhandene AVIFs übe&rschreiben", AutoSize = true };
        private readonly CheckBox chkStrip = new CheckBox { Text = "&Metadaten entfernen (GPS, Kamera, Aufnahmedatum)", AutoSize = true };

        // Aktionsleiste
        private readonly Label lblStatus = new Label { AutoSize = false, AutoEllipsis = true, UseMnemonic = false };
        private readonly HintLabel lblDetail = new HintLabel { AutoSize = false, AutoEllipsis = true };
        private readonly SlimProgressBar progress = new SlimProgressBar();
        private readonly Button btnStart = new Button { Text = StartText };

        private CancellationTokenSource cts;   // != null, solange eine Umwandlung läuft
        private bool closeWhenDone;

        private bool Running => cts != null;

        /// <summary>0 = fertig ohne Fehler, 1 = mit Fehlern, 2 = abgebrochen.</summary>
        public int ExitCode { get; private set; }

        public MainForm(Converter converter, string[] startPaths)
        {
            this.converter = converter;
            InitThemeMode(Settings.LoadTheme());
            ThemeModeChanged += (s, e) => Settings.SaveTheme(ThemeMode);
            BuildUi();
            LoadOptions();
            WireEvents();
            UpdateUi();
            SetStatus(lblStatus, "Bereit – bitte Fotos hinzufügen.", announce: false);
            if (startPaths != null && startPaths.Length > 0) Shown += (s, e) => AddPaths(startPaths);
        }

        // ------------------------------------------------------------------ Aufbau

        private void BuildUi()
        {
            Text = $"{AppInfo.Name} – Fotos in AVIF umwandeln";   // Version steht im „Über“-Dialog
            Size = new Size(S(1000), S(780));
            MinimumSize = new Size(S(880), S(660));
            AllowDrop = true;
            Icon appIcon = LoadAppIcon(32);
            if (appIcon != null) Icon = appIcon;

            // Menüzeile
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuAdd, new ToolStripSeparator(), mnuExit });
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuWebsite, new ToolStripSeparator(), mnuAbout });
            menu.Items.AddRange(new ToolStripItem[] { mnuFile, CreateThemeMenu(), mnuHelp });
            menu.Font = Font;
            menu.Padding = new Padding(S(8), S(2), 0, S(2));
            menu.AccessibleName = "Menüzeile";
            MainMenuStrip = menu;

            // Kopfbereich
            header.Dock = DockStyle.Top;
            header.Height = S(76);
            header.Padding = new Padding(S(20), 0, S(20), 0);
            header.Gap = S(14);
            header.Title = AppInfo.Name;
            header.Subtitle = "HEIC-, JPG- und PNG-Fotos in AVIF umwandeln – kleine Dateien für Webseiten, lokal und ohne Upload";
            header.TitleFont = FontOf(6f, FontStyle.Bold);
            header.SubtitleFont = Font;
            Icon big = LoadAppIcon(S(44));
            if (big != null) header.Logo = big.ToBitmap();
            header.AccessibleName = AppInfo.Name + " – " + AppInfo.Description;
            header.AllowDrop = true;

            BuildListCard();
            CardTable settingsCard = BuildSettingsCard();
            TableLayoutPanel actionBar = BuildActionBar();

            // Hauptraster: Fotos (füllt) · Einstellungen · Aktionsleiste
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
            root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.Padding = new Padding(S(20), S(16), S(20), S(16));
            listCard.Dock = DockStyle.Fill;
            listCard.Margin = new Padding(0, 0, 0, S(12));
            settingsCard.Margin = new Padding(0, 0, 0, S(14));
            actionBar.Dock = DockStyle.Fill;
            actionBar.Margin = Padding.Empty;
            root.Controls.Add(listCard, 0, 0);
            root.Controls.Add(settingsCard, 0, 1);
            root.Controls.Add(actionBar, 0, 2);

            // Reihenfolge wichtig für das Docking: Fill zuerst, Menüzeile zuletzt (ganz oben)
            Controls.Add(root);
            Controls.Add(header);
            Controls.Add(menu);

            // Tab-Reihenfolge = Lesereihenfolge
            int tab = 0;
            foreach (Control c in new Control[] { root, listCard, settingsCard, actionBar })
                c.TabIndex = tab++;
        }

        private void BuildListCard()
        {
            listCard.Radius = S(8);
            listCard.Padding = new Padding(S(16), S(12), S(16), S(16));

            // Werkzeugleiste: Titel · Anzahl · (Abstand) · Knöpfe – alle vertikal mittig
            TableLayoutPanel toolbar = NewRow(6, 2);
            toolbar.Dock = DockStyle.Top;
            lblCount.Anchor = AnchorStyles.Left;
            lblCount.Margin = new Padding(0, S(2), 0, 0);
            int t = 0;
            foreach (Button b in new[] { btnAdd, btnRemove, btnClear })
            {
                PrepareButton(b);
                b.Margin = new Padding(S(8), 0, 0, 0);
                b.TabIndex = t++;
            }
            toolbar.Controls.Add(NewCardTitle("Fotos"), 0, 0);
            toolbar.Controls.Add(lblCount, 1, 0);
            toolbar.Controls.Add(new Label { AutoSize = true, Margin = Padding.Empty }, 2, 0);
            toolbar.Controls.Add(btnAdd, 3, 0);
            toolbar.Controls.Add(btnRemove, 4, 0);
            toolbar.Controls.Add(btnClear, 5, 0);

            var spacer = new Panel { Dock = DockStyle.Top, Height = S(12) };

            // Liste und Ablagefläche teilen sich den Platz; sichtbar ist je nach Inhalt eins von beiden
            var host = new Panel { Dock = DockStyle.Fill };
            list.Dock = DockStyle.Fill;
            list.AllowDrop = true;
            list.SetRowHeight(34);
            list.Columns.Add("Datei", S(240));
            list.Columns.Add("Ordner", S(340));
            list.Columns.Add("Status", S(280));
            list.PathColumn = 1;
            list.SubtleColumns = new[] { 1 };
            list.StatusColumn = 2;
            list.StatusOf = item => ((Entry)item.Tag).Kind;
            list.AccessibleName = "Fotoliste";
            list.AccessibleDescription = "Zur Umwandlung vorgemerkte Fotos mit Status. Entf entfernt markierte Einträge, Doppelklick zeigt die Datei im Explorer.";

            dropZone.Dock = DockStyle.Fill;
            dropZone.AllowDrop = true;
            dropZone.Radius = S(8);
            dropZone.MainText = "HEIC-, JPG- oder PNG-Fotos oder ganze Ordner hierher ziehen";
            dropZone.SubText = "oder hier klicken, um Fotos auszuwählen";
            dropZone.MainFont = FontOf(3f);
            dropZone.AccessibleName = "Fotos hinzufügen – oder Fotos und Ordner hierher ziehen";

            host.Controls.Add(list);
            host.Controls.Add(dropZone);
            listCard.Controls.Add(host);
            listCard.Controls.Add(spacer);
            listCard.Controls.Add(toolbar);
            toolbar.TabIndex = 0;
            spacer.TabIndex = 1;
            host.TabIndex = 2;
        }

        /// <summary>Karte „Einstellungen“: je Zeile ein Raster aus Bezeichnung und Eingaben (siehe SettingsRow).</summary>
        private CardTable BuildSettingsCard()
        {
            AlignLabels(lblTarget, lblQuality, lblSize, lblOptions);   // Eingaben beginnen an einer Kante

            PrepareButton(btnTarget);
            btnTarget.AccessibleName = "Ausgabeordner auswählen";
            txtTarget.Anchor = AnchorStyles.Left | AnchorStyles.Right;   // füllt die Zeile
            txtTarget.AccessibleName = "Ausgabeordner";

            cboQuality.Items.AddRange(QualityLevels);
            cboQuality.Width = S(150);
            cboQuality.AccessibleName = "AVIF-Qualität";

            cboSize.Items.AddRange(SizeLevels);
            cboSize.Width = S(150);
            cboSize.AccessibleName = "Maximale Größe";

            chkStrip.AccessibleDescription =
                "Entfernt EXIF- und XMP-Daten wie Aufnahmeort, Kamera und Aufnahmedatum – empfohlen für Bilder, die veröffentlicht werden. Das Farbprofil bleibt erhalten.";

            return NewSettingsCard(
                SettingsRow(3, lblTarget, rbOriginal, rbOther, txtTarget, btnTarget),
                SettingsRow(3, lblQuality, cboQuality, lblQualityHint),
                SettingsRow(3, lblSize, cboSize, lblSizeHint),
                SettingsRow(3, lblOptions, chkOverwrite, chkStrip));
        }

        private TableLayoutPanel BuildActionBar()
        {
            var bar = new TableLayoutPanel { AutoSize = true, ColumnCount = 2, RowCount = 3 };
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            for (int i = 0; i < 3; i++) bar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            int lineH = TextRenderer.MeasureText("Ag", Font).Height;
            lblStatus.Height = lineH + S(2);
            lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            lblStatus.Margin = new Padding(S(2), 0, S(24), S(2));
            lblDetail.Height = lineH + S(2);
            lblDetail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblDetail.Margin = new Padding(S(2), 0, S(24), S(6));
            lblDetail.AccessibleName = "Aktuelles Foto";
            progress.Height = S(8);
            progress.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            progress.Margin = new Padding(S(2), 0, S(24), 0);
            progress.AccessibleName = "Fortschritt der Umwandlung";

            PrepareButton(btnStart, primary: true);
            btnStart.Anchor = AnchorStyles.Right;
            btnStart.Margin = Padding.Empty;

            bar.Controls.Add(lblStatus, 0, 0);
            bar.Controls.Add(lblDetail, 0, 1);
            bar.Controls.Add(progress, 0, 2);
            bar.Controls.Add(btnStart, 1, 0);
            bar.SetRowSpan(btnStart, 3);
            return bar;
        }

        private static Icon LoadAppIcon(int size)
        {
            try
            {
                using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.ico"))
                    return s == null ? null : new Icon(s, size, size);
            }
            catch { return null; }
        }

        // ------------------------------------------------------------------ Einstellungen

        private void LoadOptions()
        {
            int q = int.TryParse(Settings.Get(KeyQuality), out int qv) ? qv : QualityLevels[DefaultQualityIndex].Value;
            int qi = Array.FindIndex(QualityLevels, l => l.Value == q);
            cboQuality.SelectedIndex = qi >= 0 ? qi : DefaultQualityIndex;

            int edge = int.TryParse(Settings.Get(KeyMaxEdge), out int ev) ? ev : 0;
            int si = Array.FindIndex(SizeLevels, l => l.Edge == edge);
            cboSize.SelectedIndex = si >= 0 ? si : 0;

            chkStrip.Checked = Settings.Get(KeyStrip) == "1";
            ShowHints();
        }

        private void SaveOptions()
        {
            Settings.Set(KeyQuality, ((QualityLevel)cboQuality.SelectedItem).Value.ToString());
            Settings.Set(KeyMaxEdge, ((SizeLevel)cboSize.SelectedItem).Edge.ToString());
            Settings.Set(KeyStrip, chkStrip.Checked ? "1" : "0");
        }

        /// <summary>Hinweise rechts neben den Auswahllisten; Screenreader lesen sie als Beschreibung vor.</summary>
        private void ShowHints()
        {
            string qh = ((QualityLevel)cboQuality.SelectedItem).Hint;
            lblQualityHint.Text = qh;
            cboQuality.AccessibleDescription = qh;
            string sh = ((SizeLevel)cboSize.SelectedItem).Hint;
            lblSizeHint.Text = sh;
            cboSize.AccessibleDescription = sh;
        }

        // ------------------------------------------------------------------ Ereignisse

        private void WireEvents()
        {
            foreach (Control c in new Control[] { this, list, dropZone, header })
            {
                c.DragEnter += (s, e) =>
                {
                    bool ok = !Running && e.Data.GetDataPresent(DataFormats.FileDrop);
                    e.Effect = ok ? DragDropEffects.Copy : DragDropEffects.None;
                    dropZone.IsDragTarget = ok && s == dropZone;
                };
                c.DragDrop += (s, e) =>
                {
                    dropZone.IsDragTarget = false;
                    if (!Running && e.Data.GetData(DataFormats.FileDrop) is string[] paths) AddPaths(paths);
                };
            }
            dropZone.DragLeave += (s, e) => dropZone.IsDragTarget = false;
            dropZone.Activated += (s, e) => ChooseFiles();

            list.ItemSelectionChanged += (s, e) => UpdateUi();
            list.KeyDown += (s, e) => { if (e.KeyCode == Keys.Delete) RemoveSelected(); };
            // Doppelklick zeigt das AVIF (falls schon umgewandelt) bzw. das Original im Explorer
            list.DoubleClick += (s, e) =>
            {
                if (list.SelectedItems.Count == 0) return;
                var item = list.SelectedItems[0];
                var entry = (Entry)item.Tag;
                string path = entry.Target != null && File.Exists(entry.Target) ? entry.Target : entry.Path;
                if (File.Exists(path)) Process.Start("explorer.exe", $"/select,\"{path}\"");
            };

            btnAdd.Click += (s, e) => ChooseFiles();
            btnRemove.Click += (s, e) => RemoveSelected();
            btnClear.Click += (s, e) =>
            {
                if (Running) return;
                list.Items.Clear();
                known.Clear();
                progress.Value = 0;
                UpdateUi();
                SetStatus(lblStatus, "Bereit – bitte Fotos hinzufügen.", announce: false);
            };

            rbOriginal.CheckedChanged += (s, e) => UpdateTargetFields();
            rbOther.CheckedChanged += (s, e) => UpdateTargetFields();
            txtTarget.EnabledChanged += (s, e) => StyleTargetBox();
            UpdateTargetFields();

            btnTarget.Click += (s, e) =>
            {
                using (var dlg = new FolderBrowserDialog { Description = "Ausgabeordner für die AVIF-Dateien wählen", ShowNewFolderButton = true })
                {
                    if (Directory.Exists(txtTarget.Text)) dlg.SelectedPath = txtTarget.Text;
                    if (dlg.ShowDialog(this) == DialogResult.OK) txtTarget.Text = dlg.SelectedPath;
                }
            };

            cboQuality.SelectedIndexChanged += (s, e) => { ShowHints(); SaveOptions(); };
            cboSize.SelectedIndexChanged += (s, e) => { ShowHints(); SaveOptions(); };
            chkStrip.CheckedChanged += (s, e) => SaveOptions();

            mnuAdd.Click += (s, e) => ChooseFiles();
            mnuExit.Click += (s, e) => Close();
            mnuWebsite.Click += (s, e) => OpenWebsite();
            mnuAbout.Click += (s, e) => ShowAbout();

            btnStart.Click += (s, e) => StartOrCancel();

            FormClosing += (s, e) =>
            {
                if (!Running) return;
                // erst die laufende Umwandlung sauber beenden, dann schließen
                closeWhenDone = true;
                cts.Cancel();
                btnStart.Enabled = false;
                e.Cancel = true;
            };
        }

        protected override void OnApplyTheme(Palette p) => StyleTargetBox();

        /// <summary>Eingabefeld „anderer Ordner“: gesperrt sichtbar gedämpft, sonst wie ein Eingabefeld.</summary>
        private void StyleTargetBox()
        {
            if (Palette.IsHighContrast) return;
            txtTarget.BackColor = txtTarget.Enabled ? Palette.InputBack : Palette.DisabledBack;
            txtTarget.ForeColor = Palette.Text;
        }

        private void UpdateTargetFields()
        {
            txtTarget.Enabled = rbOther.Checked && !Running;
            btnTarget.Enabled = rbOther.Checked && !Running;
        }

        // ------------------------------------------------------------------ Liste

        private void ChooseFiles()
        {
            if (Running) return;
            using (var dlg = new OpenFileDialog
            {
                Title = "Fotos auswählen",
                Filter = "Fotos (*.heic;*.heif;*.jpg;*.jpeg;*.png)|*.heic;*.heif;*.jpg;*.jpeg;*.png|" +
                         "HEIC/HEIF-Fotos (*.heic;*.heif)|*.heic;*.heif|Alle Dateien (*.*)|*.*",
                Multiselect = true,
            })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) AddPaths(dlg.FileNames);
            }
        }

        private static bool IsPhoto(string path) =>
            Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

        private async void AddPaths(IEnumerable<string> paths)
        {
            if (Running) return;
            UseWaitCursor = true;
            int before = list.Items.Count;
            try
            {
                var input = paths.ToList();
                // Ordner rekursiv im Hintergrund durchsuchen, damit das Fenster nicht einfriert
                List<string> files = await Task.Run(() => CollectFiles(input));

                list.BeginUpdate();
                foreach (string f in files)
                {
                    if (!known.Add(f)) continue;   // keine Doppelten
                    var item = new ListViewItem(Path.GetFileName(f)) { Tag = new Entry(f), ToolTipText = f };
                    item.SubItems.Add(Path.GetDirectoryName(f));
                    item.SubItems.Add("bereit");
                    list.Items.Add(item);
                }
                list.EndUpdate();
            }
            finally
            {
                UseWaitCursor = false;
                UpdateUi();
                int added = list.Items.Count - before;
                SetStatus(lblStatus, added > 0
                    ? (added == 1 ? "1 Foto hinzugefügt." : $"{added:N0} Fotos hinzugefügt.")
                    : "Keine neuen Fotos gefunden (HEIC, HEIF, JPG, PNG).", announce: true);
            }
        }

        private static List<string> CollectFiles(IEnumerable<string> paths)
        {
            var result = new List<string>();
            foreach (string p in paths)
            {
                if (Directory.Exists(p)) Walk(p, result);
                else if (File.Exists(p) && IsPhoto(p)) result.Add(Path.GetFullPath(p));
            }
            return result;
        }

        private static void Walk(string dir, List<string> result)
        {
            // Fehler in einzelnen Ordnern (z. B. keine Berechtigung) überspringen statt abzubrechen
            try { result.AddRange(Directory.EnumerateFiles(dir).Where(IsPhoto).OrderBy(f => f, StringComparer.OrdinalIgnoreCase)); }
            catch { }
            try { foreach (string d in Directory.EnumerateDirectories(dir)) Walk(d, result); }
            catch { }
        }

        private void RemoveSelected()
        {
            if (Running) return;
            // gesammelt entfernen: erst danach neu zeichnen
            list.BeginUpdate();
            try
            {
                foreach (ListViewItem item in list.SelectedItems.Cast<ListViewItem>().ToList())
                {
                    known.Remove(((Entry)item.Tag).Path);
                    list.Items.Remove(item);
                }
            }
            finally { list.EndUpdate(); }
            UpdateUi();
        }

        private void SetResult(ListViewItem item, string text, StatusKind kind)
        {
            ((Entry)item.Tag).Kind = kind;
            item.SubItems[2].Text = text;
            item.ToolTipText = ((Entry)item.Tag).Path + "\n" + text;   // vollständiger Text, falls die Spalte zu schmal ist
            list.Invalidate(item.Bounds);
        }

        private void UpdateUi()
        {
            int n = list.Items.Count;
            bool empty = n == 0;
            list.Visible = !empty;
            dropZone.Visible = empty;
            lblCount.Text = empty ? "" : (n == 1 ? "1 Foto" : $"{n:N0} Fotos");
            btnRemove.Enabled = !Running && list.SelectedItems.Count > 0;
            btnClear.Enabled = !Running && !empty;
            btnStart.Enabled = Running ? !cts.IsCancellationRequested : !empty;
        }

        /// <summary>Während einer Umwandlung ist die Bearbeitung gesperrt.</summary>
        private void SetEditable(bool on)
        {
            foreach (Control c in new Control[] { btnAdd, rbOriginal, rbOther, cboQuality, cboSize, chkOverwrite, chkStrip })
                c.Enabled = on;
            mnuAdd.Enabled = on;
            dropZone.Enabled = on;
            UpdateTargetFields();
            btnStart.Text = on ? StartText : CancelText;
            UpdateUi();
        }

        // ------------------------------------------------------------------ Umwandlung

        private async void StartOrCancel()
        {
            if (Running)
            {
                cts.Cancel();
                btnStart.Enabled = false;
                SetStatus(lblStatus, "Wird abgebrochen …", announce: true);
                return;
            }

            string targetDir = null;
            if (rbOther.Checked)
            {
                targetDir = txtTarget.Text.Trim();
                if (targetDir.Length == 0 || !Directory.Exists(targetDir))
                {
                    MessageBox.Show(this, "Bitte einen vorhandenen Ausgabeordner wählen.", AppInfo.Name,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTarget.Focus();
                    return;
                }
            }

            var open = list.Items.Cast<ListViewItem>().Where(i => !((Entry)i.Tag).Done).ToList();
            if (open.Count == 0)
            {
                SetStatus(lblStatus, "Alle Fotos in der Liste sind bereits umgewandelt.", announce: true);
                return;
            }

            var options = new ConvertOptions
            {
                Quality = ((QualityLevel)cboQuality.SelectedItem).Value,
                MaxEdge = ((SizeLevel)cboSize.SelectedItem).Edge,
                StripMetadata = chkStrip.Checked,
            };
            bool overwrite = chkOverwrite.Checked;

            cts = new CancellationTokenSource();
            SetEditable(false);
            progress.Maximum = open.Count;
            progress.Value = 0;
            SetStatus(lblStatus, open.Count == 1 ? "Wandle 1 Foto um …" : $"Wandle {open.Count:N0} Fotos um …", announce: true);

            int ok = 0, skipped = 0, failed = 0, i = 0;
            long bytesBefore = 0, bytesAfter = 0;
            try
            {
                foreach (ListViewItem item in open)
                {
                    if (cts.IsCancellationRequested) break;
                    i++;
                    var entry = (Entry)item.Tag;
                    string dir = targetDir ?? Path.GetDirectoryName(entry.Path);
                    string target = Path.Combine(dir, Path.GetFileNameWithoutExtension(entry.Path) + ".avif");
                    entry.Target = null;

                    if (!File.Exists(entry.Path))
                    {
                        SetResult(item, "Fehler: Datei nicht mehr vorhanden", StatusKind.Error);
                        failed++;
                    }
                    else if (File.Exists(target) && !overwrite)
                    {
                        SetResult(item, "übersprungen – AVIF existiert bereits", StatusKind.Skipped);
                        skipped++;
                    }
                    else
                    {
                        SetResult(item, "wird umgewandelt …", StatusKind.Busy);
                        item.EnsureVisible();
                        lblStatus.Text = $"Wandle um: {i:N0} von {open.Count:N0}";
                        lblDetail.Text = entry.Path;
                        try
                        {
                            string error = await converter.ConvertAsync(entry.Path, target, options, cts.Token);
                            if (error == null)
                            {
                                long before = new FileInfo(entry.Path).Length, after = new FileInfo(target).Length;
                                bytesBefore += before;
                                bytesAfter += after;
                                entry.Target = target;   // für den Doppelklick
                                SetResult(item, $"umgewandelt – {FormatBytes(before)} → {FormatBytes(after)} ({Percent(before, after)})", StatusKind.Ok);
                                ok++;
                            }
                            else
                            {
                                SetResult(item, "Fehler: " + error, StatusKind.Error);
                                failed++;
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            SetResult(item, "abgebrochen", StatusKind.Canceled);
                        }
                        catch (Exception ex)
                        {
                            SetResult(item, "Fehler: " + ex.Message, StatusKind.Error);
                            failed++;
                        }
                    }
                    progress.Value = i;
                }
            }
            finally
            {
                bool canceled = cts.IsCancellationRequested;
                cts.Dispose();
                cts = null;
                lblDetail.Text = "";
                SetEditable(true);
                ExitCode = canceled ? 2 : (failed > 0 ? 1 : 0);
                string saved = ok > 0 ? $" Zusammen {FormatBytes(bytesBefore)} → {FormatBytes(bytesAfter)} ({Percent(bytesBefore, bytesAfter)})." : "";
                SetStatus(lblStatus,
                    $"{(canceled ? "Abgebrochen" : "Fertig")}: {ok:N0} umgewandelt, {skipped:N0} übersprungen, {failed:N0} Fehler.{saved}",
                    announce: true);
                if (closeWhenDone) Close();
            }
        }

        private static string Percent(long before, long after)
        {
            if (before <= 0) return "–";
            double d = (after - before) * 100.0 / before;
            return d <= 0 ? $"−{Math.Abs(d):N0} %" : $"+{d:N0} %";
        }

        private static string FormatBytes(long bytes)
        {
            string[] units = { "Bytes", "KB", "MB", "GB", "TB" };
            double v = bytes;
            int u = 0;
            while (v >= 1024 && u < units.Length - 1) { v /= 1024; u++; }
            return u == 0 ? $"{bytes:N0} Bytes" : $"{v:N1} {units[u]}";
        }

        // ------------------------------------------------------------------ Hilfe

        private void ShowAbout()
        {
            string text =
                $"{AppInfo.Name}  Version {AppInfo.Version} (64 Bit)\n" +
                $"{AppInfo.Description}\n\n" +
                $"{AppInfo.Copyright}\n" +
                "Lizenztext: siehe LICENSE.txt.\n\n" +
                $"Enthält ImageMagick {AppInfo.ImageMagickVersion(converter.MagickPath)}\n" +
                "© ImageMagick Studio LLC – ImageMagick-Lizenz\n" +
                "(siehe ImageMagick\\LICENSE.txt und NOTICE.txt).\n\n" +
                $"Webseite: {AppInfo.Website}\n\n" +
                "Webseite jetzt im Browser öffnen?";
            if (MessageBox.Show(this, text, "Über " + AppInfo.Name, MessageBoxButtons.YesNo, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                OpenWebsite();
        }

        private void OpenWebsite()
        {
            try { Process.Start(AppInfo.Website); }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Der Browser kann nicht geöffnet werden:\n{ex.Message}\n\nAdresse: {AppInfo.Website}",
                    AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
