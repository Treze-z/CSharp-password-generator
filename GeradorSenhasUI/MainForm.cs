using PasswordGenerator.Core;
using System.Diagnostics.Eventing.Reader;
namespace GeradorSenhasUI;
public partial class MainForm : Form
{
    private void btnCopy_Click(object sender, EventArgs e)
     {
        if (txtGeneratedPassword.Text != "")
        {
            Clipboard.SetText(txtGeneratedPassword.Text);
            lblStatus.Text = "Password copied successfully!";
        }
        else
        {
            lblStatus.ForeColor = Color.Red;
            lblStatus.Text = "Generate a password first!";
        }
        
     }
    private void btnGenerate_Click(object sender, EventArgs e)
    
    {
        PasswordGeneratorService generator = new PasswordGeneratorService();
        string newPassword = generator.GeneratePassword(Convert.ToInt32(nudPasswordLength.Value));
        txtGeneratedPassword.Text = newPassword;
        lblStatus.ForeColor = Color.Green;
        lblStatus.Text = "Password generated successfully!";
    }
    public MainForm()
    {
        InitializeComponent();
    }
}
