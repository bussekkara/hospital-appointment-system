using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HASTANE_PROJE.Model
{
    internal class RandevularModel
    {
        public int randevu_id {  get; set; }   
        public int hasta_ID { get; set; }
        public int doktor_ID { get; set; }
        public DateTime randevu_tarih_saat { get; set; }
        public int hastane_ID { get; set; }

    }
}
