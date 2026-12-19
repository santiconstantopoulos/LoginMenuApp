using AccesoDatos;
using AccesoDatos.Entidad;
using System;
using System.Windows.Forms;

namespace LoginMenuApp
{
    public partial class LoginForm : Form
    {

        public enum LoginStatus
        {
            Success,
            Failed,
            Aborted
        }

        public delegate void LoginEventHandler(object sender, LoginArgs e);

        public event LoginEventHandler Login;

        private UsuarioAccesoDatos _accesoUsuario = new UsuarioAccesoDatos();


        public LoginForm()
        {
            InitializeComponent();
        }

        private Usuario FetchUser(string user, string password)
        {
            Usuario usuario = _accesoUsuario.ObtenerPorApodo(user);
            if (usuario.Id == 0)
            {
                return null;
            }
            return usuario;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                var username = UserInputField.Text;
                LoginArgs args = new LoginArgs(username, LoginStatus.Aborted);
                Login?.Invoke(this, args);
                return;
            }
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            var username = UserInputField.Text;
            var password = PasswordInputField.Text;
            LoginArgs loginResult;

            UserInputField.Focus();
            UserInputField.Clear();
            PasswordInputField.Clear();

            Usuario usuario = FetchUser(username, password);

            if (usuario != null)
            {
                if (Encriptador.VerificarHash(password, usuario.Contraseña))
                {
                    loginResult = new LoginArgs(usuario, LoginStatus.Success);
                }
                else
                {
                    loginResult = new LoginArgs(usuario, LoginStatus.Failed);
                    MessageBox.Show("Usuario y/o contraseña incorrectos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                Login?.Invoke(this, loginResult);
            }
            else
            {
                MessageBox.Show("El usuario ingresado no existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
