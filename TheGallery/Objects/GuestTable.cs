using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class GuestTable
    {
        private int _guestID;
        private string _firstName;
        private string _surname;
        private string _addressLine1;
        private string _addressLine2;
        private string _postcode;
        private string _telNo;
        private string _email;

        public GuestTable(int guestID, string firstName, string surname, string addressLine1, string addressLine2, string postcode, string telNo, string email)
        {
            GuestID = guestID;
            FirstName = firstName;
            Surname = surname;
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            Postcode = postcode;
            TelNo = telNo;
            Email = email;
        }
        public int GuestID
        {
            get { return _guestID; }
            set { _guestID = value; }
        }
        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }         
        }
        public string Surname
        {
            get { return _surname; }
            set { _surname = value; }
        }
        public string AddressLine1
        {
            get { return _addressLine1; }
            set { _addressLine1 = value; }
        }
        public string AddressLine2
        {
            get { return _addressLine2; }
            set { _addressLine2 = value; }
        }
        public string Postcode
        {
            get { return _postcode; }
            set { _postcode = value; }
        }
        public string TelNo
        {
            get { return _telNo; }
            set { _telNo = value; }
        }
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }
    }
}
