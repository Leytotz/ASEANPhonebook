
using System.Collections.Generic;

public class Country
{
    // Country selection and corresponding codes
    public static readonly Dictionary<int, string> Codes = new()
    {
        { 1, "63" },
        { 2, "66" },
        { 3, "65" },
        { 4, "62" },
        { 5, "60" }
    };

    // Country codes and country names
    public static readonly Dictionary<string, string> Names = new()
    {
        { "63", "Philippines" },
        { "66", "Thailand" },
        { "65", "Singapore" },
        { "62", "Indonesia" },
        { "60", "Malaysia" }
    };

    // Checks if the country code is valid
    public static bool IsValidCode(string code)
    {
        return Names.ContainsKey(code);
    }
}
