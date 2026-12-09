namespace GeradorSenhasUI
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
            lblPasswordLenght = new Label();
            nudPasswordLength = new NumericUpDown();
            btnGenerate = new Button();
            txtGeneratedPassword = new TextBox();
            btnCopy = new Button();
            lblStatus = new Label();
            lblTitle = new Label();
            chkLowercase = new CheckBox();
            chkUppercase = new CheckBox();
            chkNumbers = new CheckBox();
            chkSpecialCharacters = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)nudPasswordLength).BeginInit();
            SuspendLayout();
            // 
            // lblPasswordLenght
            // 
            lblPasswordLenght.Anchor = AnchorStyles.Top;
            lblPasswordLenght.AutoSize = true;
            lblPasswordLenght.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPasswordLenght.ForeColor = Color.Black;
            lblPasswordLenght.Location = new Point(224, 196);
            lblPasswordLenght.Name = "lblPasswordLenght";
            lblPasswordLenght.Size = new Size(107, 17);
            lblPasswordLenght.TabIndex = 1;
            lblPasswordLenght.Text = "Password Lenght";
            // 
            // nudPasswordLength
            // 
            nudPasswordLength.Anchor = AnchorStyles.Top;
            nudPasswordLength.BackColor = Color.Gainsboro;
            nudPasswordLength.Location = new Point(264, 219);
            nudPasswordLength.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            nudPasswordLength.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPasswordLength.Name = "nudPasswordLength";
            nudPasswordLength.Size = new Size(36, 23);
            nudPasswordLength.TabIndex = 2;
            nudPasswordLength.TextAlign = HorizontalAlignment.Center;
            nudPasswordLength.Value = new decimal(new int[] { 16, 0, 0, 0 });
            // 
            // btnGenerate
            // 
            btnGenerate.Anchor = AnchorStyles.Top;
            btnGenerate.BackColor = Color.MediumBlue;
            btnGenerate.Font = new Font("Segoe UI", 10F);
            btnGenerate.ForeColor = Color.WhiteSmoke;
            btnGenerate.Location = new Point(211, 260);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(151, 28);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Generate Password";
            btnGenerate.UseVisualStyleBackColor = false;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // txtGeneratedPassword
            // 
            txtGeneratedPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGeneratedPassword.BackColor = Color.Gainsboro;
            txtGeneratedPassword.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtGeneratedPassword.Location = new Point(12, 314);
            txtGeneratedPassword.Name = "txtGeneratedPassword";
            txtGeneratedPassword.ReadOnly = true;
            txtGeneratedPassword.Size = new Size(560, 27);
            txtGeneratedPassword.TabIndex = 4;
            txtGeneratedPassword.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCopy
            // 
            btnCopy.Anchor = AnchorStyles.Top;
            btnCopy.BackColor = Color.MediumBlue;
            btnCopy.Enabled = false;
            btnCopy.Font = new Font("Segoe UI", 10F);
            btnCopy.ForeColor = Color.WhiteSmoke;
            btnCopy.Location = new Point(211, 371);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(151, 27);
            btnCopy.TabIndex = 5;
            btnCopy.Text = "Copy Password";
            btnCopy.UseVisualStyleBackColor = false;
            btnCopy.Click += btnCopy_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top;
            lblStatus.ForeColor = Color.MediumSeaGreen;
            lblStatus.Location = new Point(166, 434);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(240, 34);
            lblStatus.TabIndex = 6;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.MediumBlue;
            lblTitle.Location = new Point(-2, 110);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(583, 67);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Password Generator";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.UseMnemonic = false;
            // 
            // chkLowercase
            // 
            chkLowercase.AutoSize = true;
            chkLowercase.Checked = true;
            chkLowercase.CheckState = CheckState.Checked;
            chkLowercase.Font = new Font("Segoe UI", 9.75F);
            chkLowercase.ForeColor = Color.WhiteSmoke;
            chkLowercase.Location = new Point(45, 195);
            chkLowercase.Name = "chkLowercase";
            chkLowercase.Size = new Size(128, 21);
            chkLowercase.TabIndex = 8;
            chkLowercase.Text = "Lowercase letters";
            chkLowercase.UseVisualStyleBackColor = true;
            chkLowercase.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // chkUppercase
            // 
            chkUppercase.AutoSize = true;
            chkUppercase.Checked = true;
            chkUppercase.CheckState = CheckState.Checked;
            chkUppercase.Font = new Font("Segoe UI", 9.75F);
            chkUppercase.ForeColor = Color.WhiteSmoke;
            chkUppercase.Location = new Point(45, 219);
            chkUppercase.Name = "chkUppercase";
            chkUppercase.Size = new Size(130, 21);
            chkUppercase.TabIndex = 9;
            chkUppercase.Text = "Uppercase letters";
            chkUppercase.UseVisualStyleBackColor = true;
            // 
            // chkNumbers
            // 
            chkNumbers.AutoSize = true;
            chkNumbers.Checked = true;
            chkNumbers.CheckState = CheckState.Checked;
            chkNumbers.Font = new Font("Segoe UI", 9.75F);
            chkNumbers.ForeColor = Color.WhiteSmoke;
            chkNumbers.Location = new Point(45, 244);
            chkNumbers.Name = "chkNumbers";
            chkNumbers.Size = new Size(81, 21);
            chkNumbers.TabIndex = 10;
            chkNumbers.Text = "Numbers";
            chkNumbers.UseVisualStyleBackColor = true;
            chkNumbers.CheckedChanged += chkNumbers_CheckedChanged;
            // 
            // chkSpecialCharacters
            // 
            chkSpecialCharacters.AutoSize = true;
            chkSpecialCharacters.Checked = true;
            chkSpecialCharacters.CheckState = CheckState.Checked;
            chkSpecialCharacters.Font = new Font("Segoe UI", 9.75F);
            chkSpecialCharacters.ForeColor = Color.WhiteSmoke;
            chkSpecialCharacters.Location = new Point(45, 267);
            chkSpecialCharacters.Name = "chkSpecialCharacters";
            chkSpecialCharacters.Size = new Size(132, 21);
            chkSpecialCharacters.TabIndex = 11;
            chkSpecialCharacters.Text = "Special characters";
            chkSpecialCharacters.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            AcceptButton = btnGenerate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(584, 561);
            Controls.Add(chkSpecialCharacters);
            Controls.Add(chkNumbers);
            Controls.Add(chkUppercase);
            Controls.Add(chkLowercase);
            Controls.Add(lblTitle);
            Controls.Add(lblStatus);
            Controls.Add(btnCopy);
            Controls.Add(txtGeneratedPassword);
            Controls.Add(btnGenerate);
            Controls.Add(nudPasswordLength);
            Controls.Add(lblPasswordLenght);
            KeyPreview = true;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Generator";
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudPasswordLength).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblPasswordLenght;
        private NumericUpDown nudPasswordLength;
        private Button btnGenerate;
        private TextBox txtGeneratedPassword;
        private Button btnCopy;
        private Label lblStatus;
        private Label lblTitle;
        private CheckBox chkLowercase;
        private CheckBox chkUppercase;
        private CheckBox chkNumbers;
        private CheckBox chkSpecialCharacters;
    }
}
