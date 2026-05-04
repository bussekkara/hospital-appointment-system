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
    internal class UzmanliklarService
    {
        string connection_string = ConfigurationManager.ConnectionStrings["HastaneConnection"].ConnectionString;
        public DataTable SelectUzmanlik()
        {
            DataTable dt = new DataTable();
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            dt = sqlHelper.GetTable("sp_SelectUzmanlik");
            return dt;
        }
        public void InsertUzmanlik(UzmanliklarModel uzmanliklarModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@uzmanlik_tur", uzmanliklarModel.uzmanlik_tur);
            sqlHelper.ExecuteNonQuery("sp_InsertUzmanlik",parameters);
        }
        public void UpdateUzmanlik(UzmanliklarModel uzmanliklarModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@uzmanlik_id", uzmanliklarModel.uzmanlik_id);
            parameters.Add("@uzmanlik_tur", uzmanliklarModel.uzmanlik_tur);
            sqlHelper.ExecuteNonQuery("sp_UpdateUzmanlik", parameters);

        }
        public void DeleteUzmanlik(UzmanliklarModel uzmanliklarModel)
        {
            SqlHelper sqlHelper = new SqlHelper(connection_string);
            Dictionary<string, Object> parameters = new Dictionary<string, Object>();
            parameters.Add("@uzmanlik_id", uzmanliklarModel.uzmanlik_id);
            sqlHelper.ExecuteNonQuery("sp_DeleteUzmanlik", parameters);


        }



    }
}
