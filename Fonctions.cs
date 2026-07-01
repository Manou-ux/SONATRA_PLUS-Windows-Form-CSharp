using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocationVoiture
{
    class Fonctions
    {
        private SqlConnection Con;
        private SqlCommand cmd;
        private DataTable dt;
        private string ConStr;
        private SqlDataAdapter sda;
        public Fonctions()
        {
            ConStr = @"Data Source=DESKTOP-3DT5907;Initial Catalog=LocationVoitureBD;Integrated Security=True";
            Con = new SqlConnection(ConStr);
            cmd = new SqlCommand();
            cmd.Connection = Con;
        }

        public DataTable RecupererData(string Req)
        {
            dt = new DataTable();
            sda = new SqlDataAdapter(Req, ConStr);
            sda.Fill(dt);
            return dt;
        }

        public int EnvoyerData(string Req)
        {
            int cnt = 0;
            if(Con.State == ConnectionState.Closed)
            {
                Con.Open();
            }
            cmd.CommandText = Req;
            cnt = cmd.ExecuteNonQuery();
            Con.Close();
            return cnt;
        } 
    }
}
