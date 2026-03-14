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

namespace oto_galeri.car
{
    public partial class stocksearch : Form
    {
        public stocksearch()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        transactions islemler = new transactions();
        private void button4_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.arabalar.ToList();
            islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Stoklarda Hepsini Göster Yaptı.";
            islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
            islemler.iszamani = DateTime.Now;
            baglan.islemler.Add(islemler);
            baglan.SaveChanges();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1 != null)
            {
                string arananMarka = textBox1.Text;
                dataGridView1.DataSource = baglan.arabalar.Where(x => x.marka == arananMarka).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Stoklarda Marka ile arama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Marka boş olamaz.");
            }
        }

        private void stocksearch_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.arabalar.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox3 != null)
            {
                string arananModel = textBox3.Text;
                dataGridView1.DataSource = baglan.arabalar.Where(x => x.model == arananModel).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Stoklarda Model ile arama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Model boş olamaz.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox2 != null)
            {
                string arananRenk = textBox2.Text;
                dataGridView1.DataSource = baglan.arabalar.Where(x => x.renk == arananRenk).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Stoklarda Renge göre arama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Renk boş olamaz.");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox4 != null)
            {
                string arananYil = textBox4.Text;
                dataGridView1.DataSource = baglan.arabalar.Where(x => x.yil == arananYil).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Stoklarda Model Yılı ile arama Yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Yıl boş olamaz.");
            }
        }
    }
}
