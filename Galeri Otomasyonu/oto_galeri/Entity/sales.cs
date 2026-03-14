using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class sales
    {
        public int Id { get; set; }
        [DisplayName("Müşteri Adı")]
        public string musteriAdi { get; set; }
        [DisplayName("Satıcı Kullanıcı Adı")]
        public string saticiAdi { get; set; }
        [DisplayName("Müşteri TCK veya Vergi Numarası")]
        public string musteritcvergino { get; set; }
        [DisplayName("Adres")]
        public string musteriadres { get; set; }
        [DisplayName("Telefon Numarası")]
        public string musteritel { get; set; }
        [DisplayName("Aracın markası")]
        public string satilanMarka { get; set; }
        [DisplayName("Aracın Modeli")]
        public string satilanModel { get; set; }
        [DisplayName("Aracın Plakası")]
        public string satilanPlaka { get; set; }
        [DisplayName("Aracın Model Yılı")]
        public string satilanModelYili { get; set; }
        [DisplayName("Aracın Rengi")]
        public string satilanRenk { get; set; }
        [DisplayName("Aracın Şasi Numarası")]
        public string satilanSasiNo { get; set; }
        [DisplayName("Aracın Fiyatı")]
        public double satilanFiyat { get; set; }
        [DisplayName("Satılan Tarih")]
        public string satilanTarih { get; set; }
        [DisplayName("KDV Tutarı")]
        public double satilanKDV { get; set; }
        [DisplayName("Toplam Tutar")]
        public double satilanToplamTutar { get; set; }
        [DisplayName("Ödeme Türü")]
        public string satilanOdemeTuru { get; set; }
    }
}
