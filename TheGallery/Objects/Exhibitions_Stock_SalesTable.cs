using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class Exhibitions_Stock_SalesTable
    {
        private int _exhibitionStockID;
        private int _exhibitionID;
        private int _stockID;
        private int _quantity;

        public Exhibitions_Stock_SalesTable(int exhibitionStockID, int exhibitionID, int stockID, int quantity)
        {
            ExhibitionStockID = exhibitionStockID;
            ExhibitionID = exhibitionID;
            StockID = stockID;
            Quantity = quantity;
        }
        public Exhibitions_Stock_SalesTable()
        {

        }
        public int ExhibitionStockID
        {
            get { return _exhibitionStockID; }
            set { _exhibitionStockID = value; }

        }
        public int ExhibitionID
        {
            get { return _exhibitionID; }
            set { _exhibitionID = value; }
        }
        public int StockID
        {
            get { return _stockID; }
            set { _stockID = value; }
        }
        public int Quantity
        {
            get { return _quantity; }
            set { _quantity = value; }
        }


    }
}
