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
        // These variables store the objects needed to communicate with the database.
        private SqlCommand cmd;
        private SqlConnection conn;
        private SqlDataReader rdr;

        // Allows other classes to access and change the SQL command.
        public SqlCommand Cmd
        {
            get { return cmd; }
            set { cmd = value; }
        }

        // Allows other classes to access and change the database connection.
        public SqlConnection Conn
        {
            get { return conn; }
            set { conn = value; }
        }

        // Allows other classes to access and change the data reader.
        public SqlDataReader Rdr
        {
            get { return rdr; }
            set { rdr = value; }
        }

        // Constructor for the Database class.
        public Database()
        {
        }

        // Attempts to connect the application to the Gallery database.
        // Returns true if the connection is successful, otherwise returns false.
        public bool connect()
        {
            // Creates a connection string builder, to hold the database details.
            SqlConnectionStringBuilder scStrBuild =
                new SqlConnectionStringBuilder();

            // what server the database is located in.
            scStrBuild.DataSource = "martinslaptop\\sqlexpress";

            // Specifies the name of the database the application will connect to.
            scStrBuild.InitialCatalog = "Gallery3389";

            // Uses Windows Authentication to log into SQL Server.
            scStrBuild.IntegratedSecurity = true;

            // Allows the connection to trust the server certificate.
            scStrBuild.TrustServerCertificate = true;

            // Creates a new SQL connection using the connection string.
            conn = new SqlConnection(scStrBuild.ToString());

            // Tries to open the connection to the database.
            try
            {
                conn.Open();
            }
            // Catches any SQL errors that occur when attempting to connect.
            catch (SqlException ex)
            {
                // Displays the error in the console to help identify the problem.
                Console.WriteLine(ex);
            }

            // Checks whether the database connection has successfully opened.
            if (conn.State == ConnectionState.Open)
            {
                // Returns true if the connection is open.
                return true;
            }
            else
            {
                // Returns false if the connection is not open.
                return false;
            }
        }
    }



}

