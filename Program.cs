
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a Phonebook object
        Phonebook phonebook = new Phonebook();

        // Display the main menu repeatedly
        while (true)
        {
            Console.WriteLine("\n======================================");
            Console.WriteLine("           ASEAN PHONEBOOK");
            Console.WriteLine("======================================");

            Console.WriteLine("[1] Store to ASEAN phonebook");
            Console.WriteLine("[2] Edit entry in ASEAN phonebook");
            Console.WriteLine("[3] Search ASEAN phonebook by country");
            Console.WriteLine("[4] Exit");

            Console.Write("\nEnter choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    phonebook.StoreEntry();
                    break;

                case "2":
                    phonebook.EditEntry();
                    break;

                case "3":
                    phonebook.SearchByCountry();
                    break;

                case "4":
                    Console.WriteLine(
                        "\nThank you for using ASEAN Phonebook!");
                    return;

                default:
                    Console.WriteLine(
                        "\nInvalid choice. Please try again.");
                    break;
            }
        }
    }
}
