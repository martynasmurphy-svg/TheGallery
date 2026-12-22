using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TheGallery.Objects
{
    public class CustomerTable
    {
        private int _customerID;
        private string _forename;
        private string _surname;
        private string _addressLine1;
        private string _addressLine2;
        private string _postcode;
        private string _telNo;
        private string _email;

        public CustomerTable(int customerID, string forename, string surname, string addressLine1, string addressLine2, string postcode, string telNo, string email)
        {
            CustomerID = customerID;
            Forename = forename;
            Surname = surname;
            AddressLine1 = addressLine1;
            AddressLine2 = addressLine2;
            Postcode = postcode;
            TelNo = telNo;
            Email = email;
            
        }
        public CustomerTable()
        {

        }

        public int CustomerID
        {
            get { return _customerID; }
            set { _customerID = value; }
        }
        public string Forename
        {
            get { return _forename; }
            set { _forename = value; }
        }
        public string Surname
        {
            get { return _surname; }
            set { _surname = value; }
        }
        public string AddressLine1
        {
            get {return _addressLine1;}
            set { _addressLine1 = value; }
        }
        public string AddressLine2
        {
            get { return _addressLine2;}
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
