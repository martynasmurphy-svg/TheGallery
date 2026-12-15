using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class StockTable
    {
        private int _stockID;
        private string _stockName;
        private string _stockType;
        private int _quantityInStore;
        private double _price;
        private bool _storedInStore;

        public StockTable(int stockID, string stockName, string stockType, int quantityInStore, double price, bool storedInStore)
        {
            StockID = stockID;
            StockName = stockName;
            StockType = stockType;
            QuantityInStore = quantityInStore;
            Price = price;
            StoredInStore = storedInStore;
        }
        public int StockID
        {
            get { return _stockID; }
            set { _stockID = value; }
        }
        public string StockName
        {
            get { return _stockName; }
            set { _stockName = value; }
        }
        public string StockType
        {
            get { return _stockType; }
            set { _stockType = value; }
        }
        public int QuantityInStore
        {
            get { return _quantityInStore; }
            set { _quantityInStore = value; }
        }
        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }
        public bool StoredInStore
        {
            get { return _storedInStore; }
            set { _storedInStore = value; }
        }

    }
}
