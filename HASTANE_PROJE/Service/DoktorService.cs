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
    internal class DoktorService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectDoktorlar()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectDoktorlar");
            return dt;
        }
        public void InsertDoktorlar(DoktorModel doktorModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("doktor_ad", doktorModel.doktor_ad);
            parameters.Add("@doktor_soyad", doktorModel.doktor_soyad);
            parameters.Add("@uzmanlik_ID", doktorModel.uzmanlik_ID);
            parameters.Add("@telefon_no", doktorModel.telefon_no);
            parameters.Add("@cinsiyet", doktorModel.cinsiyet);

            sqlHelper.ExecuteNonQuery("sp_InsertDoktorlar", parameters);
        }
        public void UpdateDoktorlar(DoktorModel doktorModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@doktor_id", doktorModel.doktor_id);
            parameters.Add("doktor_ad", doktorModel.doktor_ad);
            parameters.Add("@doktor_soyad", doktorModel.doktor_soyad);
            parameters.Add("@uzmanlik_ID", doktorModel.uzmanlik_ID);
            parameters.Add("@telefon_no", doktorModel.telefon_no);
            parameters.Add("@cinsiyet", doktorModel.cinsiyet);

            sqlHelper.ExecuteNonQuery("sp_UpdateDoktorlar", parameters);


        }
        public void DeleteDoktorlar(DoktorModel doktorModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("doktor_id", doktorModel.doktor_id);

            sqlHelper.ExecuteNonQuery("sp_DeleteDoktorlar", parameters);

        }

        



        
    }
}
