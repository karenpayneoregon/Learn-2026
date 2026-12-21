using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;
using BasicValidationClassLibrary.Classes;

namespace BasicValidationClassLibrary.Models;

/// <summary>
/// Represents a person with properties for identification, name, and birthdate.
/// </summary>
/// <remarks>
/// This class includes functionality to automatically capitalize the first letter of the first and last names.
/// </remarks>
public class Person 
{
    [NotMapped]
    public int Identifier { get; set; }
    public string FirstName
    {
        get;
        set => field = value.CapitalizeFirstLetter()!;
    }
    public string LastName
    {
        get;
        set => field = value.CapitalizeFirstLetter()!;
    }

    public DateOnly BirthDate { get; set; }
    
}