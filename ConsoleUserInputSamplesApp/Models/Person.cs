using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleUserInputSamplesApp.Models;

public class Person
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public Gender Gender { get; set; }
    public string FullName => $"{FirstName} {LastName}";
    public DateOnly? BirthDate { get; set; }
}