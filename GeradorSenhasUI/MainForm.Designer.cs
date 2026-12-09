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
            ((System.ComponentModel.ISupportInitialize)nudPasswordLength).BeginInit();
            SuspendLayout();
            // 
            // lblPasswordLenght
            // 
            lblPasswordLenght.Anchor = AnchorStyles.Top;
            lblPasswordLenght.AutoSize = true;
            lblPasswordLenght.Location = new Point(231, 195);
            lblPasswordLenght.Name = "lblPasswordLenght";
            lblPasswordLenght.Size = new Size(97, 15);
            lblPasswordLenght.TabIndex = 1;
            lblPasswordLenght.Text = "Password Lenght";
            // 
            // nudPasswordLength
            // 
            nudPasswordLength.Anchor = AnchorStyles.Top;
            nudPasswordLength.BackColor = Color.Gainsboro;
            nudPasswordLength.Location = new Point(264, 230);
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
            btnGenerate.ForeColor = Color.White;
            btnGenerate.Location = new Point(211, 290);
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
            txtGeneratedPassword.Location = new Point(12, 338);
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
            btnCopy.ForeColor = Color.White;
            btnCopy.Location = new Point(211, 389);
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
            lblTitle.Location = new Point(1, 110);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(583, 67);
            lblTitle.TabIndex = 7;
            lblTitle.Text = "Password Generator";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.UseMnemonic = false;
            // 
            // MainForm
            // 
            AcceptButton = btnGenerate;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DimGray;
            ClientSize = new Size(584, 561);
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
    }
}
