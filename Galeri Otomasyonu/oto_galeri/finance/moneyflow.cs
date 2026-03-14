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

namespace oto_galeri.finance
{
    public partial class moneyflow : Form
    {
        public moneyflow()
        {
            InitializeComponent();
        }
        loginscreen login = new loginscreen();
        Context baglan = new Context();
        gelir gelirler = new gelir();
        gider giderler = new gider();
        transactions islemler = new transactions();
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //75; 80
            if (radioButton1.Checked == true)
            {
                panel1.Location = new Point(75, 80);
                panel1.Visible = true;
                panel2.Visible = false;
            }
            else
            {
                panel1.Location = new Point(75, 80);
                panel1.Visible = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                panel2.Location = new Point(75, 80);
                panel2.Visible = true;
                panel1.Visible = false;
            }
            else
            {
                panel2.Location = new Point(75, 80);
                panel2.Visible = false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            gelirler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
            gelirler.tutar = Convert.ToDouble(textBox14.Text);
            gelirler.aciklama = textBox13.Text;
            gelirler.gelirTuru = comboBox1.Text;
            gelirler.tarih = DateTime.Now;

            islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Gelir raporu oluşturdu.";
            islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
            islemler.iszamani = DateTime.Now;
            baglan.islemler.Add(islemler);
            baglan.gelirler.Add(gelirler);
            baglan.SaveChanges();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            giderler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
            giderler.tutar = Convert.ToDouble(textBox1.Text);
            giderler.aciklama = textBox2.Text;
            giderler.giderkisi = textBox3.Text;
            giderler.tarih = DateTime.Now;

            islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Gider raporu oluşturdu.";
            islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
            islemler.iszamani = DateTime.Now;

            baglan.islemler.Add(islemler);
            baglan.giderler.Add(giderler);
            baglan.SaveChanges();

        }
    }
}
