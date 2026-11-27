    using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class kullanici
    {
        public int id { get; set; }

        [DisplayName("Kullanıcı Adı")]
        public string KullaniciAdi { get; set; }
        [DisplayName("Ad Soyad")]
        public string adSoyad { get; set; }
        [DisplayName("Şifre")]
        public string sifre { get; set; }
        [DisplayName("Yetki")]
        public string yetki { get; set; }
        [DisplayName("Kayıt Yapan Kişi")]
        public string kayityapan { get; set; }
        [DisplayName("Telefon Numarası")]
        public string telefonno { get; set; }
    }
}
