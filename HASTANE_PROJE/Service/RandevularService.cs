using CedBiletProje.Helpers;
using HASTANE_PROJE.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HASTANE_PROJE.Service
{
    internal class RandevularService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectRandevular()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectRandevular");
            return dt;
        }
        public void InsertRandevular(RandevularModel randevularModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hasta_ID", randevularModel.hasta_ID);
            parameters.Add("@doktor_ID",randevularModel.doktor_ID);
            parameters.Add("@randevu_tarih_saat", randevularModel.randevu_tarih_saat);
            parameters.Add("@hastane_ID", randevularModel.hastane_ID);
            sqlHelper.ExecuteNonQuery("sp_InsertRandevular", parameters);

        }
        public void UpdateRandevular(RandevularModel randevularModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@randevu_id", randevularModel.randevu_id);
            parameters.Add("@hasta_ID", randevularModel.hasta_ID);
            parameters.Add("@doktor_ID", randevularModel.doktor_ID);
            parameters.Add("@randevu_tarih_saat", randevularModel.randevu_tarih_saat);
            parameters.Add("@hastane_ID", randevularModel.hastane_ID);
            sqlHelper.ExecuteNonQuery("sp_UpdateRandevular", parameters);
        }
        public void DeleteRandevular(RandevularModel randevularModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@randevu_id", randevularModel.randevu_id);
            sqlHelper.ExecuteNonQuery("sp_DeleteRandevular", parameters);

        }
    }
}
