using ConsoleUserInputSamplesApp.Classes;
using ConsoleUserInputSamplesApp.Classes.Core;
using Spectre.Console;

namespace ConsoleUserInputSamplesApp
{
    internal partial class Program
    {
        static void Main(string[] args)
        {
            //var person = Samples.GetPerson();
            Samples.ExceptionExample();
            SpectreConsoleHelpers.ExitPrompt(Justify.Left);
        }
    }
}