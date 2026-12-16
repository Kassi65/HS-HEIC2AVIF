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
using static HubeSoft.HEIC2AVIF.Texte;

namespace HubeSoft.HEIC2AVIF
{
    /// <summary>
    /// Hauptfenster im HubeSoft-Design. Aufbau von oben nach unten:
    /// Menüzeile · Kopfbereich · Karte „Fotos“ (Werkzeugleiste + Liste bzw. Ablagefläche) ·
    /// Karte „Einstellungen“ (je Zeile: Bezeichnung | Eingaben | Hinweis) · Aktionsleiste (Status, Fortschritt, Hauptknopf).
    /// </summary>
    internal sealed class MainForm : ThemedForm
    {
        // „&“ markiert das Tastenkürzel (Alt + Buchstabe); jedes Kürzel je Sprache nur einmal vergeben.
        // Die Kürzel stehen in den Texten (Texte*.resx), z. B. de: D A P H (Menü) · T E L (Fotos) ·
        // O N S Q G R M (Einstellungen) · U C (Aktionsleiste)
        // Alle sichtbaren Texte setzt ApplyTexts() – nur so wirkt ein Sprachwechsel sofort.

        /// <summary>Dateiendungen, die umgewandelt werden (AVIF selbst nicht).</summary>
        private static readonly string[] Extensions = { ".heic", ".heif", ".jpg", ".jpeg", ".png" };

        /// <summary>Verständliche Qualitätsstufe mit dem zugehörigen ImageMagick-Wert (-quality 1–100).</summary>
        private sealed class QualityLevel
        {
            private readonly string key;
            public QualityLevel(string key, int value) { this.key = key; Value = value; }
            public int Value { get; }
            public string Hint => T("Hinweis_" + key);
            public override string ToString() => T("Stufe_" + key);
        }

        // Gemessen an einem 18-MP-iPhone-Foto (heic:speed=8), Größen relativ zu „Sehr hoch“.
        // „Sehr hoch“ (80) entspricht in der Bildtreue (SSIM) einem JPG mit Qualität 92 bei ca. 58 % der Dateigröße.
        // Über 80 wächst die Datei deutlich (85: +11 %, 90: +33 %), ohne sichtbaren Gewinn.
        private static readonly QualityLevel[] QualityLevels =
        {
            new QualityLevel("Niedrig", 50),
            new QualityLevel("Mittel", 60),
            new QualityLevel("Hoch", 70),
            new QualityLevel("SehrHoch", 80),
        };
        private const int DefaultQualityIndex = 3;

        /// <summary>Höchstgröße (lange Kante) – es wird nur verkleinert.</summary>
        private sealed class SizeLevel
        {
            public SizeLevel(int edge) { Edge = edge; }
            public int Edge { get; }
            public string Hint => Edge == 0 ? T("Hinweis_Original") : T("Hinweis_" + Edge);
            public override string ToString() => Edge == 0 ? T("Groesse_Original") : F("Groesse_Pixel", Edge);
        }

        private static readonly SizeLevel[] SizeLevels =
        {
            new SizeLevel(0),
            new SizeLevel(3840),
            new SizeLevel(2560),
            new SizeLevel(1920),
            new SizeLevel(1280),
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
            /// <summary>Statustext; als Funktion, damit er nach einem Sprachwechsel neu entsteht.</summary>
            public Func<string> Status { get; set; } = () => T("Ergebnis_Bereit");
            /// <summary>Erzeugte AVIF-Datei nach erfolgreicher Umwandlung, sonst null.</summary>
            public string Target { get; set; }
            public bool Done => Kind == StatusKind.Ok;
        }

        private readonly Converter converter;
        private readonly HashSet<string> known = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Menü
        private readonly MenuStrip menu = new MenuStrip();
        private readonly ToolStripMenuItem mnuFile = new ToolStripMenuItem();
        private readonly ToolStripMenuItem mnuAdd = new ToolStripMenuItem { ShortcutKeys = Keys.Control | Keys.O };
        private readonly ToolStripMenuItem mnuExit = new ToolStripMenuItem();
        private readonly ToolStripMenuItem mnuHelp = new ToolStripMenuItem();
        private readonly ToolStripMenuItem mnuWebsite = new ToolStripMenuItem();
        private readonly ToolStripMenuItem mnuAbout = new ToolStripMenuItem();
        private ToolStripMenuItem mnuTheme;
        private SprachMenu mnuLanguage;

        // Kopf und Karte „Fotos“
        private readonly HeaderBanner header = new HeaderBanner();
        private readonly CardPanel listCard = new CardPanel();
        private Label lblTitle;
        private readonly HintLabel lblCount = new HintLabel();
        private readonly Button btnAdd = new Button();
        private readonly Button btnRemove = new Button();
        private readonly Button btnClear = new Button();
        private readonly ThemedListView list = new ThemedListView();
        private readonly DropZone dropZone = new DropZone();

