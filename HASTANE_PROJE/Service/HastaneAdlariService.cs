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
    internal class HastaneAdlariService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectHastane_Adlari()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectHastane_Adlari");
            return dt;
        }
        public void InsertHastane_Adlari(HastaneAdlariModel hastaneAdlariModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hastane_ad", hastaneAdlariModel.hastane_ad);
            parameters.Add("@hastane_konum_Id", hastaneAdlariModel.hastane_konum_ID);
          
            sqlHelper.ExecuteNonQuery("sp_InsertHastane_Adlari", parameters);
        }
        public void UpdateHastane_Adlari(HastaneAdlariModel hastaneAdlariModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hastane_id", hastaneAdlariModel.hastane_id);
            parameters.Add("@hastane_ad", hastaneAdlariModel.hastane_ad);
            parameters.Add("@hastane_konum_Id", hastaneAdlariModel.hastane_konum_ID);

            sqlHelper.ExecuteNonQuery("sp_UpdateHastane_Adlari", parameters);



        }
        public void DeleteHastane_Adlari(HastaneAdlariModel hastaneAdlariModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hastane_id", hastaneAdlariModel.hastane_id);
            sqlHelper.ExecuteNonQuery("sp_DeleteHastane_Adlari", parameters);
        }
    }
}
