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
            lblTitle = new LinkLabel();
            lblPasswordLenght = new Label();
            nudPasswordLenght = new NumericUpDown();
            btnGenerate = new Button();
            txtGeneratedPassword = new TextBox();
            btnCopy = new Button();
            lblStatus = new Label();
            ((System.ComponentModel.ISupportInitialize)nudPasswordLenght).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.MediumBlue;
            lblTitle.Location = new Point(-1, 139);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(485, 67);
            lblTitle.TabIndex = 0;
            lblTitle.TabStop = true;
            lblTitle.Text = "Password Generator";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPasswordLenght
            // 
            lblPasswordLenght.AutoSize = true;
            lblPasswordLenght.Location = new Point(186, 206);
            lblPasswordLenght.Name = "lblPasswordLenght";
            lblPasswordLenght.Size = new Size(97, 15);
            lblPasswordLenght.TabIndex = 1;
            lblPasswordLenght.Text = "Password Lenght";
            // 
            // nudPasswordLenght
            // 
            nudPasswordLenght.Location = new Point(172, 237);
            nudPasswordLenght.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            nudPasswordLenght.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPasswordLenght.Name = "nudPasswordLenght";
            nudPasswordLenght.Size = new Size(120, 23);
            nudPasswordLenght.TabIndex = 2;
            nudPasswordLenght.Value = new decimal(new int[] { 16, 0, 0, 0 });
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(161, 277);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(151, 23);
            btnGenerate.TabIndex = 3;
            btnGenerate.Text = "Generate Password";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += this.btnGenerate_Click;
            // 
            // txtGeneratedPassword
            // 
            txtGeneratedPassword.Location = new Point(93, 340);
            txtGeneratedPassword.Name = "txtGeneratedPassword";
            txtGeneratedPassword.ReadOnly = true;
            txtGeneratedPassword.Size = new Size(309, 23);
            txtGeneratedPassword.TabIndex = 4;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(161, 389);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(151, 23);
            btnCopy.TabIndex = 5;
            btnCopy.Text = "Copy Password";
            btnCopy.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(233, 433);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 6;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 561);
            Controls.Add(lblStatus);
            Controls.Add(btnCopy);
            Controls.Add(txtGeneratedPassword);
            Controls.Add(btnGenerate);
            Controls.Add(nudPasswordLenght);
            Controls.Add(lblPasswordLenght);
            Controls.Add(lblTitle);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Password Generator";
            ((System.ComponentModel.ISupportInitialize)nudPasswordLenght).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private LinkLabel lblTitle;
        private Label lblPasswordLenght;
        private NumericUpDown nudPasswordLenght;
        private Button btnGenerate;
        private TextBox txtGeneratedPassword;
        private Button btnCopy;
        private Label lblStatus;
    }
}
