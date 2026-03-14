using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class giris
    {
        public int id { get; set; }
        [DisplayName("Giriş Yapan Kullanıcı Adı")]
        public string kullaniciAdi { get; set; }
        [DisplayName("Giriş Yapılan Tarih")]
        public DateTime girisTarihi { get; set; }
    }
}
