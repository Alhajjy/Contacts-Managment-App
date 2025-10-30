using System;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using DataAccessLayer_ContactsConsoleApp;


namespace BusinessLayer_ContactsConsoleApp
{
    public class clsContact
    {
        public enum eMode { AddNew = 0, Update = 1 }
        public static eMode Mode = eMode.AddNew;

        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ImagePath { get; set; }
        public int CountryID { get; set; }

        // Nested Class for Countries:
        public class clsCountry
        {
            public int ID { get; set; }
            public string CountryName { get; set; }
            public string Code { get; set; }
            public string PhoneCode { get; set; }

            public clsCountry()
            {
                ID = -1;
                CountryName = "";
                Code = "";
                PhoneCode = "";
            }
            private clsCountry(int ID, string CountryName, string Code, string PhoneCode)
            {
                this.ID = ID;
                this.CountryName = CountryName;
                this.Code = Code;
                this.PhoneCode = PhoneCode;
            }
            public static clsCountry FindCountryByID(int ID)
            {
                string CountryName = "", Code = "", PhoneCode = "";
                if (clsContactDataAccess.FindCountryByID(ID, ref CountryName, ref Code, ref PhoneCode))
                {
                    return new clsCountry(ID, CountryName, Code, PhoneCode);
                }
                return null;
            }

            public static bool IsCountryExists(int ID)
            {
                return clsContactDataAccess.IsCountryExists(ID);
            }
        }

        public clsContact()
        {
            ID = -1;
            FirstName = "";
            LastName = "";
            Email = "";
            Phone = "";
            Address = "";
            DateOfBirth = DateTime.Now;
            CountryID = -1;
            ImagePath = "";
            Mode = eMode.AddNew;
        }

        private clsContact(int ID, string FirstName, string LastName,
            string Email, string Phone, string Address,
            DateTime DateOfBirth, int CountryID, string ImagePath)
        {
            this.ID = ID;
            this.FirstName = FirstName;
            this.LastName = LastName;
            this.Email = Email;
            this.Phone = Phone;
            this.Address = Address;
            this.DateOfBirth = DateOfBirth;
            this.CountryID = CountryID;
            this.ImagePath = ImagePath;
            Mode = eMode.Update;
        }

        public static clsContact Find(int ID)
        {
            string FirstName = "", LastName = "", Email = "", Phone = "", Address = "", ImagePath = "";
            DateTime DateOfBirth = DateTime.Now;
            int CountryID = -1;

            if (clsContactDataAccess.GetContactInfoByID(ID, ref FirstName, ref LastName,
                ref Email, ref Phone, ref Address, ref DateOfBirth, ref CountryID, ref ImagePath))
            {
                return new clsContact(ID, FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewContact()
        {

            this.ID = clsContactDataAccess.AddNewContact(this.FirstName, this.LastName, this.Email, this.Phone, this.Address,
            this.DateOfBirth, this.CountryID, this.ImagePath);

            return (this.ID != -1);
        }

        private bool _UpdateContact()
        {
            return clsContactDataAccess.UpdateContact(ID, FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath);
        }

        public static bool DeleteContact(int ID)
        {
            return clsContactDataAccess.DeleteContactByID(ID);
        }

        public static DataTable GetAllContacts()
        {
            return clsContactDataAccess.GetAllContacts();
        }

        public static bool IsExist(int ID)
        {
            return clsContactDataAccess.IsContactExist(ID);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case eMode.AddNew:
                    if (_AddNewContact())
                    {
                        Mode = eMode.Update;
                        return true;
                    }
                    else
                        return false;
                case eMode.Update:
                    if (_UpdateContact())
                        return true;
                    else
                        return false;
                        default:
                    return false;
            }
        }
    }
}
