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
    public partial class stockappendremove : Form
    {
        public stockappendremove()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        kullanici kullanicilar = new kullanici();
        stockcar arabalar = new stockcar();
        transactions islemler = new transactions();
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                label15.Visible = true;
                textBox4.Visible = true;
            }
            /*else if (comboBox2.SelectedIndex == 1)
            {
                label15.Visible = false;
                textBox4.Visible = false;
            }*/
            else
            {
                label15.Visible = false;
                textBox4.Visible = false;
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            //11; 60
            if (radioButton1.Checked == true)
            {
                panel1.Location = new Point(11, 60);
                panel1.Visible = true;
                panel2.Visible = false;
            }
            else
            {
                panel1.Location = new Point(11, 60);
                panel1.Visible = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                panel2.Location = new Point(11, 60);
                panel2.Visible = true;
                panel1.Visible = false;
            }
            else
            {
                panel2.Location = new Point(11, 60);
                panel2.Visible = false;
            }
        }

        private void stockappendremove_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.arabalar.ToList();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                arabalar.marka = textBox1.Text;
                arabalar.model = textBox2.Text;
                arabalar.renk = textBox3.Text;
                if (comboBox2.SelectedIndex == 0)
                {
                    arabalar.hasarKaydi = true;
                    arabalar.hasarKaydiTutar = Convert.ToInt32(textBox4.Text);
                }
                else if (comboBox2.SelectedIndex == 1)
                {
                    arabalar.hasarKaydi = false;
                    arabalar.hasarKaydiTutar = 0;
                }
                else
                {
                    MessageBox.Show("Hasar kaydı durumu seçilmedi.");
                }
                arabalar.yil = textBox8.Text;
                arabalar.plaka = textBox7.Text;
                arabalar.sasiNo = textBox6.Text;
                arabalar.vitesTipi = comboBox3.Text;
                arabalar.fiyat = Convert.ToInt32(textBox5.Text);
                arabalar.km = Convert.ToInt32(textBox15.Text);
                arabalar.motorHacmi = textBox16.Text;
                arabalar.yakıtTipi = comboBox1.Text;

                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Yeni stok ekledi.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.arabalar.Add(arabalar);
                baglan.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lütfen tüm alanları doldurduğunuzdan emin olun.", ex.Message);
            }
        }
        private void textBox14_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow.Cells[0].Value != null)
            {
                var silinecekID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                stockcar silinecek = baglan.arabalar.Where(x => x.id == silinecekID).FirstOrDefault();
                baglan.arabalar.Remove(silinecek);
                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Stok sildi.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                baglan.islemler.Add(islemler);
                baglan.SaveChanges();
                baglan.SaveChanges();
                dataGridView1.DataSource = baglan.arabalar.ToList();
            }
            else
            {
                MessageBox.Show("Silinecek kullanıcı bulunamadı.");
            }
        }
    }
}
