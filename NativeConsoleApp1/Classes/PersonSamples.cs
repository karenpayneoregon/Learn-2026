using NativeConsoleApp1.Models;
using NativeConsoleApp1.Validators;
using System;
using System.Collections.Generic;
using System.Text;
using SpectreConsoleInputsLibrary;

namespace NativeConsoleApp1.Classes
{
    internal class PersonSamples
    {
        public static PersonValidator Run()
        {
            var person = new Person3();
            
            string firstName = Prompts.GetFirstName(false);
            string lastName = Prompts.GetLastName(false);
            DateOnly? birthDate = Prompts.GetDateOnly();
            var validator = new PersonValidator();
            
            return validator;
        }
    }
}
