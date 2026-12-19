using AccesoDatos.Entidad;
using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LoginMenuApp
{
    public class LoginArgs : EventArgs
    {

        public Usuario usuario { get; private set; }
        public string nombreUsuario { get; private set; }
        public LoginForm.LoginStatus loginStatus { get; private set; }

        public LoginArgs(Usuario User, LoginForm.LoginStatus Status)
        {
            usuario = User;
            loginStatus = Status;
        }

        public LoginArgs(string username, LoginForm.LoginStatus Status)
        {
            nombreUsuario = username;
            loginStatus = Status;

        }
    }
}
