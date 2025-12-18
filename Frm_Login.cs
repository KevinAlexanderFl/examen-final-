using CRUD.Controllers;
using CRUD.Modelo;
using CRUD.Views.Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD
{
    /// <summary>
    /// Formulario de inicio de sesión para acceder al sistema.
    /// Permite verificar usuario y contraseña contra la base de datos.
    /// </summary>
    public partial class Frm_Login : Form
    {
        private readonly AuthController authController = new AuthController();

        /// <summary>
        /// Inicializa el formulario y sus componentes.
        /// </summary>
        public Frm_Login()
        {
            InitializeComponent();
            lblMensaje.Text = "";
            lblMensaje.ForeColor = System.Drawing.Color.Red;
        }

        /// <summary>
        /// Evento que se dispara al hacer clic en "Iniciar Sesión".
        /// Verifica las credenciales ingresadas y abre el menú principal si son correctas.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasenia = txtContrasenia.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(contrasenia))
            {
                lblMensaje.Text = "Por favor, ingrese usuario y contraseña.";
                return;
            }

            var loginModel = new LoginModel
            {
                NombreUsuario = usuario,
                Contrasenia = contrasenia
            };

            string resultado = authController.Login(loginModel);

            if (resultado == "ok")
            {
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = $"Bienvenido {usuario}";

                Frm_Menu menu = new Frm_Menu();
                menu.Show();
                this.Hide();
            }
            else
            {
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                lblMensaje.Text = resultado; // Error desde LoginModel
            }
        }

        private void lblMensaje_Click(object sender, EventArgs e)
        {

        }

        private void txtContrasenia_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Frm_Login_Load(object sender, EventArgs e)
        {

        }
    }
}
