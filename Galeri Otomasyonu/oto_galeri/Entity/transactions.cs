using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oto_galeri.Entity
{
    public class transactions
    {
        public int id { get; set; }
        [DisplayName("İşlem Yapan Kullanıcı")]
        public string isKullanici { get; set; }
        [DisplayName("Yapılan İş")]
        public string yapilanis { get; set; }
        [DisplayName("İşin Yapıldığı Zaman")]
        public DateTime iszamani { get; set; }
    }
}
