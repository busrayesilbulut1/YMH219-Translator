// Çok dilli sözlük ve çeviri uygulaması
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YMH219_Translator
{
    public partial class Form1 : Form
    {
        private readonly CeviriServisi _ceviriServisi;

        public Form1()
        {
            InitializeComponent();
            _ceviriServisi = new CeviriServisi();
            DilleriYukle();
            btnCevir.Click += BtnCevir_Click;
        }

        private void DilleriYukle()
        {
            var diller = new Dictionary<string, string>
            {
                { "Türkçe", "tr" },
                { "İngilizce", "en" },
                { "Almanca", "de" },
                { "Fransızca", "fr" },
                { "İspanyolca", "es" },
                { "İtalyanca", "it" },
                { "Rusça", "ru" },
                { "Arapça", "ar" }
            };

            cmbKaynak.DataSource = new BindingSource(diller, null);
            cmbKaynak.DisplayMember = "Key";
            cmbKaynak.ValueMember = "Value";
            cmbKaynak.SelectedValue = "tr";

            cmbHedef.DataSource = new BindingSource(diller, null);
            cmbHedef.DisplayMember = "Key";
            cmbHedef.ValueMember = "Value";
            cmbHedef.SelectedValue = "en";
        }

        private async void BtnCevir_Click(object? sender, EventArgs e)
        {
            string metin = txtGiris.Text.Trim();
            if (string.IsNullOrEmpty(metin))
            {
                MessageBox.Show("Lütfen çevirmek istediğiniz metni girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string kaynakKod = cmbKaynak.SelectedValue?.ToString() ?? "tr";
            string hedefKod = cmbHedef.SelectedValue?.ToString() ?? "en";

            btnCevir.Enabled = false;
            lblDurum.Text = "Çevriliyor, lütfen bekleyin...";
            txtSonuc.Clear();

            try
            {
                string sonuc = await _ceviriServisi.CevirAsync(metin, kaynakKod, hedefKod);
                txtSonuc.Text = sonuc;
                lblDurum.Text = "Çeviri tamamlandı.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata oluştu.";
                MessageBox.Show(ex.Message, "Çeviri Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCevir.Enabled = true;
            }
        }
    }
}