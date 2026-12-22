using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheGallery.Objects;

namespace TheGallery.DBAccess
{
    public class Exhibition_SalesTableDBAccess
    {
        // Creates a database object to access the database
        private Database db;

        // Constructor used to access the existing database connection
        public Exhibition_SalesTableDBAccess(Database database)
        {
            db = database;
        }

        // Retrieves all exhibition sales records from the exhibition sales table
        public List<Exhibition_SalesTable> getAllExhibitionSales()
        {
            // Creates an empty list to store the exhibition sales records
            List<Exhibition_SalesTable> exhibitionSales = new List<Exhibition_SalesTable>();
            // Checks if the database connection is successful
            if (db.connect())
            {
                // Creates an SQL command to retrieve all exhibition sales records
                db.Cmd = new SqlCommand("SELECT * FROM Exhibition_SalesTable", db.Conn);

                // Executes the command and reads the returned records
                db.Rdr = db.Cmd.ExecuteReader();

                // Loops through each exhibition sales record
                while (db.Rdr.Read())
                {
                    // Converts the record into an exhibition sales object and adds it to the list
                    exhibitionSales.Add(getExhibitionSalesFromReader(db.Rdr));
                }

                // Closes the reader and database connection
                db.Rdr.Close();
                db.Conn.Close();
            }

            // Returns the completed list of exhibition sales records
            return exhibitionSales;
        }

        // Retrieves an exhibition sales record using its ID
        public Exhibition_SalesTable getExhibitionSalesByID(int exhibitionSalesID)
        {
            // Creates an empty exhibition sales object
            Exhibition_SalesTable exhibitionSales = null;   
            // Checks if the database connection is successful
            if (db.connect())
            {
                // Creates an SQL command to search for a specific Sales record by its ID
                db.Cmd = new SqlCommand(
                    "SELECT * FROM Exhibition_SalesTable WHERE Exhibitions_SalesID = @ExhibitionSalesID",
                    db.Conn);

                // Passes the exhibition sales ID into the SQL command
                db.Cmd.Parameters.AddWithValue("@ExhibitionSalesID", exhibitionSalesID);

                // Executes the SQL command
                db.Rdr = db.Cmd.ExecuteReader();

                // Checks if a matching exhibition sales record has been found
                if (db.Rdr.Read())
                {
                    // Converts the database record into an exhibition sales object
                    exhibitionSales = getExhibitionSalesFromReader(db.Rdr);
                }

                // Closes the reader and database connection
                db.Rdr.Close();
                db.Conn.Close();
            }

            // Returns the exhibition sales record that was found
            return exhibitionSales;
        }

        // Converts a database record into an Exhibition_SalesTable object
        private Exhibition_SalesTable getExhibitionSalesFromReader(SqlDataReader reader)
        {
            // Creates a new exhibition sales object
            Exhibition_SalesTable exhibitionSales = new Exhibition_SalesTable();

            exhibitionSales.ExhibitionSalesID = reader.GetInt32(0);
            exhibitionSales.ExhibitionStockID = reader.GetInt32(1);
            exhibitionSales.GuestExhibitionsID = reader.GetInt32(2);
            exhibitionSales.StickerColour = reader.GetString(3);
            exhibitionSales.DepositPaid =  reader.GetBoolean(4);
            exhibitionSales.PaidInFull =  reader.GetBoolean(5);
            exhibitionSales.DeliveryRequired =  reader.GetBoolean(6);
            // Returns the completed exhibition sales object
            return exhibitionSales;
        }
    }
}
