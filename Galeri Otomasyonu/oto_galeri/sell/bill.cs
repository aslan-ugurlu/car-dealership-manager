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
    public partial class bill : Form
    {
        public bill()
        {
            InitializeComponent();
        }

        Context baglan = new Context();
        kullanici kullanicilar = new kullanici();
        customer musteriler = new customer();
        sales satilan = new sales();
        gelir gelirler = new gelir();
        stockcar car = new stockcar();
        loginscreen login = new loginscreen();
        transactions islemler = new transactions();
        gider giderler = new gider();
        private void textBox12_TextChanged(object sender, EventArgs e)
        {
            try {
                if (Convert.ToInt32(textBox12.Text) >= 0)
                {
                    double satisfiyat = Convert.ToDouble(textBox12.Text);
                    double kdv = 0.20;
                    double kdvtutarı = satisfiyat * kdv;
                    double kdvliFiyat = satisfiyat + (satisfiyat * kdv);
                    textBox11.Text = kdvtutarı.ToString();
                    textBox10.Text = kdvliFiyat.ToString();
                }
                else
                    MessageBox.Show("Lütfen geçerli bir fiyat giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch
            {
                MessageBox.Show("Lütfen sadece sayı girin.");
                textBox12.Text = "";
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                musteriler.adSoyad = textBox26.Text;
                musteriler.tcNo = textBox24.Text;
                musteriler.adres = textBox23.Text;
                musteriler.telefon = textBox22.Text;

                satilan.musteriAdi = textBox26.Text;
                satilan.saticiAdi = KullaniciBilgisi.KullaniciAdi;
                satilan.musteritcvergino = textBox24.Text;
                satilan.musteriadres = textBox23.Text;
                satilan.musteritel = textBox22.Text;
                satilan.satilanMarka = textBox18.Text;
                satilan.satilanModel = textBox17.Text;
                satilan.satilanPlaka = textBox16.Text;
                satilan.satilanSasiNo = textBox15.Text;
                satilan.satilanFiyat = Convert.ToDouble(textBox14.Text);
                satilan.satilanKDV = Convert.ToDouble(textBox13.Text);
                satilan.satilanToplamTutar = Convert.ToDouble(textBox9.Text);
                satilan.satilanOdemeTuru = comboBox2.Text;
                satilan.satilanTarih = dateTimePicker2.Text;
                satilan.satilanModelYili = textBox20.Text;
                satilan.satilanRenk = textBox25.Text;

                int arananID = Convert.ToInt32(dataGridView3.CurrentRow.Cells[0].Value);
                stockcar bulunan = baglan.arabalar.Where(x => x.id == arananID).FirstOrDefault();
                if (bulunan.fiyat > 0)
                {
                    int deger = (int)satilan.satilanFiyat - (int)bulunan.fiyat;
                    if (deger > 0)
                    {
                        gelirler.tutar = deger;
                        gelirler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
                        gelirler.tarih = dateTimePicker1.Value;
                        gelirler.aciklama = $"{satilan.satilanMarka} Marka, {satilan.satilanModel} Model araç başarı ile satılmıştır.";
                        gelirler.gelirTuru = "Araç Satışı";
                        baglan.gelirler.Add(gelirler);

                    }
                    if (deger < 0)
                    {
                        giderler.tutar = Math.Abs(deger);
                        giderler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
                        giderler.tarih = dateTimePicker1.Value;
                        giderler.aciklama = $"{satilan.satilanMarka} Marka, {satilan.satilanModel} Model araç başarı ile satılmıştır. Aracın stok fiyatı altında olduğu için kazanç eksi yönde olmuştur.";
                        giderler.giderkisi = "Kendi";
                        baglan.giderler.Add(giderler);

                    }
                }
                else if (bulunan.fiyat == 0)
                {
                    gelirler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
                    gelirler.tarih = dateTimePicker2.Value;
                    gelirler.tutar = satilan.satilanFiyat;
                    gelirler.aciklama = $"{satilan.satilanMarka} Marka, {satilan.satilanModel} Model araç başarı ile satılmıştır.";
                    gelirler.gelirTuru = "Araç Satışı";
                    baglan.gelirler.Add(gelirler);
                }


                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış oluşturdu.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;
                var aranan = baglan.arabalar.Where(x => x.marka == satilan.satilanMarka || x.model == satilan.satilanModel || x.yil == satilan.satilanModelYili || x.renk == satilan.satilanRenk || x.plaka == satilan.satilanPlaka || x.sasiNo == satilan.satilanSasiNo).FirstOrDefault();
                if (aranan != null)
                {
                    baglan.satislar.Add(satilan);
                    baglan.islemler.Add(islemler);
                    baglan.arabalar.Remove(aranan);
                    baglan.SaveChanges();
                    MessageBox.Show("Araç satışı başarılı bir şekilde gerçekleşti.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Araç bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Lütfen tüm alanları doldurduğunuzdan emin olun.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dataGridView3.DataSource = baglan.arabalar.ToList();
            dataGridView1.DataSource = baglan.musteri.ToList();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                musteriler.adSoyad = textBox1.Text;
                musteriler.tcNo = textBox2.Text;
                musteriler.adres = textBox3.Text;
                musteriler.telefon = textBox4.Text;

                satilan.musteriAdi = textBox1.Text;
                satilan.saticiAdi = KullaniciBilgisi.KullaniciAdi;
                satilan.musteritcvergino = textBox2.Text;
                satilan.musteriadres = textBox3.Text;
                satilan.musteritel = textBox4.Text;
                satilan.satilanMarka = textBox8.Text;
                satilan.satilanModel = textBox7.Text;
                satilan.satilanPlaka = textBox6.Text;
                satilan.satilanSasiNo = textBox5.Text;
                satilan.satilanFiyat = Convert.ToDouble(textBox12.Text);
                satilan.satilanKDV = Convert.ToDouble(textBox11.Text);
                satilan.satilanToplamTutar = Convert.ToDouble(textBox10.Text);
                satilan.satilanOdemeTuru = comboBox1.Text;
                satilan.satilanTarih = dateTimePicker1.Text;
                satilan.satilanModelYili = textBox19.Text;
                satilan.satilanRenk = textBox21.Text;
                int arananID = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
                stockcar bulunan = baglan.arabalar.Where(x => x.id == arananID).FirstOrDefault();
                if (bulunan.fiyat > 0)
                {
                    int deger = (int)satilan.satilanFiyat - (int)bulunan.fiyat;
                    if (deger > 0)
                    {
                        gelirler.tutar = deger;
                        gelirler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
                        gelirler.tarih = dateTimePicker1.Value;
                        gelirler.aciklama = $"{satilan.satilanMarka} Marka, {satilan.satilanModel} Model araç başarı ile satılmıştır.";
                        gelirler.gelirTuru = "Araç Satışı";
                        baglan.gelirler.Add(gelirler);

                    }
                    if (deger < 0)
                    {
                        giderler.tutar = Math.Abs(deger);
                        giderler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
                        giderler.tarih = dateTimePicker1.Value;
                        giderler.aciklama = $"{satilan.satilanMarka} Marka, {satilan.satilanModel} Model araç başarı ile satılmıştır. Aracın stok fiyatı altında olduğu için kazanç eksi yönde olmuştur.";
                        giderler.giderkisi = "Kendi";
                        baglan.giderler.Add(giderler);

                    }
                }
                else if (bulunan.fiyat == 0)
                {
                    gelirler.kullaniciadi = KullaniciBilgisi.KullaniciAdi;
                    gelirler.tarih = dateTimePicker2.Value;
                    gelirler.tutar = satilan.satilanFiyat;
                    gelirler.aciklama = $"{satilan.satilanMarka} Marka, {satilan.satilanModel} Model araç başarı ile satılmıştır.";
                    gelirler.gelirTuru = "Araç Satışı";
                    baglan.gelirler.Add(gelirler);
                }

                islemler.yapilanis = $"{KullaniciBilgisi.KullaniciAdi}, Satış oluşturdu.";
                islemler.isKullanici = KullaniciBilgisi.KullaniciAdi;
                islemler.iszamani = DateTime.Now;

                var aranan = baglan.arabalar.Where(x => x.marka == satilan.satilanMarka || x.model == satilan.satilanModel || x.yil == satilan.satilanModelYili || x.renk == satilan.satilanRenk || x.plaka == satilan.satilanPlaka || x.sasiNo == satilan.satilanSasiNo).FirstOrDefault();
                if (aranan != null)
                {
                    baglan.satislar.Add(satilan);
                    baglan.musteri.Add(musteriler);
                    baglan.islemler.Add(islemler);
                    baglan.arabalar.Remove(aranan);
                    baglan.SaveChanges();
                    MessageBox.Show("Araç satışı başarılı bir şekilde gerçekleşti.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Araç bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                dataGridView2.DataSource = baglan.arabalar.ToList();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Lütfen tüm alanları doldurduğunuzdan emin olun."+hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {
            if (Convert.ToInt32(textBox14.Text) >= 0)
            {
                double satisfiyat = Convert.ToDouble(textBox14.Text);
                double kdv = 0.20;
                double kdvtutarı = satisfiyat * kdv;
                double kdvliFiyat = satisfiyat + (satisfiyat * kdv);
                textBox13.Text = kdvtutarı.ToString();
                textBox9.Text = kdvliFiyat.ToString();
            }
            else
                MessageBox.Show("Lütfen geçerli bir fiyat giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void bill_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.musteri.ToList();
            dataGridView2.DataSource = baglan.arabalar.ToList();
            dataGridView3.DataSource = baglan.arabalar.ToList();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                int arananID = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
                stockcar bulunan = baglan.arabalar.Where(x => x.id == arananID).FirstOrDefault();
                if (bulunan != null)
                {
                    textBox8.Text = bulunan.marka;
                    textBox7.Text = bulunan.model;
                    textBox6.Text = bulunan.plaka;
                    textBox5.Text = bulunan.sasiNo;
                    textBox19.Text = bulunan.yil;
                    textBox21.Text = bulunan.renk;
                }
                else
                {
                    MessageBox.Show("Araç bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Lütfen seçim yapın");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView3_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                int arananID = Convert.ToInt32(dataGridView3.CurrentRow.Cells[0].Value);
                stockcar bulunan = baglan.arabalar.Where(x => x.id == arananID).FirstOrDefault();
                if (bulunan != null)
                {
                    textBox18.Text = bulunan.marka;
                    textBox17.Text = bulunan.model;
                    textBox16.Text = bulunan.plaka;
                    textBox15.Text = bulunan.sasiNo;
                    textBox20.Text = bulunan.yil;
                    textBox25.Text = bulunan.renk;
                }
                else
                {
                    MessageBox.Show("Araç bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Lütfen seçim yapın");
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                int arananID = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                customer bulunan = baglan.musteri.Where(x => x.id == arananID).FirstOrDefault();
                if (bulunan != null)
                {
                    textBox26.Text = bulunan.adSoyad;
                    textBox24.Text = bulunan.tcNo;
                    textBox23.Text = bulunan.adres;
                    textBox22.Text = bulunan.telefon;
                    
                }
                else
                {
                    MessageBox.Show("Araç bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch
            {
                MessageBox.Show("Lütfen seçim yapın");
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
