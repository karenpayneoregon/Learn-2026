using System.Diagnostics;
using System.Globalization;
using BasicValidationClassLibrary.Models;
using BasicValidationClassLibrary.Validators;
using FluentValidation.Results;
using WinFormsCodeSamplesApp1.Classes;

namespace WinFormsCodeSamplesApp1;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
        
        Shown += MainForm_Shown;
    }

    private void MainForm_Shown(object? sender, EventArgs e)
    {
        birthDateDateTimePicker.Value = DateTime.Now.AddDays(-7);
    }

    private void CloseButton_Click(object sender, EventArgs e)
    {
        Close();
    }

    /// <summary>
    /// Handles the <see cref="CheckBox.CheckedChanged"/> event for the <c>ColorModeCheckBox</c>.
    /// </summary>
    /// <remarks>
    /// This method updates the application's color mode configuration based on the 
    /// <see cref="CheckBox.Checked"/> state of the <c>ColorModeCheckBox</c>.
    /// If checked, the color mode is set to <see cref="SystemColorMode.Dark"/>; 
    /// otherwise, it is set to <see cref="SystemColorMode.Classic"/>.
    /// </remarks>
    private void ColorModeCheckBox_CheckedChanged(object sender, EventArgs e)
    {
        Configuration.SetColorMode(ColorModeCheckBox.Checked ?
            SystemColorMode.Dark :
            SystemColorMode.Classic);
    }

    private void dataEntryButton_Click(object sender, EventArgs e)
    {
        Person person = new Person()
        {
            FirstName = firstNameTextBox.Text,
            LastName = lastNameTextBox.Text,
            BirthDate = birthDateDateTimePicker!.Value.ToDateOnly()
        };

        PersonValidator validator = new PersonValidator();
        ValidationResult validationResult = validator.Validate(person);

        if (validationResult.IsValid)
            Debug.WriteLine("Validation succeeded!");
        else
        {
            Debug.WriteLine("Validation failed!");
            foreach (var error in validationResult.Errors)
            {
                Debug.WriteLine($"Validation error: {error.ErrorMessage}");
            }
        }
    }

    private void executeButton_Click(object sender, EventArgs e)
    {
        if (int.TryParse(integerTextBox.Text, out int result))
        {
            Debug.WriteLine($"Parsed integer: {result}");
        }
        else
        {
            Debug.WriteLine("Invalid integer input.");
        }


        if (decimal.TryParse(decimalTextBox.Text, CultureInfo.CurrentCulture, out decimal decimalResult))
        {
            Debug.WriteLine($"Parsed decimal: {decimalResult}");
        }
        else
        {
            Debug.WriteLine("Invalid decimal input.");
        }
    }
}