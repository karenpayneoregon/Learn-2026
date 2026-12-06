using WinFormsCodeSamplesApp1.Classes;

namespace WinFormsCodeSamplesApp1;

public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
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
}
