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

namespace oto_galeri.user
{
    public partial class usersandpermission : Form
    {
        public usersandpermission()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        kullanici kullanicilar = new kullanici();
        transactions islemler = new transactions();
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
  
        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.kullanicilar.ToList();
            islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Herkesi Göster Yaptı.";
            islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
            islemler.iszamani = DateTime.Now;
            baglan.islemler.Add(islemler);
            baglan.SaveChanges();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != null)
            {
                string aranankullanici = textBox1.Text;
                dataGridView1.DataSource = baglan.kullanicilar.Where(x => x.KullaniciAdi == aranankullanici).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Arama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı boş olamaz.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                int kullaniciid = Convert.ToInt32(textBox4.Text);
                string yeniyetki = comboBox2.Text;
                kullanici bulunan = baglan.kullanicilar.Where(x => x.id == kullaniciid).FirstOrDefault();
                if (bulunan != null)
                {
                    bulunan.yetki = yeniyetki;
                    baglan.SaveChanges();
                    dataGridView1.DataSource = baglan.kullanicilar.ToList();
                    islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Yetki Güncelledi.";
                    islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                    islemler.iszamani = DateTime.Now;
                    baglan.islemler.Add(islemler);
                    baglan.SaveChanges();
                    MessageBox.Show($"Yetki güncellendi. Güncel yetki: {bulunan.yetki}");
                }
                else
                {
                    MessageBox.Show("Kullanıcı bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı ID'si ve güncellenecek yetki boş olamaz.", ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                int kullaniciid = Convert.ToInt32(textBox2.Text);
                string yenisifre = textBox3.Text;
                kullanici bulunan = baglan.kullanicilar.Where(x => x.id == kullaniciid).FirstOrDefault();
                if (bulunan != null)
                {
                    bulunan.sifre = yenisifre;
                    baglan.SaveChanges();
                    dataGridView1.DataSource = baglan.kullanicilar.ToList();
                    islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Şifre Güncelledi.";
                    islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                    islemler.iszamani = DateTime.Now;
                    baglan.islemler.Add(islemler);
                    baglan.SaveChanges();
                    MessageBox.Show("Şifre güncellendi.");
                }
                else
                {
                    MessageBox.Show("Kullanıcı bulunamadı.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı ID'si ve güncellenecek şifre boş olamaz.", ex.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                var sirala = baglan.kullanicilar.OrderBy(x => x.adSoyad);
                dataGridView1.DataSource = sirala.ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Sıralama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sıralama işlemi sırasında bir hata oluştu: " + ex.Message);
            } }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                var sirala = baglan.kullanicilar.OrderByDescending(x => x.adSoyad);
                dataGridView1.DataSource = sirala.ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Sıralama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sıralama işlemi sırasında bir hata oluştu: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Cells[0].Value != null)
            {
                var silinecekID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                kullanici silinecek = baglan.kullanicilar.Where(x => x.id == silinecekID).FirstOrDefault();
                baglan.kullanicilar.Remove(silinecek);
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Kullanıcı Sildi Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
                dataGridView1.DataSource = baglan.kullanicilar.ToList();
            }
            else
            {
                MessageBox.Show("Silinecek kullanıcı bulunamadı.");
            }
        }

        private void usersandpermission_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.kullanicilar.ToList();
        }
    }
}
