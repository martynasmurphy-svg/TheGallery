using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheGallery.Objects;

namespace TheGallery.DBAccess
{
        public class CustomerTableDBAccess
        {
            // Creates a database object to access the database
            private Database db;

            // Constructor used to access the existing database connection
            public CustomerTableDBAccess(Database database)
            {
                db = database;
            }

            // Retrieves all customers from the customer table
            public List<CustomerTable> getAllCustomers()
            {
                // Creates an empty list to store the customers
                List<CustomerTable> customers = new List<CustomerTable>();

                // Checks if the database connection is successful
                if (db.connect())
                {
                    // Creates an SQL command to retrieve all customer records
                    db.Cmd = new SqlCommand("SELECT * FROM CustomerTable", db.Conn);

                    // Executes the command and reads the returned records
                    db.Rdr = db.Cmd.ExecuteReader();

                    // Loops through each customer record
                    while (db.Rdr.Read())
                    {
                        // Converts the record into a customer object and adds it to the list
                        customers.Add(getCustomerFromReader(db.Rdr));
                    }

                    // Closes the reader and database connection
                    db.Rdr.Close();
                    db.Conn.Close();
                }

                // Returns the completed list of customers
                return customers;
            }

            // Retrieves an individual customer using their ID
            public CustomerTable getCustomerByID(int customerID)
            {
                // Creates an empty customer object
                CustomerTable customer = null;

                // Checks if the database connection is successful
                if (db.connect())
                {
                    // Creates an SQL command to search for a specific customer
                    db.Cmd = new SqlCommand(
                        "SELECT * FROM CustomerTable WHERE CustomerID = @CustomerID",
                        db.Conn);

                    // Passes the customer ID into the SQL command
                    db.Cmd.Parameters.AddWithValue("@CustomerID", customerID);

                    // Executes the SQL command
                    db.Rdr = db.Cmd.ExecuteReader();

                    // Checks if a matching customer has been found
                    if (db.Rdr.Read())
                    {
                        // Converts the database record into a customer object
                        customer = getCustomerFromReader(db.Rdr);
                    }

                    // Closes the reader and database connection
                    db.Rdr.Close();
                    db.Conn.Close();
                }

                // Returns the customer that was found
                return customer;
            }

            // Converts a database record into a CustomerTable object
            private CustomerTable getCustomerFromReader(SqlDataReader reader)
            {
                // Creates a new customer object
                CustomerTable customer = new CustomerTable();

                customer.CustomerID = reader.GetInt32(0);
                customer.Forename = reader.GetString(1);
                customer.Surname = reader.GetString(2);
                customer.AddressLine1 = reader.GetString(3);
                customer.AddressLine2 = reader.IsDBNull(4) ? "" : reader.GetString(4);
                customer.Postcode = reader.IsDBNull(5) ? "" : reader.GetString(5);
                customer.TelNo = reader.GetString(6);
                customer.Email = reader.IsDBNull(7) ? "" : reader.GetString(7);

                // Returns the completed customer object
                return customer;
            }
        }
    
}
