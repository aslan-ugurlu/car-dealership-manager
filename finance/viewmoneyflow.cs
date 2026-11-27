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
    public partial class viewmoneyflow : Form
    {
        public viewmoneyflow()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        gelir gelirler = new gelir();
        gider giderler = new gider();
        private void viewmoneyflow_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.gelirler.ToList();
            dataGridView2.DataSource = baglan.giderler.ToList();
        }
    }
}
