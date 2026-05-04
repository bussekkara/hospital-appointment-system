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
    internal class KonumService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectKonumlar()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectKonumlar");
            return dt;
        }
        public void InsertKonumlar(KonumModel konumModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            
            parameters.Add("@hastane_ad", konumModel.konum_ad);

            sqlHelper.ExecuteNonQuery("sp_InsertKonumlar", parameters);
        }
        public void UpdateKonumlar(KonumModel konumModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@konum_id",konumModel.konum_ad);
            parameters.Add("@hastane_ad", konumModel.konum_ad);

            sqlHelper.ExecuteNonQuery("sp_UpdateKonumlar", parameters);

        }
        public void DeleteKonumlar(KonumModel konumModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@konum_id", konumModel.konum_ad);

            sqlHelper.ExecuteNonQuery("sp_DeleteKonumlar", parameters);


        }
    }
}
