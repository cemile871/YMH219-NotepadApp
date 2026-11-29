using System.Drawing;
using System.Windows.Forms;

namespace NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private ListBox lstNotlar;
        private TextBox txtBaslik;
        private TextBox txtArama;
        private RichTextBox txtIcerik;

        private Button btnYeni;
        private Button btnKaydet;
        private Button btnSil;
        private Button btnAktar;
        private Button btnYukle;

        private Label lblOlusturma;
        private Label lblDuzenleme;
        private Label lblDurum;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            lstNotlar = new ListBox();
            txtBaslik = new TextBox();
            txtArama = new TextBox();
            txtIcerik = new RichTextBox();

            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnAktar = new Button();
            btnYukle = new Button();

            lblOlusturma = new Label();
            lblDuzenleme = new Label();
            lblDurum = new Label();

            Label lblBaslik = new Label();
            Label lblIcerik = new Label();
            Label lblNotlar = new Label();
            Label lblUst = new Label();

            SuspendLayout();

            // Form ayarlari
            Text = "Not Defteri - NotepadApp";
            ClientSize = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(240, 244, 248);
            Font = new Font("Segoe UI", 11);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            // Ust baslik
            lblUst.Text = "NOT DEFTERİ";
            lblUst.Location = new Point(0, 0);
            lblUst.Size = new Size(1000, 65);
            lblUst.BackColor = Color.FromArgb(30, 41, 59);
            lblUst.ForeColor = Color.White;
            lblUst.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblUst.TextAlign = ContentAlignment.MiddleCenter;

            // Notlar basligi
            lblNotlar.Text = "Notlarım";
            lblNotlar.Location = new Point(20, 80);
            lblNotlar.Size = new Size(280, 30);
            lblNotlar.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            // Arama kutusu
            txtArama.Location = new Point(20, 120);
            txtArama.Size = new Size(280, 35);
            txtArama.PlaceholderText = "Notlarda ara...";
            txtArama.TextChanged += txtArama_TextChanged;

            // Not listesi
            lstNotlar.Location = new Point(20, 165);
            lstNotlar.Size = new Size(280, 380);
            lstNotlar.IntegralHeight = false;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;

            // Not basligi
            lblBaslik.Text = "Not Başlığı";
            lblBaslik.Location = new Point(325, 80);
            lblBaslik.Size = new Size(200, 30);

            txtBaslik.Location = new Point(325, 120);
            txtBaslik.Size = new Size(650, 35);

            // Not icerigi
            lblIcerik.Text = "Not İçeriği";
            lblIcerik.Location = new Point(325, 165);
            lblIcerik.Size = new Size(200, 30);

            txtIcerik.Location = new Point(325, 200);
            txtIcerik.Size = new Size(650, 285);
            txtIcerik.Font = new Font("Segoe UI", 12);

            // Tarihler
            lblOlusturma.Location = new Point(325, 495);
            lblOlusturma.Size = new Size(650, 25);
            lblOlusturma.Text = "Oluşturulma: -";

            lblDuzenleme.Location = new Point(325, 525);
            lblDuzenleme.Size = new Size(650, 25);
            lblDuzenleme.Text = "Son düzenleme: -";

            // Yeni not
            btnYeni.Text = "+ Yeni Not";
            btnYeni.Location = new Point(20, 560);
            btnYeni.Size = new Size(280, 45);
            btnYeni.BackColor = Color.RoyalBlue;
            btnYeni.ForeColor = Color.White;
            btnYeni.FlatStyle = FlatStyle.Flat;
            btnYeni.Click += btnYeni_Click;

            // Kaydet
            btnKaydet.Text = "Kaydet";
            btnKaydet.Location = new Point(325, 560);
            btnKaydet.Size = new Size(150, 45);
            btnKaydet.BackColor = Color.SeaGreen;
            btnKaydet.ForeColor = Color.White;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Click += btnKaydet_Click;

            // Sil
            btnSil.Text = "Sil";
            btnSil.Location = new Point(485, 560);
            btnSil.Size = new Size(150, 45);
            btnSil.BackColor = Color.Firebrick;
            btnSil.ForeColor = Color.White;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Click += btnSil_Click;

            // TXT aktar
            btnAktar.Text = "TXT Aktar";
            btnAktar.Location = new Point(645, 560);
            btnAktar.Size = new Size(160, 45);
            btnAktar.BackColor = Color.SlateGray;
            btnAktar.ForeColor = Color.White;
            btnAktar.FlatStyle = FlatStyle.Flat;
            btnAktar.Click += btnAktar_Click;

            // Yukle
            btnYukle.Text = "Yükle";
            btnYukle.Location = new Point(815, 560);
            btnYukle.Size = new Size(160, 45);
            btnYukle.BackColor = Color.DarkSlateBlue;
            btnYukle.ForeColor = Color.White;
            btnYukle.FlatStyle = FlatStyle.Flat;
            btnYukle.Click += btnYukle_Click;

            // Durum bilgisi
            lblDurum.Location = new Point(20, 615);
            lblDurum.Size = new Size(955, 25);
            lblDurum.ForeColor = Color.DarkGreen;
            lblDurum.Text = "Uygulama hazır.";

            Controls.AddRange(new Control[]
            {
                lblUst, lblNotlar, txtArama, lstNotlar,
                lblBaslik, txtBaslik, lblIcerik, txtIcerik,
                lblOlusturma, lblDuzenleme, btnYeni,
                btnKaydet, btnSil, btnAktar, btnYukle,
                lblDurum
            });

            ResumeLayout(false);
            PerformLayout();
        }
    }
}