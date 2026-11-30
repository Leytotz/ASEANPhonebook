
using System;
using System.Collections.Generic;
using System.Linq;

public class Phonebook
{
    // Stores student records in memory
    private readonly List<Student> students = new();

    // Prevents empty input
    private string ReadRequired(string message)
    {
        while (true)
        {
            Console.Write(message);
            string value = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("Input cannot be empty.");
        }
    }

    // Prevents duplicate student numbers
    private string ReadStudentNumber(Student? current = null)
    {
        while (true)
        {
            string number = ReadRequired(
                current == null
                ? "Enter student number: "
                : "Enter new student number: ");

            bool exists = students.Any(s =>
                s.StudentNumber == number && s != current);

            if (!exists)
                return number;

            Console.WriteLine("Student number already exists.");
        }
    }

    // Validates gender
    private string ReadGender()
    {
        while (true)
        {
            string gender = ReadRequired(
                "Enter gender (M for male, F for female): ")
                .ToUpper();

            if (gender == "M" || gender == "F")
                return gender;

            Console.WriteLine("Invalid gender. Enter M or F.");
        }
    }

    // Validates country code
    private string ReadCountryCode()
    {
        while (true)
        {
            string code = ReadRequired("Enter country code: ");

            if (Country.IsValidCode(code))
                return code;

            Console.WriteLine(
                "Invalid country code. Use 60, 62, 63, 65, or 66.");
        }
    }

    // Accepts numeric characters only
    private string ReadDigits(string message)
    {
        while (true)
        {
            string value = ReadRequired(message);

            if (value.All(c => c >= '0' && c <= '9'))
                return value;

            Console.WriteLine("Please enter numbers only.");
        }
    }

    // STORE TO ASEAN PHONEBOOK
    public void StoreEntry()
    {
        string answer;

        do
        {
            Console.WriteLine("\n=== STORE TO ASEAN PHONEBOOK ===");

            Student student = new Student();

            student.StudentNumber = ReadStudentNumber();
            student.Surname = ReadRequired("Enter surname: ");
            student.FirstName = ReadRequired("Enter first name: ");
            student.Occupation = ReadRequired("Enter occupation: ");
            student.Gender = ReadGender();
            student.CountryCode = ReadCountryCode();
            student.AreaCode = ReadDigits("Enter area code: ");
            student.PhoneNumber = ReadDigits("Enter number: ");

            students.Add(student);

            Console.WriteLine("\nEntry successfully stored!");

            do
            {
                answer = ReadRequired(
                    "Do you want to enter another entry [Y/N]? ")
                    .ToUpper();

                if (answer != "Y" && answer != "N")
                    Console.WriteLine("Please enter Y or N.");

            } while (answer != "Y" && answer != "N");

        } while (answer == "Y");
    }

    // EDIT ENTRY IN ASEAN PHONEBOOK
    public void EditEntry()
    {
        Console.WriteLine("\n=== EDIT ENTRY ===");

        string number = ReadRequired("Enter student number: ");

        Student? student = students.FirstOrDefault(
            s => s.StudentNumber == number);

        if (student == null)
        {
            Console.WriteLine(
                "Error: Student number does not exist.");
            return;
        }

        while (true)
        {
            Console.WriteLine(
                $"\nHere is the existing information about " +
                $"{student.StudentNumber}:");

            student.DisplayInformation();

            Console.WriteLine(
                "\nWhich information do you wish to change?");

            Console.WriteLine("[1] Student number");
            Console.WriteLine("[2] Surname");
            Console.WriteLine("[3] Gender");
            Console.WriteLine("[4] Occupation");
            Console.WriteLine("[5] Country code");
            Console.WriteLine("[6] Area code");
            Console.WriteLine("[7] Phone number");
            Console.WriteLine("[8] None - Go back to main menu");

            Console.Write("\nEnter choice: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    student.StudentNumber =
                        ReadStudentNumber(student);
                    break;

                case "2":
                    student.Surname =
                        ReadRequired("Enter new surname: ");
                    break;

                case "3":
                    student.Gender = ReadGender();
                    break;

                case "4":
                    student.Occupation =
                        ReadRequired("Enter new occupation: ");
                    break;

                case "5":
                    student.CountryCode = ReadCountryCode();
                    break;

                case "6":
                    student.AreaCode =
                        ReadDigits("Enter new area code: ");
                    break;

                case "7":
                    student.PhoneNumber =
                        ReadDigits("Enter new phone number: ");
                    break;

                case "8":
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    continue;
            }

            Console.WriteLine(
                "Information successfully updated!");
        }
    }

    // SEARCH ASEAN PHONEBOOK BY COUNTRY
    public void SearchByCountry()
    {
        Console.WriteLine("\n=== SEARCH BY COUNTRY ===");
        Console.WriteLine("From which country:");

        Console.WriteLine("[1] Philippines");
        Console.WriteLine("[2] Thailand");
        Console.WriteLine("[3] Singapore");
        Console.WriteLine("[4] Indonesia");
        Console.WriteLine("[5] Malaysia");
        Console.WriteLine("[6] ALL");
        Console.WriteLine("[0] No More");

        HashSet<string> selectedCountries = new();

        bool allCountries = false;
        int choiceNumber = 1;

        while (true)
        {
            Console.Write($"Enter choice {choiceNumber}: ");

            if (!int.TryParse(
                Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid choice.");
                continue;
            }

            if (choice == 0)
                break;

            if (choice == 6)
            {
                allCountries = true;
                break;
            }

            if (Country.Codes.ContainsKey(choice))
            {
                if (selectedCountries.Add(
                    Country.Codes[choice]))
                {
                    choiceNumber++;
                }
                else
                {
                    Console.WriteLine(
                        "Country already selected.");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }

        if (!allCountries && selectedCountries.Count == 0)
        {
            Console.WriteLine("No countries selected.");
            return;
        }

        // Filter and arrange students alphabetically
        List<Student> results = students
            .Where(s => allCountries ||
                selectedCountries.Contains(s.CountryCode))
            .OrderBy(s => s.Surname,
                StringComparer.OrdinalIgnoreCase)
            .ThenBy(s => s.FirstName,
                StringComparer.OrdinalIgnoreCase)
            .ToList();

        string countryNames = allCountries
            ? "all ASEAN countries"
            : string.Join(" and ",
                selectedCountries.Select(c => Country.Names[c]));

        Console.WriteLine(
            $"\nHere are the students from {countryNames}:\n");

        if (results.Count == 0)
        {
            Console.WriteLine("No student entries found.");
            return;
        }

        foreach (Student student in results)
        {
            student.DisplaySearchResult();
            Console.WriteLine();
        }
    }
}
