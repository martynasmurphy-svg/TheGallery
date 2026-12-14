using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class Guest_ExhibitionsTable
    {
        private int _guestExhibitionsID;
        private int _guestID;
        private int _exhibitionsID;

        public Guest_ExhibitionsTable(int guestExhibitionsID, int guestID, int exhibitionsID)
        {
            GuestExhibitionsID = guestExhibitionsID;
            GuestID = guestID;
            ExhibitionsID = exhibitionsID;
        }
        public int GuestExhibitionsID
        {
            get { return _guestExhibitionsID; }
            set { _guestExhibitionsID = value; }
        }
        public int ExhibitionsID
        {
            get { return _exhibitionsID; }
            set { _exhibitionsID = value; }
        }
        public int GuestID
        {
            get { return _guestID; }
            set { _guestID = value; }
        }

    }
}
