using System;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            string[] diller = { "tr", "en", "de", "fr", "es", "it" };
            cmbKaynak.Items.AddRange(diller);
            cmbHedef.Items.AddRange(diller);

            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;

            lblDurum.Text = "";
        }

        private async void btnCevir_Click(object sender, EventArgs e)
        {
            // Kullanıcının girdiği bilgileri alıyoruz
            string metin = txtMetin.Text;
            string kaynak = cmbKaynak.SelectedItem.ToString();
            string hedef = cmbHedef.SelectedItem.ToString();

            // Metin boşsa uyarı verip çıkıyoruz
            if (metin.Trim() == "")
            {
                lblDurum.Text = "Lütfen çevrilecek metni yazın.";
                return;
            }

            // Kaynak ve hedef dil aynıysa çeviri anlamsız olur
            if (kaynak == hedef)
            {
                lblDurum.Text = "Kaynak ve hedef dil aynı olamaz.";
                return;
            }

            // İstek sürerken kullanıcıya bilgi veriyoruz
            lblDurum.Text = "Çevriliyor...";
            btnCevir.Enabled = false;

            try
            {
                // Servis sınıfını kullanarak çeviriyoruz
                CeviriServisi servis = new CeviriServisi();
                string sonuc = await servis.CevirAsync(metin, kaynak, hedef);

                // Sonucu ekranda gösteriyoruz
                txtSonuc.Text = sonuc;
                lblDurum.Text = "Çeviri tamamlandı.";
            }
            catch (HttpRequestException)
            {
                // İnternet yok ya da servise ulaşılamadı
                lblDurum.Text = "İnternet bağlantısı yok veya servise ulaşılamıyor.";
            }
            catch (TaskCanceledException)
            {
                // Süre doldu
                lblDurum.Text = "İstek zaman aşımına uğradı. Tekrar deneyin.";
            }
            catch (Exception)
            {
                // Beklenmeyen diğer hatalar
                lblDurum.Text = "Beklenmeyen bir hata oluştu.";
            }
            finally
            {
                // Hata olsa da olmasa da buton tekrar açılsın
                btnCevir.Enabled = true;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void txtSonuc_TextChanged(object sender, EventArgs e)
        {
        }
    }
}