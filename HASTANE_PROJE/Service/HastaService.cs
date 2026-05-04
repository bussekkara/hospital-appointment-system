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
    internal class HastaService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectHastalar()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectHastalar");
            return dt;
        }
        public void InsertHastalar(HastaModel hastaModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hasta_ad", hastaModel.hasta_ad);
            parameters.Add("@hasta_soyad", hastaModel.hasta_soyad);
            parameters.Add("@hasta_tc", hastaModel.hasta_tc);
            parameters.Add("@hasta_dogum_tarih", hastaModel.hasta_dogum_tarih);
            parameters.Add("@hasta_tel", hastaModel.hasta_tel);
            sqlHelper.ExecuteNonQuery("sp_InsertHastalar", parameters);




        }
        public void UpdateHastalar(HastaModel hastaModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hasta_id", hastaModel.hasta_id);
            parameters.Add("@hasta_ad", hastaModel.hasta_ad);
            parameters.Add("@hasta_soyad", hastaModel.hasta_soyad);
            parameters.Add("@hasta_tc", hastaModel.hasta_tc);
            parameters.Add("@hasta_dogum_tarih", hastaModel.hasta_dogum_tarih);
            parameters.Add("@hasta_tel", hastaModel.hasta_tel);
            sqlHelper.ExecuteNonQuery("sp_UpdateHastalar",parameters);

        }
        public void DeleteHastalar(HastaModel hastaModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@hasta_id", hastaModel.hasta_id);
            sqlHelper.ExecuteNonQuery("sp_DeleteHastalar", parameters);


        }
    }
}
