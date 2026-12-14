using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class ExhibitionsTable
    {
        private int _exhibitionsID;
        private string _exhibitionsName;
        private DateTime _exhibitionDate;
        private string _venue;
        private bool _guestListSent;
        private bool _eventMarketed;

        public ExhibitionsTable(int exhibitionsID,string exhibitionsName, DateTime exhibitionDate, string venue, bool guestListSent, bool eventMarketed)
        {
            ExhibitionsID = exhibitionsID;
            ExhibitionsName = exhibitionsName;
            ExhibitionDate = exhibitionDate;
            Venue = venue;
            GuestListSent = guestListSent;
            EventMarketed = eventMarketed;
            
        }
        public int ExhibitionsID
        {
            get { return _exhibitionsID; }
            set { _exhibitionsID = value; }
        }
        public string ExhibitionsName
        {
            get { return _exhibitionsName; }
            set { _exhibitionsName = value; }

        }
        public DateTime ExhibitionDate
        {
            get { return _exhibitionDate; }
            set { _exhibitionDate = value; }
        }
        public string Venue
        {
            get { return _venue; }
            set { _venue = value; }
        }
        public bool GuestListSent
        {
            get { return _guestListSent; }
            set { _guestListSent = value; }
        }
        public bool EventMarketed
        {
            get { return _eventMarketed; }
            set { _eventMarketed = value; }
        }

            
    }
}
