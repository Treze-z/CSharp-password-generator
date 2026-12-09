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
        return base.ProcessCmdKey(ref  msg, keyData);
    }
    private void btnGenerate_Click(object sender, EventArgs e)

    {
        PasswordGeneratorService generator = new PasswordGeneratorService();
        string newPassword = generator.GeneratePassword(Convert.ToInt32(nudPasswordLength.Value));
        txtGeneratedPassword.Text = newPassword;
        btnCopy.Enabled = true;
        lblStatus.Text = "Password generated successfully!";
    }



    public MainForm()
    {
        InitializeComponent();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {

    }
}
