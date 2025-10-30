//using System;
//using System.Collections.Generic;
//using System.Linq;

//public class Contact
//{
//    public string Name;
//    public string PhoneNumber;

//    public Contact(string name, string phoneNumber)
//    {
//        Name = name;
//        PhoneNumber = phoneNumber;
//    }
//}

//public class ContactManager
//{
//    List<Contact> contacts = new List<Contact>();

//    public void AddContact(string name, string number)
//    {
//        contacts.Add(new Contact(name, number));
//        Console.WriteLine("Added: " + name);
//    }

//    public void RemoveContact(string name)
//    {
//        Contact toRemove = null;
//        foreach (var contact in contacts)
//        {
//            if (contact.Name == name)
//            {
//                toRemove = contact;
//                break;
//            }
//        }

//        if (toRemove != null)
//        {
//            contacts.Remove(toRemove);
//            Console.WriteLine("Removed: " + name);
//        }
//        else
//        {
//            Console.WriteLine("Contact not found: " + name);
//        }
//    }

//    public void SearchByName(string name)
//    {
//        var foundContacts = contacts.Where(c => c.Name.Contains(name)).ToList();

//        if (foundContacts.Count == 0)
//        {
//            Console.WriteLine("No contact found with name: " + name);
//        }
//        else
//        {
//            Console.WriteLine("Search Results:");
//            foreach (var c in foundContacts)
//            {
//                Console.WriteLine("Name: " + c.Name + ", Phone: " + c.PhoneNumber);
//            }
//        }
//    }

//    public void DisplayAllContacts()
//    {
//        Console.WriteLine("All Contacts:");
//        foreach (var c in contacts)
//        {
//            Console.WriteLine("Name: " + c.Name + ", Phone: " + c.PhoneNumber);
//        }
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        ContactManager manager = new ContactManager();

//        manager.AddContact("Ayush", "9847841363");
//        manager.AddContact("Sita", "9818041363");
//        manager.AddContact("Ramesh", "98364739");
//        manager.AddContact("Ayush Raj", "9801234567");

//        Console.WriteLine();
//        manager.DisplayAllContacts();

//        Console.WriteLine();
//        manager.SearchByName("Ayush");

//        Console.WriteLine();
//        manager.RemoveContact("Sita");

//        Console.WriteLine();
//        manager.DisplayAllContacts();
//    }
//}



using System;
using System.Xml.Linq;

namespace ListManager
{


    public class Contact
    {
        public long Number { get; set; }
        private string _name = string.Empty;
        public string Name
        {
            get
            {
                return this._name;


            }

            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    throw new InvalidOperationException("not null");
                }
                else
                {
                    this._name = value;
                }
            }


        }
        //default constructor
        public Contact()
        {

        }
        //parameterized constructor
        //public Contact(long number, string name)
        //{
        //    this.Name = name;
        //    this.Number = number;
        //}


    }


    public class ContactManager
    {
        List<Contact> contacts = new List<Contact>();

        public void AddContact(Contact contact)
        {
            contacts.Add(contact);
            Console.WriteLine($"Contact{contact.Name} Added Successfully");
        }

        public void RemoveContact(Contact contact)
        {
            if (contacts.Contains(contact))
            {
                Console.WriteLine($"Removing contact{contact.Name}");
                contacts.Remove(contact);
            }


        }

        public void SearchByName(string name)
        {

            Contact? search = contacts.FirstOrDefault(c => c.Name == name);
            if (search != null)
            {
                Console.WriteLine($"Contact found\nName:{search.Name}\nNumber:{search.Number}");



            }
        }

        public void DisplayAll()
        {
            foreach (Contact contact in contacts)
            {

                Console.WriteLine($"{contact.Name}\n{contact.Number}");

            }
        }

    }


        internal class Program
        {

            static void Main()
            {
                ContactManager manager = new ContactManager();
                Contact[] objects = { new Contact { Name = "A", Number = 232323 }, new Contact { Name = "B", Number = 232323 }, new Contact { Name = "C", Number = 232323 } };
            manager.DisplayAll();


                foreach (Contact o in objects)
                {
                    manager.AddContact(o);

                }

                manager.RemoveContact(objects[1]);
            manager.DisplayAll();
                manager.SearchByName("C");



            }


        }

    }


























































