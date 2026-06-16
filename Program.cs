using System;
using System.Collections.Generic;

namespace ContactBook
{
    // A Contact is our own custom TYPE. It bundles related data (name + phone) together.
    class Contact
    {
        // Properties: the data each Contact object holds.
        public string Name { get; set; }
        public string Phone { get; set; }

        // Constructor: runs when we create a new Contact, setting its starting values.
        public Contact(string name, string phone)
        {
            Name = name;
            Phone = phone;
        }
    }

    // Project 6 — Contact Book
    // Goal: define a CLASS (with properties + a constructor), create OBJECTS from it,
    //       and store those objects in a List.
    class Program
    {
        static void Main()
        {
            List<Contact> contacts = new List<Contact>();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("=== Contact Book ===");
                Console.WriteLine("1) Add contact");
                Console.WriteLine("2) Show all");
                Console.WriteLine("3) Search by name");
                Console.WriteLine("4) Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine() ?? "";

                if (choice == "1")
                {
                    Console.Write("Name: ");
                    string name = Console.ReadLine() ?? "";
                    Console.Write("Phone: ");
                    string phone = Console.ReadLine() ?? "";
                    contacts.Add(new Contact(name, phone)); // create an object, store it
                    Console.WriteLine("Saved.");
                }
                else if (choice == "2")
                {
                    if (contacts.Count == 0) Console.WriteLine("No contacts.");
                    foreach (Contact c in contacts)
                        Console.WriteLine($"- {c.Name}: {c.Phone}");
                }
                else if (choice == "3")
                {
                    Console.Write("Name to find: ");
                    string query = Console.ReadLine() ?? "";
                    bool found = false;
                    foreach (Contact c in contacts)
                    {
                        // Case-insensitive compare so "berke" matches "Berke".
                        if (c.Name.Equals(query, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine($"Found: {c.Name} - {c.Phone}");
                            found = true;
                        }
                    }
                    if (!found) Console.WriteLine("Not found.");
                }
                else if (choice == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Unknown option.");
                }
            }
        }
    }
}
