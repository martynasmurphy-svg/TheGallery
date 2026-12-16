using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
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
    }
}
