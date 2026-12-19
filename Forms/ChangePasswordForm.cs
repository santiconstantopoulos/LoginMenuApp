using System;
using System.Windows.Forms;

namespace LoginMenuApp
{
    public partial class ChangePasswordForm : Form

    {
        public delegate void PasswordEventHandler(object sender);

        public event PasswordEventHandler PasswordChange;

        private readonly String currentPassword = "admin";
        public ChangePasswordForm()
        {
            InitializeComponent();
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            if (ValidatePassword())
            {
                PasswordChange?.Invoke(this);
            }
            else
            {
                MessageBox.Show("Contraseña actual y/o confirmación incorrectos. Inténtelo de nuevo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidatePassword()
        {
            // Si la contraseña actual es igual a la ingresada y la nueva con su confirmación coinciden
            if ((currentPassword == PasswordField.Text) && (NewPasswordField.Text == ConfirmationPasswordField.Text))
            {
                return true;
            }
            return false;
        }
    }
}
