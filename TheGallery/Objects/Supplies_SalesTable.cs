using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class Supplies_SalesTable
    {
        private int _suppliesSalesID;
        private int _customerID;
        private int _staffID;
        private DateTime _dateOfSale;
        private bool _itemPaid;

        public Supplies_SalesTable(int suppliesSalesID, int customerID, int staffID, DateTime dateOfSale, bool itemPaid)
        {
            SuppliesSalesID = suppliesSalesID;
            CustomerID = customerID;
            StaffID = staffID;
            DateOfSale = dateOfSale;
            ItemPaid = itemPaid;
        }
        public int SuppliesSalesID
        {
            get { return _suppliesSalesID; }
            set { _suppliesSalesID = value; }
        }
        public int CustomerID
        {
            get { return _customerID; }
            set { _customerID = value; }
        }
        public int StaffID
        {
            get { return _staffID; }
            set { _staffID = value; }
        }
        public DateTime DateOfSale
        {
            get { return _dateOfSale; }
            set { _dateOfSale = value; }
        }
        public bool ItemPaid
        {
            get { return _itemPaid; }
            set { _itemPaid = value; }
        }

    }
}
