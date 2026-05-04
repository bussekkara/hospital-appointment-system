using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HASTANE_PROJE.Model
{
    internal class HastaModel
    {
        public int hasta_id { get; set; }
        public string hasta_ad { get; set; }
        public string hasta_soyad { get; set; }
        public string hasta_tc { get; set; }
        public DateTime hasta_dogum_tarih {get; set;}
        public string hasta_tel {  get; set; }

    

    }
}
