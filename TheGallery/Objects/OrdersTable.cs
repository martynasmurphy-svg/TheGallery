using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class OrdersTable
    {
        private int _orderID;
        private int _stockID;
        private int _staffID;
        private string _stockType;
        private int _quantityOrdered;
        private DateTime _dateOrderSent;
        private DateTime _dateOrderDelivered;
        private bool _invoicePaid;

        public OrdersTable(int orderID, int stockID, int staffID, string stockType, int quantityOrdered, DateTime dateOrderSent, DateTime dateOrderDelivered, bool invoicePaid)
        {
            OrderID = orderID;
            StockID = stockID;
            StaffID = staffID;
            StockType = stockType;
            QuantityOrdered = quantityOrdered;
            DateOrderSent = dateOrderSent;
            DateOrderDelivered = dateOrderDelivered;
            InvoicePaid = invoicePaid;
        }
        public int OrderID
        {
            get { return _orderID; }
            set { _orderID = value; }          
        }
        public int StockID
        {
            get { return _stockID; }
            set { _stockID = value; }
        }
        public int StaffID
        {
            get { return _staffID; }
            set { _staffID = value; }
        }
        public string StockType
        {
            get { return _stockType; }
            set { _stockType = value; }
        }
        public int QuantityOrdered
        {
            get { return _quantityOrdered; }
            set { _quantityOrdered = value; }
        }
        public DateTime DateOrderSent
        {
            get { return _dateOrderSent; }
            set { _dateOrderSent = value; }
        }
        public DateTime DateOrderDelivered
        {
            get { return _dateOrderDelivered; }
            set { _dateOrderDelivered = value; }
        }
        public bool InvoicePaid
        {
            get { return _invoicePaid; }
            set { _invoicePaid = value; }
        }

    }
}