        // Karte „Einstellungen“ – Bezeichnung (mit Tastenkürzel) immer direkt vor ihrem Feld
        private readonly Label lblTarget = new Label();
        private readonly RadioButton rbOriginal = new RadioButton { AutoSize = true, Checked = true };
        private readonly RadioButton rbOther = new RadioButton { AutoSize = true };
        private readonly TextBox txtTarget = new TextBox { BorderStyle = BorderStyle.FixedSingle };
        private readonly Button btnTarget = new Button();
        private readonly Label lblQuality = new Label();
        private readonly ComboBox cboQuality = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly HintLabel lblQualityHint = new HintLabel();
        private readonly Label lblSize = new Label();
        private readonly ComboBox cboSize = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly HintLabel lblSizeHint = new HintLabel();
        private readonly Label lblOptions = new Label();
        private readonly CheckBox chkOverwrite = new CheckBox { AutoSize = true };
        private readonly CheckBox chkStrip = new CheckBox { AutoSize = true };

        // Aktionsleiste
        private readonly Label lblStatus = new Label { AutoSize = false, AutoEllipsis = true, UseMnemonic = false };
        private readonly HintLabel lblDetail = new HintLabel { AutoSize = false, AutoEllipsis = true };
        private readonly SlimProgressBar progress = new SlimProgressBar();
        private readonly Button btnStart = new Button();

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
            LanguageChanged += (s, e) => Settings.SaveLanguage(Sprache.Wahl);
            BuildUi();
            LoadOptions();
            WireEvents();
            SetStatus(lblStatus, () => T("Status_Bereit"), announce: false);
            ApplyTexts();
            if (startPaths != null && startPaths.Length > 0) Shown += (s, e) => AddPaths(startPaths);
        }

        // ------------------------------------------------------------------ Texte

        protected override void ApplyTexts()
        {
            base.ApplyTexts();
            Text = F("Fenstertitel", AppInfo.Name);   // Version steht im „Über“-Dialog
            mnuFile.Text = T("Menu_Datei");
            mnuAdd.Text = T("Menu_Hinzufuegen");
            mnuExit.Text = T("Menu_Beenden");
            mnuTheme.Text = T("Menu_Darstellung");
            mnuLanguage.Text = T("Menu_Sprache");
            mnuHelp.Text = T("Menu_Hilfe");
            mnuWebsite.Text = T("Menu_Webseite");
            mnuAbout.Text = F("Menu_Ueber", AppInfo.Name);
            menu.AccessibleName = T("Menuezeile");

            header.Subtitle = T("Untertitel");
            header.AccessibleName = AppInfo.Name + " – " + AppInfo.Description;
            header.Invalidate();

            lblTitle.Text = T("Karte_Fotos");
            btnAdd.Text = T("Knopf_Hinzufuegen");
            btnRemove.Text = T("Knopf_Entfernen");
            btnClear.Text = T("Knopf_Leeren");
            list.Columns[0].Text = T("Spalte_Datei");
            list.Columns[1].Text = T("Spalte_Ordner");
            list.Columns[2].Text = T("Spalte_Status");
            list.AccessibleName = T("Liste_Name");
            list.AccessibleDescription = T("Liste_Info");
            dropZone.MainText = T("Ablage_Haupt");
            dropZone.SubText = T("Ablage_Unter");
            dropZone.AccessibleName = T("Ablage_Name");
            dropZone.Invalidate();

            lblTarget.Text = T("Feld_Speicherort");
            rbOriginal.Text = T("Wahl_Original");
            rbOther.Text = T("Wahl_Anderer");
            btnTarget.Text = T("Knopf_Durchsuchen");
            btnTarget.AccessibleName = T("Name_Durchsuchen");
            txtTarget.AccessibleName = T("Name_Ausgabeordner");
            lblQuality.Text = T("Feld_Qualitaet");
            cboQuality.AccessibleName = T("Name_Qualitaet");
            lblSize.Text = T("Feld_Groesse");
            cboSize.AccessibleName = T("Name_Groesse");
            lblOptions.Text = T("Feld_Optionen");
            chkOverwrite.Text = T("Option_Ueberschreiben");
            chkStrip.Text = T("Option_Metadaten");
            chkStrip.AccessibleDescription = T("Option_Metadaten_Info");
            RefreshItems(cboQuality);
            RefreshItems(cboSize);
            ShowHints();
            AlignLabels(lblTarget, lblQuality, lblSize, lblOptions);   // Eingaben beginnen an einer Kante

            lblDetail.AccessibleName = T("Name_Aktuell");
            progress.AccessibleName = T("Name_Fortschritt");
            btnStart.Text = T(Running ? "Knopf_Abbrechen" : "Knopf_Starten");

            foreach (ListViewItem item in list.Items) ShowStatus(item);
            UpdateUi();
        }

