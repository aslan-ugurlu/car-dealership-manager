using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using oto_galeri.car;
using oto_galeri.Entity;
using oto_galeri.finance;
using oto_galeri.sell;
using oto_galeri.Statistics;
using oto_galeri.user;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace oto_galeri
{
    public partial class Form1 : Form
    {
        GroupBox secili;
        public string kullaniciAdi;
        public Form1()
        {
            InitializeComponent();
        }
        public void gelenka(string gelenKullaniciAdi)
        {
            kullaniciAdi = gelenKullaniciAdi;
        }

        Context baglan = new Context();
        kullanici kullanicilar = new kullanici();
        giris girisler = new giris();
        gelir gelirler = new gelir();

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void kullanicidata_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public string girisyapanadı;
        private void Form1_Load(object sender, EventArgs e)
        {
            girisyapanadı = KullaniciBilgisi.KullaniciAdi;
            var bulunan = baglan.kullanicilar.Where(x => x.KullaniciAdi == girisyapanadı).Select(x => x.adSoyad).FirstOrDefault();
            label6.Text = $"Sayın {bulunan}, hoşgeldiniz.";
            //var kullanicilarr = baglan.kullanicilar.Select(x => new { Ad_Soyad = x.adSoyad } ).ToList();
            dataGridView1.DataSource = baglan.girisler.ToList();
            var satislar = baglan.satislar.Select(x => new { Satici = x.saticiAdi, Musteri = x.musteriAdi, Araba = x.satilanMarka, Model = x.satilanModel, Fiyat = x.satilanFiyat }).ToList();
            satisdata.DataSource = satislar;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult cikissoru = MessageBox.Show("Çıkış yapmak istediğinize emin misiniz?","Çıkış",MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
            if (cikissoru == DialogResult.OK)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loginscreen login = new loginscreen();
            GroupBoxKapat();
            this.Close();
            login.Show();
        }
        public void GroupBoxAc(GroupBox secili)
        {
            GroupBox[] gruplar = new GroupBox[] {kullanicigroup, satisgroup, finansgroup, aracgroup, istatistikgroup };
            foreach (GroupBox grup in gruplar)
            {
                if (grup != secili)
                {
                    grup.Visible = false;
                }
            }
            secili.Visible = true;
        }
        public void GroupBoxKapat()
        {
            GroupBox[] gruplar = new GroupBox[] { kullanicigroup, satisgroup, finansgroup, aracgroup, istatistikgroup };
            foreach (GroupBox grup in gruplar)
            {
                grup.Visible = false;
            }

        }
        private void button6_Click(object sender, EventArgs e)
        {
            string aranankullanici = girisyapanadı;
            var girisyetki = baglan.kullanicilar.Where(x => x.KullaniciAdi == aranankullanici).Select(x => x.yetki).FirstOrDefault();
            if (girisyetki == "Yönetici")
            {
                secili = finansgroup;
                secili.Location = new Point(736, 193);
                GroupBoxAc(secili);
            }
            else
            {
                MessageBox.Show("Bu alana erişim yetkiniz yok.");
            }
        }

        private void istatistikgroup_Enter(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            secili = aracgroup;
            secili.Location = new Point(736, 193);
            GroupBoxAc(secili);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            secili = satisgroup;
            secili.Location = new Point(736, 193);
            GroupBoxAc(secili);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            secili = istatistikgroup;
            secili.Location = new Point(736, 193);
            GroupBoxAc(secili);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string aranankullanici = girisyapanadı;
            var girisyetki = baglan.kullanicilar.Where(x => x.KullaniciAdi == aranankullanici).Select(x => x.yetki).FirstOrDefault();
            if (girisyetki == "Yönetici")
            {
                secili = kullanicigroup;
                secili.Location = new Point(736, 193);
                GroupBoxAc(secili);
            }
            else
            {
                MessageBox.Show("Bu alana erişim yetkiniz yok.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GroupBoxKapat();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            registerscreen reg = new registerscreen();
            reg.ShowDialog();
        }

        private void label20_Click(object sender, EventArgs e)
        {
            
        }

        private void label19_Click(object sender, EventArgs e)
        {
            usersandpermission userspermission = new usersandpermission();
            userspermission.ShowDialog();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            bill billf = new bill();
            billf.ShowDialog();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            salesreport salereport = new salesreport();
            salereport.ShowDialog();
        }

        private void sgor_Click(object sender, EventArgs e)
        {
            stock stocks = new stock();
            stocks.ShowDialog();
        }

        private void ssor_Click(object sender, EventArgs e)
        {
            stocksearch stockssearch = new stocksearch();
            stockssearch.ShowDialog();
        }

        private void sekle_Click(object sender, EventArgs e)
        {
            stockappendremove stockappendandremove = new stockappendremove();
            stockappendandremove.ShowDialog();
        }

        private void label12_Click(object sender, EventArgs e)
        {
            moneyflow moneyflows = new moneyflow();
            moneyflows.ShowDialog();
        }

        private void label11_Click(object sender, EventArgs e)
        {
            viewmoneyflow moneyflowview = new viewmoneyflow();
            moneyflowview.ShowDialog();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            customers formcustom = new customers();
            formcustom.ShowDialog();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            alltransactions transactionf = new alltransactions();
            transactionf.ShowDialog();
        }

        public void CiroHesapla()
        {
            string aranankullanici = girisyapanadı;
            var girisyetki = baglan.kullanicilar.Where(x => x.KullaniciAdi == aranankullanici).Select(x => x.yetki).FirstOrDefault();
            if (girisyetki == "Yönetici")
            {
                var kazanc = baglan.gelirler.Sum(x => x.tutar);
                MessageBox.Show("Şirketin Toplam Cirosu: " + kazanc.ToString());
            }
            else
            {
                MessageBox.Show("Bu alana erişim yetkiniz yok.");
            }
        }
        private void label2_Click_1(object sender, EventArgs e)
        {
            CiroHesapla();
        }
    }
}
