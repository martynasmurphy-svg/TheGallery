using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class Supplies_Stock_SalesTable
    {
        private int _suppliesStockSalesID;
        private int _stockID;
        private int _suppliesSalesID;
        private int _quantity;

        public Supplies_Stock_SalesTable(int suppliesStockSalesID, int stockID, int suppliesSalesID, int quantity)
        {
            SuppliesStockSalesID = suppliesStockSalesID;
            StockID = stockID;
            SuppliesSalesID = suppliesSalesID;
            Quantity = quantity;
        }
        public int SuppliesStockSalesID
        {
            get { return _suppliesStockSalesID; }
            set { _suppliesStockSalesID = value; }
        }
        public int StockID
        {
            get { return _stockID; }
            set { _stockID = value; }
        }
        public int SuppliesSalesID
        {
            get { return _suppliesSalesID; }
            set { _suppliesSalesID = value; }
        }
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }
    }
}
