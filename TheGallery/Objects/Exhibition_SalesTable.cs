using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class Exhibition_SalesTable
    {
        private int _exhibitionSalesID;
        private int _exhibitionStockID;
        private int _guestExhibitionsID;
        private string _stickerColour;
        private bool _depositPaid;
        private bool _paidInFull;
        private bool _deliveryRequired;

        public Exhibition_SalesTable(int exhibitionSalesID, int exhibitionStockID,int guestExhibitionsID, string stickerColour, bool depositPaid, bool paidInFull, bool deliveryRequired)
        {
            ExhibitionSalesID = exhibitionSalesID;
            ExhibitionStockID = exhibitionStockID;
            GuestExhibitionsID = guestExhibitionsID;
            StickerColour = stickerColour;
            DepositPaid = depositPaid;
            PaidInFull = paidInFull;
            DeliveryRequired = deliveryRequired;
        }
        public Exhibition_SalesTable()
        {

        }

        public int ExhibitionSalesID
        {
            get { return _exhibitionSalesID; }
            set { _exhibitionSalesID = value; }
        }
        public int ExhibitionStockID
        {
            get { return _exhibitionStockID; }
            set { _exhibitionStockID = value; }
        }
        public int GuestExhibitionsID
        {
            get { return _guestExhibitionsID; }
            set { _guestExhibitionsID = value; }
        }
        public string StickerColour
        {
            get { return _stickerColour; }
            set { _stickerColour = value; }
        }
        public bool DepositPaid
        {
            get { return _depositPaid; }
            set { _depositPaid = value; }
        }
        public bool PaidInFull
        {
            get { return _paidInFull; }
            set { _paidInFull = value; }
        }
        public bool DeliveryRequired
        {
            get { return _deliveryRequired; }
            set { _deliveryRequired = value; }
        }

    }
}
