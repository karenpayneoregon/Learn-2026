namespace WinFormsCodeSamplesApp1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            ColorModeCheckBox = new CheckBox();
            CloseButton = new Button();
            groupBox1 = new GroupBox();
            dataEntryButton = new Button();
            birthDateDateTimePicker = new DateTimePicker();
            label3 = new Label();
            lastNameTextBox = new TextBox();
            label2 = new Label();
            firstNameTextBox = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            decimalTextBox = new WinFormsControlLibrary1.NumericTextBox();
            label5 = new Label();
            executeButton = new Button();
            label4 = new Label();
            integerTextBox = new WinFormsControlLibrary1.NumericTextBox();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(ColorModeCheckBox);
            panel1.Controls.Add(CloseButton);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 452);
            panel1.Name = "panel1";
            panel1.Size = new Size(1042, 58);
            panel1.TabIndex = 0;
            // 
            // ColorModeCheckBox
            // 
            ColorModeCheckBox.Appearance = Appearance.ToggleSwitch;
            ColorModeCheckBox.AutoSize = true;
            ColorModeCheckBox.Checked = true;
            ColorModeCheckBox.CheckState = CheckState.Checked;
            ColorModeCheckBox.Location = new Point(24, 21);
            ColorModeCheckBox.Name = "ColorModeCheckBox";
            ColorModeCheckBox.Size = new Size(116, 17);
            ColorModeCheckBox.TabIndex = 1;
            ColorModeCheckBox.Text = "Color Mode";
            ColorModeCheckBox.UseVisualStyleBackColor = true;
            ColorModeCheckBox.VisualStylesMode = VisualStylesMode.Net11;
            ColorModeCheckBox.CheckedChanged += ColorModeCheckBox_CheckedChanged;
            // 
            // CloseButton
            // 
            CloseButton.AccessibleDescription = "close the application";
            CloseButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseButton.Location = new Point(955, 14);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(75, 32);
            CloseButton.TabIndex = 0;
            CloseButton.Text = "Close";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataEntryButton);
            groupBox1.Controls.Add(birthDateDateTimePicker);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(lastNameTextBox);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(firstNameTextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.Location = new Point(24, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(499, 350);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Data entry";
            groupBox1.VisualStylesMode = VisualStylesMode.Net11;
            // 
            // dataEntryButton
            // 
            dataEntryButton.Location = new Point(404, 308);
            dataEntryButton.Name = "dataEntryButton";
            dataEntryButton.Size = new Size(87, 34);
            dataEntryButton.TabIndex = 0;
            dataEntryButton.Text = "Submit";
            dataEntryButton.UseVisualStyleBackColor = true;
            dataEntryButton.Click += dataEntryButton_Click;
            // 
            // birthDateDateTimePicker
            // 
            birthDateDateTimePicker.Location = new Point(16, 235);
            birthDateDateTimePicker.Name = "birthDateDateTimePicker";
            birthDateDateTimePicker.Size = new Size(237, 25);
            birthDateDateTimePicker.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 215);
            label3.Name = "label3";
            label3.Size = new Size(64, 17);
            label3.TabIndex = 4;
            label3.Text = "Birth date";
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(16, 168);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(237, 30);
            lastNameTextBox.TabIndex = 3;
            lastNameTextBox.Text = "Gallagher";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 148);
            label2.Name = "label2";
            label2.Size = new Size(67, 17);
            label2.TabIndex = 2;
            label2.Text = "Last name";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(16, 98);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(237, 30);
            firstNameTextBox.TabIndex = 1;
            firstNameTextBox.Text = "Jane";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 67);
            label1.Name = "label1";
            label1.Size = new Size(68, 17);
            label1.TabIndex = 0;
            label1.Text = "First name";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(decimalTextBox);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(executeButton);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(integerTextBox);
            groupBox2.FlatStyle = FlatStyle.Popup;
            groupBox2.Location = new Point(531, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(499, 350);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Test";
            groupBox2.VisualStylesMode = VisualStylesMode.Net11;
            // 
            // decimalTextBox
            // 
            decimalTextBox.Location = new Point(18, 168);
            decimalTextBox.Name = "decimalTextBox";
            decimalTextBox.Size = new Size(100, 30);
            decimalTextBox.TabIndex = 8;
            decimalTextBox.Text = "23.9";
            decimalTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 148);
            label5.Name = "label5";
            label5.Size = new Size(92, 17);
            label5.TabIndex = 7;
            label5.Text = "Enter a deimal";
            // 
            // executeButton
            // 
            executeButton.Location = new Point(404, 308);
            executeButton.Name = "executeButton";
            executeButton.Size = new Size(87, 34);
            executeButton.TabIndex = 6;
            executeButton.Text = "Submit";
            executeButton.UseVisualStyleBackColor = true;
            executeButton.Click += executeButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 67);
            label4.Name = "label4";
            label4.Size = new Size(94, 17);
            label4.TabIndex = 1;
            label4.Text = "Enter a integer";
            // 
            // integerTextBox
            // 
            integerTextBox.Location = new Point(18, 98);
            integerTextBox.Name = "integerTextBox";
            integerTextBox.Size = new Size(100, 30);
            integerTextBox.TabIndex = 0;
            integerTextBox.Text = "3";
            integerTextBox.TextAlign = HorizontalAlignment.Right;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1042, 510);
            ControlBox = false;
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Code samples";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button CloseButton;
        private CheckBox ColorModeCheckBox;
        private GroupBox groupBox1;
        private TextBox firstNameTextBox;
        private Label label1;
        private DateTimePicker birthDateDateTimePicker;
        private Label label3;
        private TextBox lastNameTextBox;
        private Label label2;
        private Button dataEntryButton;
        private GroupBox groupBox2;
        private Button executeButton;
        private Label label4;
        private WinFormsControlLibrary1.NumericTextBox integerTextBox;
        private WinFormsControlLibrary1.NumericTextBox decimalTextBox;
        private Label label5;
    }
}
