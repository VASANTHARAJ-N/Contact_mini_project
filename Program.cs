using System;
using System.Collections.Generic;

class Program
{
    static List<Contact> contacts = new List<Contact>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== Contact Management System =====");
            Console.WriteLine("1. Add Contact");
            Console.WriteLine("2. View Contacts");
            Console.WriteLine("3. Search Contact");
            Console.WriteLine("4. Update Contact");
            Console.WriteLine("5. Delete Contact");
            Console.WriteLine("6. Exit");

            Console.Write("Enter Choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddContact();
                    break;

                case 2:
                    ViewContacts();
                    break;

                case 3:
                    SearchContact();
                    break;

                case 4:
                    UpdateContact();
                    break;

                case 5:
                    DeleteContact();
                    break;

                case 6:
                    Console.WriteLine("Thank You!");
                    return;

                default:
                    Console.WriteLine("Invalid Choice.");
                    break;
            }
        }
    }

    static void AddContact()
    {
        Contact c = new Contact();

        Console.Write("Enter Id: ");
        c.Id = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        c.Name = Console.ReadLine();

        Console.Write("Enter Phone: ");
        c.Phone = Console.ReadLine();

        Console.Write("Enter Email: ");
        c.Email = Console.ReadLine();

        contacts.Add(c);
        Console.WriteLine("Contact Added Successfully.");
    }

    static void ViewContacts()
    {
        if (contacts.Count == 0)
        {
            Console.WriteLine("No Contacts Available.");
            return;
        }

        foreach (Contact c in contacts)
        {
            Console.WriteLine("--------------------");
            Console.WriteLine("Id    : " + c.Id);
            Console.WriteLine("Name  : " + c.Name);
            Console.WriteLine("Phone : " + c.Phone);
            Console.WriteLine("Email : " + c.Email);
        }
    }

    static void SearchContact()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        foreach (Contact c in contacts)
        {
            if (c.Id == id)
            {
                Console.WriteLine("Contact Found");
                Console.WriteLine("Name  : " + c.Name);
                Console.WriteLine("Phone : " + c.Phone);
                Console.WriteLine("Email : " + c.Email);
                return;
            }
        }

        Console.WriteLine("Contact Not Found.");
    }

    static void UpdateContact()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        foreach (Contact c in contacts)
        {
            if (c.Id == id)
            {
                Console.Write("Enter New Name: ");
                c.Name = Console.ReadLine();

                Console.Write("Enter New Phone: ");
                c.Phone = Console.ReadLine();

                Console.Write("Enter New Email: ");
                c.Email = Console.ReadLine();

                Console.WriteLine("Contact Updated Successfully.");
                return;
            }
        }

        Console.WriteLine("Contact Not Found.");
    }

    static void DeleteContact()
    {
        Console.Write("Enter Id: ");
        int id = int.Parse(Console.ReadLine());

        for (int i = 0; i < contacts.Count; i++)
        {
            if (contacts[i].Id == id)
            {
                contacts.RemoveAt(i);
                Console.WriteLine("Contact Deleted Successfully.");
                return;
            }
        }

        Console.WriteLine("Contact Not Found.");
    }
}