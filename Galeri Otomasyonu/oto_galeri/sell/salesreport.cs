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

namespace oto_galeri.sell
{
    public partial class salesreport : Form
    {
        public salesreport()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        sales satislar = new sales();
        transactions islemler = new transactions();
        private void button2_Click(object sender, EventArgs e)
        {
            if(textBox1.Text != null)
            {
                int arananID = Convert.ToInt32(textBox1.Text);
                dataGridView1.DataSource = baglan.satislar.Where(x => x.Id == arananID).ToList();
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış raporlarında ID ile arama yaptı.";
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("ID boş olamaz.");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBox2.Text != null)
            {
                string arananAdSoyad = textBox2.Text;
                dataGridView1.DataSource = baglan.satislar.Where(x => x.musteriAdi == arananAdSoyad).ToList();
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış raporlarında Alıcı Ad Soyad ile arama yaptı.";
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Ad Soyad boş olamaz.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBox4.Text != null)
            {
                string arananSaticiAdSoyad = textBox4.Text;
                dataGridView1.DataSource = baglan.satislar.Where(x => x.saticiAdi == arananSaticiAdSoyad).ToList();
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış raporlarında Satıcı Ad Soyad ile arama yaptı.";
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Ad Soyad boş olamaz.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox3.Text != null)
            {
                string arananTC_VergiNo = textBox3.Text;
                dataGridView1.DataSource = baglan.satislar.Where(x => x.musteritcvergino == arananTC_VergiNo).ToList();
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış raporlarında TCK/Vergi No ile arama yaptı.";
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
            }
            else
            {
                MessageBox.Show("Ad Soyad boş olamaz.");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void salesreport_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.satislar.ToList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.satislar.ToList();
            islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
            islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış raporlarında hepsini göster yaptı.";
            islemler.iszamani = DateTime.Now;
            baglan.islemler.Add(islemler);
            baglan.SaveChanges();
        }
    }
}
