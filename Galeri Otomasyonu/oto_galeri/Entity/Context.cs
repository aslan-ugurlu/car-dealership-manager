using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class Context : DbContext
    {
        public Context() : base("baglantim")
        {

        }
        public DbSet<kullanici> kullanicilar { get; set; }
        public DbSet<stockcar> arabalar { get; set; }
        public DbSet<gelir> gelirler { get; set; }
        public DbSet<gider> giderler { get; set; }
        public DbSet<customer> musteri { get; set; }
        public DbSet<sales> satislar { get; set; }
        public DbSet<transactions> islemler { get; set; }
        public DbSet<giris> girisler { get; set; }
    }
}
