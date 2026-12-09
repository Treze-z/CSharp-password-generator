using PasswordGenerator.Core;
namespace GeradorSenhasUI;
public partial class MainForm : Form
{
    private void btnCopy_Click(object sender, EventArgs e)
     {
            Clipboard.SetText(txtGeneratedPassword.Text);
            lblStatus.Text = "Password copied successfully!";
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
}
