using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<(string Name, string Phone)> contacts = new List<(string, string)>();
        bool running = true;

        Console.WriteLine("Welcome to Simple Contact Book!");

        while (running)
        {
            Console.WriteLine("\n--- Main Menu ---");
            Console.WriteLine("1. Add a New Contact");
            Console.WriteLine("2. View All Contacts");
            Console.WriteLine("3. Search Contact");
            Console.WriteLine("4. Delete Contact");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option (1-5): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("\nEnter contact name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter phone number: ");
                    string phone = Console.ReadLine();

                    contacts.Add((name, phone));
                    Console.WriteLine($"Contact '{name}' added successfully!");
                    break;

                case "2":
                    Console.WriteLine("\n--- Contact List ---");
                    if (contacts.Count == 0)
                    {
                        Console.WriteLine("No contacts yet. Try adding one!");
                    }
                    else
                    {
                        int i = 1;
                        foreach (var contact in contacts)
                        {
                            Console.WriteLine($"{i}. {contact.Name} - {contact.Phone}");
                            i++;
                        }
                    }
                    break;

                case "3":
                    Console.WriteLine("\n--- Search Contact ---");
                    if (contacts.Count == 0)
                    {
                        Console.WriteLine("No contacts available to search.");
                    }
                    else
                    {
                        Console.Write("Enter name to search: ");
                        string searchName = Console.ReadLine().ToLower();

                        var results = contacts.FindAll(c => c.Name.ToLower().Contains(searchName));

                        if (results.Count == 0)
                        {
                            Console.WriteLine("No matching contacts found.");
                        }
                        else
                        {
                            Console.WriteLine("Search Results:");
                            foreach (var contact in results)
                            {
                                Console.WriteLine($"{contact.Name} - {contact.Phone}");
                            }
                        }
                    }
                    break;

                case "4":
                    DeleteContact(contacts);
                    break;

                case "5":
                    Console.WriteLine("\nThank you for using Contact Book!");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        }
    }

    static void DeleteContact(List<(string Name, string Phone)> contacts)
    {
        Console.WriteLine("\n--- Delete Contact ---");

        if (contacts.Count == 0)
        {
            Console.WriteLine("No contacts available to delete.");
            return;
        }

        // Display all contacts with numbers
        Console.WriteLine("Current Contacts:");
        for (int i = 0; i < contacts.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {contacts[i].Name} - {contacts[i].Phone}");
        }

        Console.Write("\nEnter the number of the contact you want to delete: ");
        if (int.TryParse(Console.ReadLine(), out int contactNumber) && contactNumber >= 1 && contactNumber <= contacts.Count)
        {
            int index = contactNumber - 1;
            var contactToDelete = contacts[index];

            Console.Write($"Are you sure you want to delete '{contactToDelete.Name} - {contactToDelete.Phone}'? (y/n): ");
            string confirmation = Console.ReadLine().ToLower();

            if (confirmation == "y" || confirmation == "yes")
            {
                contacts.RemoveAt(index);
                Console.WriteLine($"Contact '{contactToDelete.Name}' deleted successfully!");
            }
            else
            {
                Console.WriteLine("Delete operation cancelled.");
            }
        }
        else
        {
            Console.WriteLine("Invalid contact number. Please try again.");
        }
    }
}