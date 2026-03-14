using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class stockcar
    {
        public int id { get; set; }
        [DisplayName("Aracın Markası")]
        public string marka { get; set; }
        [DisplayName("Aracın Modeli")]
        public string model { get; set; }
        [DisplayName("Aracın Model Yılı")]
        public string yil { get; set; }
        [DisplayName("Aracın Rengi")]
        public string renk { get; set; }
        [DisplayName("Aracın Hasar Kaydı Durumu")]
        public bool hasarKaydi { get; set; }
        [DisplayName("Aracın Hasar Kaydı Tutarı")]
        public int hasarKaydiTutar { get; set; }
        [DisplayName("Plaka")]
        public string plaka { get; set; }
        [DisplayName("Fiyat")]
        public int fiyat { get; set; }
        [DisplayName("KM")]
        public int km { get; set; }
        [DisplayName("Motor Hacmi")]
        public string motorHacmi { get; set; }
        [DisplayName("Yakıt Tipi")]
        public string yakıtTipi { get; set; }
        [DisplayName("Vites Tipi")]
        public string vitesTipi { get; set; }
        [DisplayName("Şasi Numarası")]
        public string sasiNo { get; set; }
    }
}
