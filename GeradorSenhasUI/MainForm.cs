using PasswordGenerator.Core;
namespace GeradorSenhasUI;
public partial class MainForm : Form
{
    private void
        btnGenerate_Click(object sender, EventArgs e)
    {
        PasswordGeneratorService generator = new PasswordGeneratorService();
        string newPassword = generator.GeneratePassword(Convert.ToInt32(nudPasswordLength.Value));
        txtGeneratedPassword.Text = newPassword;
    }
    public MainForm()
    {
        InitializeComponent();
    }
}
