using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class customer
    {
        public int id { get; set; }
        [DisplayName("Müşteri Ad Soyad")]
        public string adSoyad { get; set; }
        [DisplayName("Müşteri Telefon Numarası")]
        public string telefon { get; set; }
        [DisplayName("Müşteri TCK No")]
        public string tcNo { get; set; }
        [DisplayName("Müşteri Adres")]
        public string adres { get; set; }
    }
}
