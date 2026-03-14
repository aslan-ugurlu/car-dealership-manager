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

namespace oto_galeri
{
    public partial class loginscreen : Form
    {
        public loginscreen()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        giris girisler = new giris();
        public string giriskullaniciadi;
        private void button1_Click(object sender, EventArgs e)
        {
            giriskullaniciadi = namebox.Text;
            string password = passwordbox.Text;

            var kullanici = baglan.kullanicilar.FirstOrDefault(x => x.KullaniciAdi == giriskullaniciadi && x.sifre == password);
            if (kullanici != null)
            {
                Form1 anasayfa = new Form1();
                KullaniciBilgisi.KullaniciAdi = giriskullaniciadi;
                girisler.kullaniciAdi = KullaniciBilgisi.KullaniciAdi;
                girisler.girisTarihi = DateTime.Now;
                baglan.girisler.Add(girisler);
                baglan.SaveChanges();
                anasayfa.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı");
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void namebox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
