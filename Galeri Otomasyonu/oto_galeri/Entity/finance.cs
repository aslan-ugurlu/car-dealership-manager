using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class gelir
    {
        public int id { get; set; }
        [DisplayName("Kullanıcı Adı")]
        public string kullaniciadi { get; set; }
        [DisplayName("Gelir Türü")]
        public string gelirTuru { get; set; }
        [DisplayName("Tarih")]
        public DateTime tarih { get; set; }
        [DisplayName("Açıklama")]
        public string aciklama { get; set; }
        [DisplayName("Tutar")]
        public double tutar { get; set; }
        
    }
    public class gider
    {
        public int id { get; set; }
        [DisplayName("Kullanıcı Adı")]
        public string kullaniciadi { get; set; }
        [DisplayName("Gider Yapılan Kişi/Firma")]
        public string giderkisi { get; set; }
        [DisplayName("Tarih")]
        public DateTime tarih { get; set; }
        [DisplayName("Açıklama")]
        public string aciklama { get; set; }
        [DisplayName("Tutar")]
        public double tutar { get; set; }
    }
}
