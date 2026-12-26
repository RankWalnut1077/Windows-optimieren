namespace WindowsOptimieren;

internal sealed class MainForm : Form
{
    private readonly PowerProfileService _service = new();
    private readonly ComboBox _profiles = new();
    private readonly Label _current = new();
    private readonly Label _description = new();
    private readonly Button _apply = new();

    private static readonly string[] Profiles =
    [
        "Ausgeglichen (Empfohlen)",
        "Gaming / Maximale Leistung",
        "Arbeit / Produktivität",
        "Energiesparen"
    ];

    public MainForm()
    {
        Text = "Windows Optimieren";
        MinimumSize = new Size(650, 470);
        Size = new Size(760, 540);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(17, 24, 39);
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 10);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30),
            ColumnCount = 1,
            RowCount = 7
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
        Controls.Add(root);

        var heading = new Label
        {
            Text = "WINDOWS OPTIMIEREN",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(96, 165, 250),
            TextAlign = ContentAlignment.MiddleLeft
        };
        root.Controls.Add(heading, 0, 0);

        _current.Text = "Aktuelles Energieprofil wird gelesen …";
        _current.Dock = DockStyle.Fill;
        _current.ForeColor = Color.Gainsboro;
        root.Controls.Add(_current, 0, 1);

        _profiles.DropDownStyle = ComboBoxStyle.DropDownList;
        _profiles.Dock = DockStyle.Fill;
        _profiles.Font = new Font("Segoe UI", 12);
        _profiles.Items.AddRange(Profiles);
        _profiles.SelectedIndex = 0;
        root.Controls.Add(_profiles, 0, 2);

        _description.Dock = DockStyle.Fill;
        _description.ForeColor = Color.FromArgb(209, 213, 219);
        _description.Text = "Ausgeglichen: Windows-Standardprofil.\n" +
            "Gaming: versucht den Windows-Energiesparplan Höchstleistung zu aktivieren.\n" +
            "Arbeit: nutzt das ausgewogene Profil für zuverlässige Alltagsarbeit.\n" +
            "Energiesparen: reduziert den Energiebedarf, soweit Windows es unterstützt.";
        root.Controls.Add(_description, 0, 3);

        _apply.Text = "PROFIL ANWENDEN";
        _apply.Dock = DockStyle.Fill;
        _apply.FlatStyle = FlatStyle.Flat;
        _apply.FlatAppearance.BorderSize = 0;
        _apply.BackColor = Color.FromArgb(37, 99, 235);
        _apply.ForeColor = Color.White;
        _apply.Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
        _apply.Click += ApplyProfile;
        root.Controls.Add(_apply, 0, 4);

        var safety = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(251, 191, 36),
            Text = "Wichtig: Mehr Leistung kann mehr Wärme, Lüftergeräusche und Stromverbrauch bedeuten. " +
                   "Bei Laptops Gaming/Maximale Leistung nur am Netzteil nutzen und die Kühlung freihalten.",
            AutoSize = false
        };
        root.Controls.Add(safety, 0, 5);

        var footer = new Label
        {
            Text = "Sicherheitsorientiert: Keine Änderungen an Defender, Updates, Treibern oder Systemdiensten.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(156, 163, 175),
            Font = new Font("Segoe UI", 8.5f),
            TextAlign = ContentAlignment.MiddleLeft
        };
        root.Controls.Add(footer, 0, 6);

        Shown += (_, _) => RefreshCurrent();
    }

    private void RefreshCurrent()
    {
        _current.Text = "Aktuell: " + _service.GetActiveScheme();
    }

    private void ApplyProfile(object? sender, EventArgs e)
    {
        string selected = _profiles.SelectedItem?.ToString() ?? Profiles[0];
        var answer = MessageBox.Show(
            $"Möchtest du das Profil „{selected}“ wirklich anwenden?\n\n" +
            "Es wird ausschließlich das Windows-Energieprofil geändert. " +
            "Die Änderung lässt sich durch „Ausgeglichen“ wieder zurücksetzen.",
            "Änderung bestätigen", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

        if (answer != DialogResult.Yes) return;

        _apply.Enabled = false;
        try
        {
            var result = _service.Apply(selected);
            MessageBox.Show(result.Message, result.Success ? "Fertig" : "Nicht möglich",
                MessageBoxButtons.OK, result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RefreshCurrent();
        }
        finally
        {
            _apply.Enabled = true;
        }
    }
}