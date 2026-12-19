using System;
using System.Collections.Generic;
using System.Text;

namespace NativeConsoleApp1.Models;

using System.ComponentModel.DataAnnotations;

public class Contact
{
    [Required]
    public int Id { get; set; }

    [Required]
    public string FirstName { get; set; } = null!;

    [Required]
    public string LastName { get; set; } = null!;

    [Required]
    public string Phone { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    public DateTime BirthDate { get; set; }
}