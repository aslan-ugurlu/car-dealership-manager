using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using oto_galeri.Entity;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace oto_galeri
{
    public partial class registerscreen : Form
    {
        public registerscreen()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        kullanici kullanicii = new kullanici();
        transactions islemler = new transactions();

        private void registerscreen_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string aranankullanici = namebox.Text;
                kullanici bulunan = baglan.kullanicilar.Where(x => x.KullaniciAdi == aranankullanici).FirstOrDefault();
                if (bulunan == null)
                {
                    kullanicii.kayityapan = KullaniciBilgisi.KullaniciAdi;
                    kullanicii.KullaniciAdi = namebox.Text;
                    kullanicii.adSoyad = textBox2.Text;
                    kullanicii.sifre = passwordbox.Text;
                    if (comboBox1.SelectedIndex == 0)
                    {
                        kullanicii.yetki = "Çalışan";
                    }
                    else if (comboBox1.SelectedIndex == 1)
                    {
                        kullanicii.yetki = "Yönetici";
                    }
                    kullanicii.telefonno = textBox1.Text;
                    islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                    islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Kullanıcı Ekledi.";
                    islemler.iszamani = DateTime.Now;
                    baglan.islemler.Add(islemler);
                    baglan.kullanicilar.Add(kullanicii);
                    baglan.SaveChanges();
                    MessageBox.Show("Kullanıcı kaydedildi.");
                }
                else
                {
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt işlemi sırasında bir hata oluştu: " + ex.Message);
            }
        }
    }
}
