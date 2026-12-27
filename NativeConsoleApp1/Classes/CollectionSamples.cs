using NativeConsoleApp1.Models;
using SpectreConsoleHelperLibrary;

namespace NativeConsoleApp1.Classes;

internal class CollectionSamples
{
    /// <summary>
    /// Demonstrates the use of a key-based equality comparer
    /// to identify people with unique birthdates.
    /// </summary>
    /// <remarks>
    /// People with the same birthdate are considered equal,
    /// regardless of their first or last name.
    /// </remarks>
    public static void EqualityComparerByBirthDateDemo()
    {
        SpectreConsoleHelpers.PrintPink();

        // Create an equality comparer based on BirthDate
        var byBirthDate = EqualityComparer<Person3>
            .Create(person => person!.BirthDate);

        HashSet<Person3> people =
        [
            with(byBirthDate),
            new()
            {
                FirstName = "Karen",
                LastName = "Smith",
                BirthDate = new DateOnly(1980, 5, 15)
            },
            new()
            {
                FirstName = "Bob",
                LastName = "Jones",
                BirthDate = new DateOnly(1990, 8, 20)
            },
            new()
            {
                FirstName = "Mary",
                LastName = "Wilson",
                BirthDate = new DateOnly(1980, 5, 15)
            } // Duplicate by BirthDate — not added
        ];

        Console.WriteLine($"Unique birth dates: {people.Count}");

        foreach (Person3 person in people)
        {
            Console.WriteLine(
                $"{person.FirstName,-10} " +
                $"{person.LastName,-10} " +
                $"{person.BirthDate:MM/dd/yyyy}");
        }
    }
    /// <summary>
    /// Demonstrates the use of a key-based equality comparer to identify and group tuples by their name.
    /// </summary>
    /// <remarks>
    /// This method creates an equality comparer using <see cref="EqualityComparer{T}.Create(Func{T, TKey})"/> 
    /// to compare tuples based on their <c>Name</c> property. A <see cref="HashSet{T}"/> is then used to store 
    /// tuples, ensuring that only one tuple per unique name is added.
    /// </remarks>
    public static void EqualityComparerByNameDemo()
    {

        SpectreConsoleHelpers.PrintPink();

        // Create an equality comparer based on a key selector
        var byName= EqualityComparer<(string Name, int Age)>
            .Create(p => p.Name);

        HashSet<(string Name, int Age)> people =
        [
            with(byName),
            ("Karen", 30),
            ("Bob", 25),
            ("Karen", 40) // Duplicate by name — not added
        ];

        Console.WriteLine($"Unique names: {people.Count}"); // 2 
        foreach ((string Name, int Age) person in people)
        {
            Console.WriteLine($"{person.Name,-10} {person.Age}");
        }

    }
}