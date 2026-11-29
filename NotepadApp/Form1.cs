using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> notlar = new List<Not>();

        private Not? seciliNot = null;

        private bool listeGuncelleniyor = false;

        private readonly string dosyaYolu = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "NotepadApp",
            "notlar.json");

        public Form1()
        {
            InitializeComponent();
            NotlariYukle();
        }

        // Notlari JSON dosyasina kaydetme
        private bool NotlariKaydet()
        {
            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(dosyaYolu)!);

                string json = JsonSerializer.Serialize(
                    notlar,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(dosyaYolu, json);

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kaydetme hatası: " + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        // JSON dosyasindan notlari yukleme
        private void NotlariYukle()
        {
            try
            {
                if (!File.Exists(dosyaYolu))
                {
                    ListeyiGuncelle();

                    lblDurum.Text =
                        "Kayıt dosyası bulunamadı. Yeni not oluşturabilirsiniz.";

                    return;
                }

                string json = File.ReadAllText(dosyaYolu);

                List<Not> yuklenenNotlar =
                    JsonSerializer.Deserialize<List<Not>>(json)
                    ?? throw new JsonException("Geçersiz not dosyası.");

                notlar = yuklenenNotlar;

                AlanlariTemizle();
                ListeyiGuncelle();

                lblDurum.Text = notlar.Count +
                    " not başarıyla yüklendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Notlar yüklenemedi: " + ex.Message,
                    "Yükleme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                lblDurum.Text = "Notlar yüklenemedi.";
            }
        }

        // Listeyi guncelleme ve arama
        private void ListeyiGuncelle()
        {
            listeGuncelleniyor = true;

            lstNotlar.Items.Clear();

            string aranan = txtArama.Text.Trim();

            var filtrelenenNotlar = notlar.Where(n =>
                n.Baslik.Contains(
                    aranan,
                    StringComparison.CurrentCultureIgnoreCase)
                ||
                n.Icerik.Contains(
                    aranan,
                    StringComparison.CurrentCultureIgnoreCase));

            foreach (Not not in filtrelenenNotlar)
            {
                lstNotlar.Items.Add(not);
            }

            if (seciliNot != null)
            {
                lstNotlar.SelectedItem = seciliNot;
            }

            listeGuncelleniyor = false;
        }

        // Giris alanlarini temizleme
        private void AlanlariTemizle()
        {
            seciliNot = null;

            lstNotlar.ClearSelected();

            txtBaslik.Clear();
            txtIcerik.Clear();

            lblOlusturma.Text = "Oluşturulma: -";
            lblDuzenleme.Text = "Son düzenleme: -";

            txtBaslik.Focus();
        }

        // Tarihleri gosterme
        private void TarihleriGoster()
        {
            if (seciliNot == null)
                return;

            lblOlusturma.Text = "Oluşturulma: " +
                seciliNot.OlusturmaTarihi.ToString(
                    "dd.MM.yyyy HH:mm:ss");

            lblDuzenleme.Text = "Son düzenleme: " +
                seciliNot.DuzenlemeTarihi.ToString(
                    "dd.MM.yyyy HH:mm:ss");
        }

        // Yeni not butonu
        private void btnYeni_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();

            lblDurum.Text = "Yeni not oluşturabilirsiniz.";
        }

        // Not ekleme ve duzenleme
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show(
                    "Lütfen bir not başlığı giriniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtBaslik.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIcerik.Text))
            {
                MessageBox.Show(
                    "Not içeriği boş bırakılamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtIcerik.Focus();
                return;
            }

            bool yeniNot = seciliNot == null;

            if (yeniNot)
            {
                Not not = new Not
                {
                    Baslik = txtBaslik.Text.Trim(),
                    Icerik = txtIcerik.Text,
                    OlusturmaTarihi = DateTime.Now,
                    DuzenlemeTarihi = DateTime.Now
                };

                notlar.Add(not);
                seciliNot = not;
            }
            else if (seciliNot != null)
            {
                seciliNot.Baslik = txtBaslik.Text.Trim();
                seciliNot.Icerik = txtIcerik.Text;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
            }

            bool kaydedildi = NotlariKaydet();

            ListeyiGuncelle();
            TarihleriGoster();

            if (kaydedildi)
            {
                lblDurum.Text = yeniNot
                    ? "Yeni not başarıyla kaydedildi."
                    : "Not başarıyla güncellendi.";
            }
            else
            {
                lblDurum.Text =
                    "Değişiklik bellekte, dosyaya kaydedilemedi.";
            }
        }

        // Listeden not secme
        private void lstNotlar_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (listeGuncelleniyor)
                return;

            if (lstNotlar.SelectedItem is Not not)
            {
                seciliNot = not;

                txtBaslik.Text = not.Baslik;
                txtIcerik.Text = not.Icerik;

                TarihleriGoster();

                lblDurum.Text = "Seçilen not: " + not.Baslik;
            }
        }

        // Not silme
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Lütfen silinecek notu seçiniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Bu notu silmek istediğinizden emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                Not silinecekNot = seciliNot;

                int sira = notlar.IndexOf(silinecekNot);

                notlar.Remove(silinecekNot);

                if (NotlariKaydet())
                {
                    AlanlariTemizle();
                    ListeyiGuncelle();

                    lblDurum.Text = "Not başarıyla silindi.";
                }
                else
                {
                    notlar.Insert(sira, silinecekNot);

                    ListeyiGuncelle();

                    lblDurum.Text = "Not silinemedi.";
                }
            }
        }

        // TXT dosyasina disa aktarma
        private void btnAktar_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show(
                    "Lütfen dışa aktarılacak notu seçiniz.");

                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
            dialog.FileName = "Not.txt";
            dialog.DefaultExt = "txt";
            dialog.AddExtension = true;

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string metin =
                        "Başlık: " + seciliNot.Baslik +
                        Environment.NewLine +
                        "Oluşturulma: " +
                        seciliNot.OlusturmaTarihi.ToString(
                            "dd.MM.yyyy HH:mm:ss") +
                        Environment.NewLine +
                        "Son düzenleme: " +
                        seciliNot.DuzenlemeTarihi.ToString(
                            "dd.MM.yyyy HH:mm:ss") +
                        Environment.NewLine +
                        Environment.NewLine +
                        seciliNot.Icerik;

                    File.WriteAllText(
                        dialog.FileName,
                        metin,
                        Encoding.UTF8);

                    lblDurum.Text =
                        "Not TXT olarak dışa aktarıldı.";

                    MessageBox.Show(
                        "TXT dosyası başarıyla oluşturuldu.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Dışa aktarma hatası: " + ex.Message);
                }
            }
        }

        // Kayitli notlari tekrar yukleme
        private void btnYukle_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
                "Kaydedilmemiş değişiklikler kaybolabilir. " +
                "Notlar yeniden yüklensin mi?",
                "Yükleme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.Yes)
            {
                NotlariYukle();
            }
        }

        // Basliga ve icerige gore arama
        private void txtArama_TextChanged(
            object sender, EventArgs e)
        {
            ListeyiGuncelle();

            lblDurum.Text =
                lstNotlar.Items.Count + " not listeleniyor.";
        }
    }
}