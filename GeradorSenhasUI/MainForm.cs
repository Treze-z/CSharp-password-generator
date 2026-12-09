using PasswordGenerator.Core;
namespace GeradorSenhasUI;

public partial class MainForm : Form
{
    private void CopyPassword() // método de cópia
    {
        Clipboard.SetText(txtGeneratedPassword.Text);
        lblStatus.Text = "Password copied successfully!";
    }
    private void btnCopy_Click(object sender, EventArgs e) // cópia no botão
    {
        CopyPassword();
    }
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData) // cópia no ctrl+c
    {
        if (btnCopy.Enabled && keyData == (Keys.Control | Keys.C))
        {
            CopyPassword();
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
    private void btnGenerate_Click(object sender, EventArgs e) // gerador no click

    {
        if (!chkLowercase.Checked && !chkUppercase.Checked && !chkNumbers.Checked && !chkSpecialCharacters.Checked)
        {
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.Text = "Please check at least one box to generate your PS.";
            return;
        }
        PasswordGeneratorService generator = new PasswordGeneratorService();
        string newPassword = generator.GeneratePassword(Convert.ToInt32(nudPasswordLength.Value), chkLowercase.Checked, chkUppercase.Checked, chkNumbers.Checked, chkSpecialCharacters.Checked);
        txtGeneratedPassword.Text = newPassword;
        btnCopy.Enabled = true;
        lblStatus.ForeColor = Color.MediumSeaGreen;
        lblStatus.Text = "Password generated successfully!";
    }
    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {

    }

    private void chkNumbers_CheckedChanged(object sender, EventArgs e)
    {

    }
}
