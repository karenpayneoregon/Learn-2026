using ConsoleUserInputSamplesApp.Models;
using SpectreConsoleInputsLibrary.Models;

namespace ConsoleUserInputSamplesApp.Classes
{
    internal class MockedData
    {
        /// <summary>
        /// Retrieves a mocked list of people with predefined attributes.
        /// </summary>
        /// <returns>
        /// A <see cref="List{T}"/> of <see cref="Person"/> objects, each representing an individual 
        /// with properties such as <see cref="Person.Id"/>, <see cref="Person.FirstName"/>, 
        /// <see cref="Person.LastName"/>, <see cref="Person.Gender"/>, and <see cref="Person.BirthDate"/>.
        /// </returns>
        public static List<Person> People() =>
        [
            new()
            {
                Id = 1,
                FirstName = "Emma",
                LastName = "Wilson",
                Gender = Gender.Female,
                BirthDate = new DateOnly(1992, 3, 15)
            },
            new()
            {
                Id = 2,
                FirstName = "Olivia",
                LastName = "Anderson",
                Gender = Gender.Female,
                BirthDate = new DateOnly(1988, 7, 22)
            },
            new()
            {
                Id = 3,
                FirstName = "Sophia",
                LastName = "Mitchell",
                Gender = Gender.Female,
                BirthDate = new DateOnly(1995, 11, 8)
            },
            new()
            {
                Id = 4,
                FirstName = "Charlotte",
                LastName = "Taylor",
                Gender = Gender.Female,
                BirthDate = new DateOnly(1990, 5, 17)
            },
            new()
            {
                Id = 5,
                FirstName = "Amelia",
                LastName = "Morgan",
                Gender = Gender.Female,
                BirthDate = new DateOnly(1985, 9, 12)
            },
            new()
            {
                Id = 6,
                FirstName = "James",
                LastName = "Wilson",
                Gender = Gender.Male,
                BirthDate = new DateOnly(1991, 2, 14)
            },
            new()
            {
                Id = 7,
                FirstName = "William",
                LastName = "Anderson",
                Gender = Gender.Male,
                BirthDate = new DateOnly(1987, 6, 25)
            },
            new()
            {
                Id = 8,
                FirstName = "Benjamin",
                LastName = "Mitchell",
                Gender = Gender.Male,
                BirthDate = new DateOnly(1994, 12, 3)
            },
            new()
            {
                Id = 9,
                FirstName = "Henry",
                LastName = "Taylor",
                Gender = Gender.Male,
                BirthDate = new DateOnly(1989, 4, 19)
            },
            new()
            {
                Id = 10,
                FirstName = "Alexander",
                LastName = "Morgan",
                Gender = Gender.Male,
                BirthDate = new DateOnly(1986, 8, 30)
            }
        ];
    }
}
