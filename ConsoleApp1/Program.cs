using ConsoleApp1.Validators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var settings = configuration
                               .GetRequiredSection(ValidationSettings.SectionName)
                               .Get<ValidationSettings>()
                           ?? throw new InvalidOperationException("Missing validation settings.");

            var validator = new PersonValidator(Options.Create(settings));

            Person person = new()
            {
                Identifier = 1,
                FirstName = "Jo"
            };

            var result = validator.Validate(person);

            foreach (var error in result.Errors)
            {
                Console.WriteLine(error.ErrorMessage);
            }

            Console.ReadLine();
        }
    }
}
