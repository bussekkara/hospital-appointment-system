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
    internal class DoktorHastaneService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectDoktorHastane()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectDoktorHastane");
            return dt;
        }
        public void InsertDoktorHastane(DoktorHastaneModel doktorhastaneModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("doktor_ID", doktorhastaneModel.doktor_ID);
            parameters.Add("hastane_ID", doktorhastaneModel.hastane_ID);
            

            sqlHelper.ExecuteNonQuery("sp_InsertDoktorHastane", parameters);
        }
        public void UpdateDoktorHastane(DoktorHastaneModel doktorhastaneModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@doktorhastane_id", doktorhastaneModel.doktorhastane_id);
            parameters.Add("@doktor_ID", doktorhastaneModel.doktor_ID);
            parameters.Add("@hastane_ID", doktorhastaneModel.hastane_ID);

            sqlHelper.ExecuteNonQuery("sp_UpdateDoktorHastane", parameters);


        }
        public void DeleteDoktorHastane(DoktorHastaneModel doktorhastaneModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("doktorhastane_id", doktorhastaneModel.doktorhastane_id);

            sqlHelper.ExecuteNonQuery("sp_DeleteDoktorHastane", parameters);

        }
        public DataTable GetHastanelerByDoktor(int doktorId)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@doktor_id", doktorId);

            DataTable dt = sqlHelper.GetTable("sp_GetHastanelerByDoktor", parameters);
            return dt;
        }
        public DataTable GetHastanelerByUzmanlik(int uzmanlikId)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            var parameters = new Dictionary<string, object>();
            parameters.Add("@uzmanlikId", uzmanlikId);
            return sqlHelper.GetTable("sp_GetHastanelerByUzmanlik", parameters);
        }

        public DataTable GetDoktorByUzmanlikVeHastane(int uzmanlikId, int hastaneId)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            var parameters = new Dictionary<string, object>();
            parameters.Add("@uzmanlikId", uzmanlikId);
            parameters.Add("@hastaneId", hastaneId);
            return sqlHelper.GetTable("sp_GetDoktorByUzmanlikVeHastane", parameters);
        }
        public DataTable GetDoktorByUzmanlik(int uzmanlikId)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            parameters.Add("@uzmanlik_id", uzmanlikId);

            // SP ile döndür
            DataTable dt = sqlHelper.GetTable("sp_GetDoktorByUzmanlik", parameters);
            return dt;
        }




    }
}
