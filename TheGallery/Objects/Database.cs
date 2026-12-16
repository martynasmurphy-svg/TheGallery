using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace TheGallery.Objects
{
        public class Database
        {
            private SqlCommand cmd;
            private SqlConnection conn;
            private SqlDataReader rdr;

            public SqlCommand Cmd
            {
                get { return cmd; }
                set { cmd = value; }
            }

            public SqlConnection Conn
            {
                get { return conn; }
                set { conn = value; }
            }

            public SqlDataReader Rdr
            {
                get { return rdr; }
                set { rdr = value; }
            }

            public Database()
            {
            }


        public bool connect()
        {
            SqlConnectionStringBuilder scStrBuild =
                new SqlConnectionStringBuilder();

            scStrBuild.DataSource = "martinslaptop\\sqlexpress";
            scStrBuild.InitialCatalog = "Gallery3389";
            scStrBuild.IntegratedSecurity = true;
            scStrBuild.TrustServerCertificate = true;

            conn = new SqlConnection(scStrBuild.ToString());

            try
            {
                conn.Open();
            }
            catch (SqlException ex)
            {
                Console.WriteLine(ex);
            }

            if (conn.State == ConnectionState.Open)
            {
                return true;
            }
            else
            {
                return false;
            }
        }




    }

}
