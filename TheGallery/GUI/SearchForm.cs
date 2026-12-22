using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheGallery.DBAccess;
using TheGallery.Objects;

namespace TheGallery.GUI
{
    public partial class SearchForm : Form
    {
        public SearchForm()
        {
            InitializeComponent();

            Database db = new Database();

            if (db.connect())
            {
                MessageBox.Show("Database connected successfully!");
            }
            else
            {
                MessageBox.Show("Database connection failed!");
            }
        }
           private void TestDBBTN_Click(object sender, EventArgs e)
        {
            // Creates a database object
            Database db = new Database();

            // Creates an exhibition sales DBAccess object
            Exhibition_SalesTableDBAccess salesDB =
                new Exhibition_SalesTableDBAccess(db);

            // Searches for an exhibition sale using its ID
            Exhibition_SalesTable sale =
                salesDB.getExhibitionSalesByID(1);

            // Checks whether a matching record was found
            if (sale != null)
            {
                MessageBox.Show(
                    "Sales ID: " + sale.ExhibitionSalesID +
                    "\nSticker Colour: " + sale.StickerColour +
                    "\nDeposit Paid: " + sale.DepositPaid
                );
            }
            else
            {
                MessageBox.Show("Record not found.");
            }
        }
   

    }
}
