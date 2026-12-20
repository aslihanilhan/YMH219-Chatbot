using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _chatServisi;

        private TextBox txtSohbet = null!;
        private TextBox txtMesaj = null!;
        private Button btnGonder = null!;
        private Button btnTemizle = null!;
        private Label lblDurum = null!;

        public Form1()
        {
            InitializeComponent();
            _chatServisi = new ChatServisi("qwen2.5:3b");
            ArayuzuOlustur();
        }

        private void ArayuzuOlustur()
        {
            this.Text = "YMH 219 - LLM Sohbet Botu (Ollama)";
            this.Size = new Size(760, 560);
            this.MinimumSize = new Size(560, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.Dpi;

            // Ana ızgara düzeni (DPI ölçeği ne olursa olsun kesilme yapmaz)
            var anaLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };
            anaLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f)); // Sohbet alanı
            anaLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Mesaj + butonlar
            anaLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Durum yazısı

            // Sohbet kutusu
            txtSohbet = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 10.5f),
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 8)
            };

            // Alt satır (Metin kutusu + Gönder + Temizle)
            var altLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 6)
            };
            altLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            altLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            altLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            txtMesaj = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10.5f),
                Margin = new Padding(0, 3, 8, 0)
            };
            txtMesaj.KeyDown += TxtMesaj_KeyDown;

            btnGonder = new Button
            {
                Text = "Gönder",
                AutoSize = true,
                Padding = new Padding(14, 5, 14, 5),
                BackColor = Color.FromArgb(0, 120, 212),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Margin = new Padding(0, 0, 6, 0)
            };
            btnGonder.Click += async (s, e) => await MesajGonderIslemi();

            btnTemizle = new Button
            {
                Text = "Temizle",
                AutoSize = true,
                Padding = new Padding(14, 5, 14, 5),
                Font = new Font("Segoe UI", 9.5f),
                Margin = new Padding(0)
            };
            btnTemizle.Click += BtnTemizle_Click;

            altLayout.Controls.Add(txtMesaj, 0, 0);
            altLayout.Controls.Add(btnGonder, 1, 0);
            altLayout.Controls.Add(btnTemizle, 2, 0);

            // Durum etiketi
            lblDurum = new Label
            {
                Text = "Hazır (Model: qwen2.5:3b)",
                AutoSize = true,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 9f),
                Margin = new Padding(2, 2, 0, 0)
            };

            anaLayout.Controls.Add(txtSohbet, 0, 0);
            anaLayout.Controls.Add(altLayout, 0, 1);
            anaLayout.Controls.Add(lblDurum, 0, 2);

            this.Controls.Add(anaLayout);

            txtSohbet.AppendText("Bot: Merhaba! Ben yerel çalışan LLM asistanınım. Bana bir soru sorabilirsin." + Environment.NewLine + Environment.NewLine);
        }

        private async void TxtMesaj_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await MesajGonderIslemi();
            }
        }

        private async Task MesajGonderIslemi()
        {
            string mesaj = txtMesaj.Text.Trim();
            if (string.IsNullOrEmpty(mesaj))
                return;

            txtSohbet.AppendText($"Sen: {mesaj}{Environment.NewLine}{Environment.NewLine}");
            txtMesaj.Clear();

            btnGonder.Enabled = false;
            txtMesaj.Enabled = false;
            lblDurum.Text = "Bot düşünüyor, lütfen bekleyin...";

            string cevap = await _chatServisi.MesajGonderAsync(mesaj);

            txtSohbet.AppendText($"Bot: {cevap}{Environment.NewLine}{Environment.NewLine}");

            btnGonder.Enabled = true;
            txtMesaj.Enabled = true;
            lblDurum.Text = "Hazır (Model: qwen2.5:3b)";
            txtMesaj.Focus();
        }

        private void BtnTemizle_Click(object? sender, EventArgs e)
        {
            _chatServisi.GecmisiTemizle();
            txtSohbet.Clear();
            txtSohbet.AppendText("Bot: Sohbet geçmişi temizlendi. Yeni bir konudan başlayabiliriz!" + Environment.NewLine + Environment.NewLine);
            lblDurum.Text = "Geçmiş temizlendi.";
        }
    }
}