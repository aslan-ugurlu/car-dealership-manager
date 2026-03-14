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
    public partial class alltransactions: Form
    {
        public alltransactions()
        {
            InitializeComponent();
        }
        Context baglan = new Context();
        transactions islemler = new transactions();
        private void alltransactions_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = baglan.islemler.ToList();
        }
    }
}
