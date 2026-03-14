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

namespace oto_galeri.Statistics
{
    public partial class customers : Form
    {
        public customers()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        customer musteri = new customer();
        transactions islemler = new transactions();
        private void customers_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.musteri.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != null)
            {
                int arananID = Convert.ToInt32(textBox1.Text);
                dataGridView1.DataSource = baglan.musteri.Where(x => x.id == arananID).ToList();
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Müşterilerde ID ile arama Yaptı.";
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("ID boş olamaz.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox4.Text != null)
            {
                string arananMusteriAdSoyad = textBox4.Text;
                dataGridView1.DataSource = baglan.musteri.Where(x => x.adSoyad == arananMusteriAdSoyad).ToList();
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Müşterilerde Ad Soyad ile arama yaptı.";
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Ad Soyad boş olamaz.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != null)
            {
                string arananTelefonNo = textBox2.Text;
                dataGridView1.DataSource = baglan.musteri.Where(x => x.telefon == arananTelefonNo).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Müşterilerde telefon numarası ile arama yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Telefon numarası boş olamaz.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox3.Text != null)
            {
                string arananTCKVergiNo= textBox3.Text;
                dataGridView1.DataSource = baglan.musteri.Where(x => x.tcNo == arananTCKVergiNo).ToList();
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Müşterilerde TCK/Vergi No ile arama yaptı.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("TCK/Vergi No boş olamaz.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.musteri.ToList();
            islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Tüm müşterileri göster yaptı.";
            islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
            islemler.iszamani = DateTime.Now;
            baglan.islemler.Add(islemler);
            baglan.SaveChanges();
        }
    }
}
