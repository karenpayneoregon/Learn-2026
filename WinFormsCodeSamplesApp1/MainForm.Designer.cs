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
            groupBox2 = new GroupBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(ColorModeCheckBox);
            panel1.Controls.Add(CloseButton);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 312);
            panel1.Name = "panel1";
            panel1.Size = new Size(766, 58);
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
            CloseButton.Location = new Point(679, 14);
            CloseButton.Name = "CloseButton";
            CloseButton.Size = new Size(75, 32);
            CloseButton.TabIndex = 0;
            CloseButton.Text = "Close";
            CloseButton.UseVisualStyleBackColor = true;
            CloseButton.Click += CloseButton_Click;
            // 
            // groupBox1
            // 
            groupBox1.FlatStyle = FlatStyle.Popup;
            groupBox1.Location = new Point(24, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(337, 279);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            groupBox1.VisualStylesMode = VisualStylesMode.Net11;
            // 
            // groupBox2
            // 
            groupBox2.FlatStyle = FlatStyle.Popup;
            groupBox2.Location = new Point(401, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(337, 279);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            groupBox2.VisualStylesMode = VisualStylesMode.Net11;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(766, 370);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Code samples";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button CloseButton;
        private CheckBox ColorModeCheckBox;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}
