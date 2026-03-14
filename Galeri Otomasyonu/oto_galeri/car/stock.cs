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
    public partial class stock : Form
    {
        public stock()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        private void stock_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.arabalar.ToList();
        }
    }
}
