
using System;

public class Student
{
    // Student information
    public string StudentNumber { get; set; } = "";
    public string Surname { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string Occupation { get; set; } = "";
    public string Gender { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public string AreaCode { get; set; } = "";
    public string PhoneNumber { get; set; } = "";

    // Determines the correct pronoun
    public string GetPronoun()
    {
        return Gender == "M" ? "His" : "Her";
    }

    // Combines the complete phone number
    public string GetFullNumber()
    {
        return $"{CountryCode}-{AreaCode}-{PhoneNumber}";
    }

    // Displays information when editing
    public void DisplayInformation()
    {
        Console.WriteLine(
            $"{FirstName} {Surname} is a {Occupation}. " +
            $"{GetPronoun()} number is {GetFullNumber()}");
    }

    // Displays information when searching
    public void DisplaySearchResult()
    {
        Console.WriteLine(
            $"{Surname}, {FirstName}, with student number " +
            $"{StudentNumber}, is a {Occupation}. " +
            $"{GetPronoun()} phone number is {GetFullNumber()}");
    }
}
