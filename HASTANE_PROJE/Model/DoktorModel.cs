using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HASTANE_PROJE.Model
{
    internal class DoktorModel
    {
        public int doktor_id {  get; set; }
        public string doktor_ad { get; set; }
        public string doktor_soyad { get;set; }
        public int uzmanlik_ID {  get; set; }
        public string telefon_no {  get; set; }
        public bool cinsiyet {  get; set; }

    }
}
