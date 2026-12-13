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
           
            string metin = txtMetin.Text;
            string kaynak = cmbKaynak.SelectedItem.ToString();
            string hedef = cmbHedef.SelectedItem.ToString();

          
            if (metin.Trim() == "")
            {
                lblDurum.Text = "Lütfen çevrilecek metni yazın.";
                return;
            }

            lblDurum.Text = "Çevriliyor...";
            btnCevir.Enabled = false;

      
            CeviriServisi servis = new CeviriServisi();
            string sonuc = await servis.CevirAsync(metin, kaynak, hedef);

            txtSonuc.Text = sonuc;
            lblDurum.Text = "Çeviri tamamlandı.";
            btnCevir.Enabled = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void txtSonuc_TextChanged(object sender, EventArgs e)
        {
        }
    }
}