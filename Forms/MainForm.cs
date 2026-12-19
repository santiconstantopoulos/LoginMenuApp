using AccesoDatos;
using AccesoDatos.DTO;
using AccesoDatos.Entidad;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace LoginMenuApp
{
    public partial class MainForm : Form
    {
        private LoginForm loginForm;
        private ChangePasswordForm changePasswordForm;
        private Usuario usuario;
        private List<AccesoDTO> Accesos;
        private List<Programa> Programas = new List<Programa>();



        private ProgramaAccesoDatos _accesoProgramas = new ProgramaAccesoDatos();
        private AccesoAccesoDatos _accesoAccesos = new AccesoAccesoDatos();

        public MainForm()
        {
            string processName = Process.GetCurrentProcess().ProcessName;
            Process[] instances = Process.GetProcessesByName(processName);

            if (instances.Length > 1)
                {
                MessageBox.Show("La aplicación ya se está ejecutando.");
                Close();
                return;
            }
            InitializeComponent();
            loginForm = new LoginForm();
            loginForm.Login += OnLoginAttempt;
            loginForm.ShowDialog();
        }

        private void FetchPrograms()
        {
            Accesos.ForEach(ac =>
            {
                Programa programademierda = _accesoProgramas.ObtenerPorId(ac.Id);
                Programas.Add(programademierda); 
            });
        }

        private void FetchAccess()
        {
            Accesos = _accesoAccesos.ObtenerAccesosPorIdUsuario(usuario.Id);
        }


        private void AppStart()
        {
            loginForm.Hide();
            FetchAccess();
            FetchPrograms();
            PopulateTree();
            Show();
        }

        private void LogOut()
        {
            ClearTree();
            Hide();
            loginForm.Show();
        }

        private void AppClose()
        {
            base.Dispose();
            Application.Exit();
        }



        private void PopulateTree()
        {
            TreeNode categoria1 = programList.Nodes.Add("Categoria 1");
            Accesos.ForEach(ac =>
            {
                Programa programa = Programas.Where(p => ac.IdPrograma == p.Id).First();
                var nodo = categoria1.Nodes.Add(ac.NombrePrograma);
                string path = programa.Ruta + '\\' +  ac.NombrePrograma + " " + ac.Parametros;
                nodo.Text = (path);
            });
            TreeNode categoria2 = programList.Nodes.Add("Categoria 2");

            /*TreeNode node1 = categoria1.Nodes.Add("Prueba 1");
            TreeNode node2 = categoria1.Nodes.Add("Prueba 2");
            TreeNode node3 = categoria2.Nodes.Add("Prueba 3");
            TreeNode node4 = categoria2.Nodes.Add("Prueba 4");

            node1.Tag = "cmd";
            node2.Tag = "cmd";
            node3.Tag = "cmd";
            node4.Tag = "cmd";

            categoria1.Expand();*/
        }

        private void ClearTree()
        {
            programList.Nodes.Clear();
        }

        private void OnLoginAttempt(object sender, LoginArgs e)
        {
            if (e.loginStatus == LoginForm.LoginStatus.Success)
            {
                usuario = e.usuario;
                AppStart();
            }
            else if (e.loginStatus == LoginForm.LoginStatus.Aborted)
            {
                AppClose();
            }
        }

        private void OnPasswordChange(object sender)
        {
            changePasswordForm.Hide();
            LogOut();
        }

        private void treeView_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {

            TreeNode selectedNode = e.Node;
            if (selectedNode.Tag != null)
            {
                Process.Start(selectedNode.Tag.ToString());
            }

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AppClose();
        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LogOut();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {

            // Configurar ventana de cambio de contraseña
            if (changePasswordForm == null)
            {
                changePasswordForm = new ChangePasswordForm();
                changePasswordForm.PasswordChange += OnPasswordChange;
            }
            changePasswordForm.ShowDialog();
        }
    }
}
