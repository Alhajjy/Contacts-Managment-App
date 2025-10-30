using System;
using System.Data;
using System.Text;
using BusinessLayer_ContactsConsoleApp;

namespace PresentationLayer_ContactsConsoleApp
{
    internal class Presentation
    {

        static void testFindContact(int ID)
        {
            clsContact contact = clsContact.Find(ID);
            if (contact != null)
            {
                Console.WriteLine("FirstName   => " + contact.FirstName);
                Console.WriteLine("LastName    => " + contact.LastName);
                Console.WriteLine("Email       => " + contact.Email);
                Console.WriteLine("Phone       => " + contact.Phone);
                Console.WriteLine("Address     => " + contact.Address);
                Console.WriteLine("DateOfBirth => " + contact.DateOfBirth);
                Console.WriteLine("CountryID   => " + contact.CountryID);
                Console.WriteLine("ImagePath   => " + contact.ImagePath);
            }
            else
            {
                Console.WriteLine($"Contact with ID: {ID} Not found!");
            }
        }

        static void testAddNewContact()
        {
            clsContact contact1 = new clsContact();

            contact1.FirstName = "Rami";
            contact1.LastName = "Hamed";
            contact1.Email = "Rami@gmail.com";
            contact1.Phone = "09534678909";
            contact1.Address = "123 street";
            contact1.DateOfBirth = new DateTime(1990, 4, 20, 2, 30, 0);
            contact1.CountryID = 3;
            contact1.ImagePath = "";
            if (contact1.Save())
            {
                Console.WriteLine($"New contact added successfully with id: {contact1.ID}");
            }
        }

        static void testUpdateContact(int ID)
        {
            clsContact contact1 = clsContact.Find(ID);

            if (contact1 != null)
            {
                contact1.FirstName = "Samih";
                contact1.LastName = "Hamed";
                contact1.Email = "Rami@gmail.com";
                contact1.Phone = "09534678909";
                contact1.Address = "123 street";
                contact1.DateOfBirth = new DateTime(1990, 4, 20, 2, 30, 0);
                contact1.CountryID = 3;
                contact1.ImagePath = "c://c/g/asd";
                if (contact1.Save())
                {
                    Console.WriteLine($"contact Updated successfully");
                }
                else
                {
                    Console.WriteLine($"couldn`t update!");
                }
            }
            else
            {
                Console.WriteLine($"contact Not Found!");
            }
        }

        static void ListContacts()
        {
            DataTable dataTable = clsContact.GetAllContacts();

            Console.WriteLine("Contacts Data:");

            foreach (DataRow row in dataTable.Rows)
            {
                Console.WriteLine($"{row["ContactID"]}: {row["FirstName"]} {row["LastName"]}");
            }
        }

        static void testIsContactExist(int ID)
        {
            if (clsContact.IsExist(ID))
            {
                Console.WriteLine("Yes, Contact Exists");
            }
            else
            {
                Console.WriteLine("No, Contact Does Not Exists");
            }
        }

        static void testDeleteContact(int ID)
        {
            if (clsContact.DeleteContact(ID))
            {
                Console.WriteLine($"contact Deleted successfully");
            }
            else
            {
                Console.WriteLine($"couldn`t Delete!");
            }
        }

        static void testFindCountryByID(int ID)
        {
            clsContact.clsCountry country = clsContact.clsCountry.FindCountryByID(ID);
            if (country != null)
            {
                Console.WriteLine($"country Info:");
                Console.WriteLine($"ID:           {country.ID}");
                Console.WriteLine($"CountryName:  {country.CountryName}");
                Console.WriteLine($"Code:         {country.Code}");
                Console.WriteLine($"PhoneCode:    {country.PhoneCode}");
            }
            else
            {
                Console.WriteLine("Country is Null!");
            }
        }

        static void testISCountryExists(int ID)
        {
            if (clsContact.clsCountry.IsCountryExists(ID))
            {
                Console.WriteLine("Yes, Country is Exists..");
            }
            else
            {
                Console.WriteLine("No, Country does not Exists..");
            }
        }

        static void Main(string[] args)
        {
            // =====================================
            //      Test By Comment & Uncomment
            // =====================================

            //testFindContact(10);
            //testAddNewContact();
            //testUpdateContact(13);
            //testDeleteContact(10);
            //ListContacts();
            //testIsContactExist(13);
            //testFindCountryByID(5);
            //testISCountryExists(11);

            Console.ReadKey();
        }
    }
}