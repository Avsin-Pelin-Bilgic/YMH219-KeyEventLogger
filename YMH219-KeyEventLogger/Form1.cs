
using Label = System.Windows.Forms.Label;

namespace YMH219_KeyEventLogger;

public class Form1 : Form
{
    private readonly KeyLogger _logger = new();
    private readonly HashSet<Keys> _pressed = new();

    private readonly Label _lblStatus = new();
    private readonly Button _btnStart = new();
    private readonly Button _btnStop = new();
    private readonly Button _btnClear = new();
    private readonly Button _btnSave = new();
    private readonly ListBox _list = new();
    private readonly Label _lblStats = new();
    private readonly Label _lblInfo = new();

    public Form1()
    {
        Text = "YMH219 - Key Event Logger (Eğitsel)";
        ClientSize = new Size(640, 520);
        MinimumSize = new Size(560, 400);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true; // tuş olaylarını önce form yakalasın

        BuildUi();
        UpdateUi();
        UpdateStats();
    }

    private void BuildUi()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

        _lblStatus.Dock = DockStyle.Fill;
        _lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        _lblStatus.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        _lblStatus.ForeColor = Color.White;

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8, 8, 8, 0) };
        SetupButton(_btnStart, "Başlat", (_, _) => StartRecording());
        SetupButton(_btnStop, "Durdur", (_, _) => StopRecording());
        SetupButton(_btnClear, "Temizle", (_, _) => ClearRecords());
        SetupButton(_btnSave, "Kaydet (.txt)", (_, _) => SaveToFile());
        buttons.Controls.AddRange(new Control[] { _btnStart, _btnStop, _btnClear, _btnSave });

        _list.Dock = DockStyle.Fill;
        _list.Font = new Font("Consolas", 10);
        _list.BackColor = Color.FromArgb(24, 24, 24);
        _list.ForeColor = Color.Gainsboro;
        _list.BorderStyle = BorderStyle.None;
        _list.SelectionMode = SelectionMode.None;
        _list.TabStop = false;

        _lblStats.Dock = DockStyle.Fill;
        _lblStats.TextAlign = ContentAlignment.MiddleLeft;
        _lblStats.Padding = new Padding(8, 0, 0, 0);
        _lblStats.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

        _lblInfo.Dock = DockStyle.Fill;
        _lblInfo.TextAlign = ContentAlignment.MiddleLeft;
        _lblInfo.Padding = new Padding(8, 0, 0, 0);
        _lblInfo.ForeColor = Color.DimGray;
        _lblInfo.Text = "Yalnızca bu pencere aktifken yapılan tuş girişleri kaydedilir. Sistem genelinde dinleme yoktur.";

        layout.Controls.Add(_lblStatus, 0, 0);
        layout.Controls.Add(buttons, 0, 1);
        layout.Controls.Add(_list, 0, 2);
        layout.Controls.Add(_lblStats, 0, 3);
        layout.Controls.Add(_lblInfo, 0, 4);
        Controls.Add(layout);
    }

    private static void SetupButton(Button b, string text, EventHandler onClick)
    {
        b.Text = text;
        b.Size = new Size(120, 34);
        b.TabStop = false; // Space/Enter butonları tetiklemesin
        b.Click += onClick;
    }

    // ---------- Klavye olayları ----------

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!_pressed.Add(e.KeyCode)) return; // tuş basılı tutulunca tekrarlayan olayları atla
        AddEntry(_logger.Record(e.KeyCode, "Down"));
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        base.OnKeyUp(e);
        _pressed.Remove(e.KeyCode);
        AddEntry(_logger.Record(e.KeyCode, "Up"));
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        _pressed.Clear(); // pencere odağı kaybedince basılı tuş listesi sıfırlanır
    }

    // ---------- Buton işlemleri ----------

    private void StartRecording()
    {
        _logger.Start();
        UpdateUi();
        ActiveControl = null;
    }

    private void StopRecording()
    {
        _logger.Stop();
        UpdateUi();
        ActiveControl = null;
    }

    private void ClearRecords()
    {
        _logger.Clear();
        _list.Items.Clear();
        UpdateStats();
        ActiveControl = null;
    }

    private void SaveToFile()
    {
        ActiveControl = null;

        if (_logger.Entries.Count == 0)
        {
            MessageBox.Show("Kaydedilecek kayıt yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            _logger.SaveToFile(dlg.FileName);
            MessageBox.Show("Kayıtlar dosyaya kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show($"Dosya kaydedilemedi:\n{ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------- Arayüz güncelleme ----------

    private void AddEntry(KeyLogEntry? entry)
    {
        if (entry is null) return;

        _list.Items.Add(entry.ToString());
        _list.TopIndex = _list.Items.Count - 1; // en alta kaydır
        UpdateStats();
    }

    private void UpdateUi()
    {
        bool rec = _logger.IsRecording;
        _lblStatus.Text = rec ? "● KAYIT AÇIK" : "● KAYIT KAPALI";
        _lblStatus.BackColor = rec ? Color.SeaGreen : Color.Firebrick;
        _btnStart.Enabled = !rec;
        _btnStop.Enabled = rec;
    }

    private void UpdateStats()
    {
        string top = string.Join(", ", _logger.TopKeys(3).Select(t => $"{t.Key} ({t.Count})"));
        _lblStats.Text = $"Toplam tuş: {_logger.TotalKeyCount}   |   En sık: {(top == "" ? "-" : top)}";
    }
}