        /// <summary>Auswahlliste neu füllen, damit ihre Einträge in der neuen Sprache erscheinen.</summary>
        private static void RefreshItems(ComboBox box)
        {
            int index = box.SelectedIndex;
            object[] items = box.Items.Cast<object>().ToArray();
            box.Items.Clear();
            box.Items.AddRange(items);
            box.SelectedIndex = index;
        }

        // ------------------------------------------------------------------ Aufbau

        private void BuildUi()
        {
            Size = new Size(S(1000), S(780));
            MinimumSize = new Size(S(880), S(660));
            AllowDrop = true;
            Icon appIcon = LoadAppIcon(32);
            if (appIcon != null) Icon = appIcon;

            // Menüzeile
            mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuAdd, new ToolStripSeparator(), mnuExit });
            mnuHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuWebsite, new ToolStripSeparator(), mnuAbout });
            mnuTheme = CreateThemeMenu();
            mnuLanguage = CreateLanguageMenu();
            menu.Items.AddRange(new ToolStripItem[] { mnuFile, mnuTheme, mnuLanguage, mnuHelp });
            menu.Font = Font;
            menu.Padding = new Padding(S(8), S(2), 0, S(2));
            MainMenuStrip = menu;

            // Kopfbereich
            header.Dock = DockStyle.Top;
            header.Height = S(76);
            header.Padding = new Padding(S(20), 0, S(20), 0);
            header.Gap = S(14);
            header.Title = AppInfo.Name;
            header.TitleFont = FontOf(6f, FontStyle.Bold);
            header.SubtitleFont = Font;
            Icon big = LoadAppIcon(S(44));
            if (big != null) header.Logo = big.ToBitmap();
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
            lblTitle = NewCardTitle("");
            toolbar.Controls.Add(lblTitle, 0, 0);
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
            list.Columns.Add("", S(240));
            list.Columns.Add("", S(340));
            list.Columns.Add("", S(280));
            list.PathColumn = 1;
            list.SubtleColumns = new[] { 1 };
            list.StatusColumn = 2;
            list.StatusOf = item => ((Entry)item.Tag).Kind;

            dropZone.Dock = DockStyle.Fill;
            dropZone.AllowDrop = true;
            dropZone.Radius = S(8);
            dropZone.MainFont = FontOf(3f);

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
            PrepareButton(btnTarget);
            txtTarget.Anchor = AnchorStyles.Left | AnchorStyles.Right;   // füllt die Zeile

            cboQuality.Items.AddRange(QualityLevels);
            cboQuality.Width = S(150);

            cboSize.Items.AddRange(SizeLevels);
            cboSize.Width = S(150);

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
            progress.Height = S(8);
            progress.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
            progress.Margin = new Padding(S(2), 0, S(24), 0);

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
                SetStatus(lblStatus, () => T("Status_Bereit"), announce: false);
            };

            rbOriginal.CheckedChanged += (s, e) => UpdateTargetFields();
            rbOther.CheckedChanged += (s, e) => UpdateTargetFields();
            txtTarget.EnabledChanged += (s, e) => StyleTargetBox();
            UpdateTargetFields();

            btnTarget.Click += (s, e) =>
            {
                using (var dlg = new FolderBrowserDialog { Description = T("Dialog_Ausgabeordner"), ShowNewFolderButton = true })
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
                Title = T("Dialog_Fotos"),
                Filter = T("Filter_Fotos") + " (*.heic;*.heif;*.jpg;*.jpeg;*.png)|*.heic;*.heif;*.jpg;*.jpeg;*.png|" +
                         T("Filter_Heic") + " (*.heic;*.heif)|*.heic;*.heif|" + T("Filter_Alle") + " (*.*)|*.*",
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
                    item.SubItems.Add(T("Ergebnis_Bereit"));
                    list.Items.Add(item);
                }
                list.EndUpdate();
            }
            finally
            {
                UseWaitCursor = false;
                UpdateUi();
                int added = list.Items.Count - before;
                SetStatus(lblStatus, () => added == 1 ? T("Ein_Foto_Hinzu") : added > 1 ? F("Fotos_Hinzu", added) : T("Keine_Fotos"),
                    announce: true);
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

        private void SetResult(ListViewItem item, Func<string> text, StatusKind kind)
        {
            var entry = (Entry)item.Tag;
            entry.Kind = kind;
            entry.Status = text;
            ShowStatus(item);
            list.Invalidate(item.Bounds);
        }

        private static void ShowStatus(ListViewItem item)
        {
            var entry = (Entry)item.Tag;
            string text = entry.Status();
            item.SubItems[2].Text = text;
            item.ToolTipText = entry.Path + "\n" + text;   // vollständiger Text, falls die Spalte zu schmal ist
        }

        private void UpdateUi()
        {
            int n = list.Items.Count;
            bool empty = n == 0;
            list.Visible = !empty;
            dropZone.Visible = empty;
            lblCount.Text = empty ? "" : n == 1 ? T("Ein_Foto") : F("Anzahl_Fotos", n);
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
            mnuLanguage.Enabled = on;
            UpdateTargetFields();
            btnStart.Text = T(on ? "Knopf_Starten" : "Knopf_Abbrechen");
            UpdateUi();
        }

        // ------------------------------------------------------------------ Umwandlung

        private async void StartOrCancel()
        {
            if (Running)
            {
                cts.Cancel();
                btnStart.Enabled = false;
                SetStatus(lblStatus, () => T("Status_Abbruch"), announce: true);
                return;
            }

            string targetDir = null;
            if (rbOther.Checked)
            {
                targetDir = txtTarget.Text.Trim();
                if (targetDir.Length == 0 || !Directory.Exists(targetDir))
                {
                    MessageBox.Show(this, T("Meldung_Zielordner"), AppInfo.Name,
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTarget.Focus();
                    return;
                }
            }

            var open = list.Items.Cast<ListViewItem>().Where(i => !((Entry)i.Tag).Done).ToList();
            if (open.Count == 0)
            {
                SetStatus(lblStatus, () => T("Status_AllesFertig"), announce: true);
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
            SetStatus(lblStatus, () => open.Count == 1 ? T("Status_EinFoto") : F("Status_Fotos", open.Count), announce: true);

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
                        SetResult(item, () => T("Fehler_Fehlt"), StatusKind.Error);
                        failed++;
                    }
                    else if (File.Exists(target) && !overwrite)
                    {
                        SetResult(item, () => T("Ergebnis_Uebersprungen"), StatusKind.Skipped);
                        skipped++;
                    }
                    else
                    {
                        SetResult(item, () => T("Ergebnis_Laeuft"), StatusKind.Busy);
                        item.EnsureVisible();
                        int nummer = i;
                        SetStatus(lblStatus, () => F("Status_Laeuft", nummer, open.Count), announce: false);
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
                                SetResult(item, () => F("Ergebnis_Fertig", FormatBytes(before), FormatBytes(after), Percent(before, after)), StatusKind.Ok);
                                ok++;
                            }
                            else
                            {
                                SetResult(item, () => F("Fehler", error), StatusKind.Error);
                                failed++;
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            SetResult(item, () => T("Ergebnis_Abgebrochen"), StatusKind.Canceled);
                        }
                        catch (Exception ex)
                        {
                            SetResult(item, () => F("Fehler", ex.Message), StatusKind.Error);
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
                SetStatus(lblStatus, () =>
                    F(canceled ? "Status_Abgebrochen" : "Status_Fertig", ok, skipped, failed) +
                    (ok > 0 ? F("Status_Gesamt", FormatBytes(bytesBefore), FormatBytes(bytesAfter), Percent(bytesBefore, bytesAfter)) : ""),
                    announce: true);
                if (closeWhenDone) Close();
            }
        }

        private static string Percent(long before, long after)
        {
            if (before <= 0) return "–";
            double d = (after - before) * 100.0 / before;
            return d <= 0 ? F("Prozent_Weniger", Math.Abs(d)) : F("Prozent_Mehr", d);
        }

        private static string FormatBytes(long bytes)
        {
            string[] units = { "Bytes", "KB", "MB", "GB", "TB" };
            double v = bytes;
            int u = 0;
            while (v >= 1024 && u < units.Length - 1) { v /= 1024; u++; }
            return u == 0 ? string.Format(Sprache.Kultur, "{0:N0} Bytes", bytes)
                          : string.Format(Sprache.Kultur, "{0:N1} {1}", v, units[u]);
        }

        // ------------------------------------------------------------------ Hilfe

        private void ShowAbout()
        {
            string text = F("Ueber_Text", AppInfo.Name, AppInfo.Version, AppInfo.Description, AppInfo.Copyright,
                AppInfo.ImageMagickVersion(converter.MagickPath), AppInfo.Website);
            if (MessageBox.Show(this, text, F("Ueber_Titel", AppInfo.Name), MessageBoxButtons.YesNo, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                OpenWebsite();
        }

        private void OpenWebsite()
        {
            try { Process.Start(AppInfo.Website); }
            catch (Exception ex)
            {
                MessageBox.Show(this, F("Fehler_Browser", ex.Message, AppInfo.Website),
                    AppInfo.Name, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
