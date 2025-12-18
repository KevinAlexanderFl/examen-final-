using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD.Views.Manager
{
    /// <summary>
    /// Formulario principal del menú. Permite acceder a las gestiones de usuarios, roles, clientes, productos y ventas.
    /// </summary>
    public partial class Frm_Menu : Form
    {
        public Frm_Menu()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Evento que abre el formulario de gestión de usuarios.
        /// </summary>
        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            Frm_Usuario frmUsuario = new Frm_Usuario();
            this.Hide();
            frmUsuario.ShowDialog();
            this.Show();

        }

        /// <summary>
        /// Evento que abre el formulario de gestión de roles.
        /// </summary>
        private void btnRoles_Click(object sender, EventArgs e)
        {
            Frm_Roles frmRoles = new Frm_Roles();
            this.Hide();
            frmRoles.ShowDialog();
            this.Show();
        }

        /// <summary>
        /// Evento que abre el formulario de gestión de clientes.
        /// </summary>
        private void btnClientes_Click(object sender, EventArgs e)
        {
            Views.Manager.Frm_Clientes frm = new Views.Manager.Frm_Clientes();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        /// <summary>
        /// Evento que abre el formulario de gestión de productos.
        /// </summary>
        private void btnProductos_Click(object sender, EventArgs e)
        {
            Views.Manager.Frm_Productos frm = new Views.Manager.Frm_Productos();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        /// <summary>
        /// Evento que abre el formulario de ventas.
        /// </summary>
        private void btnVentas_Click(object sender, EventArgs e)
        {
            Views.Manager.Frm_Ventas frm = new Views.Manager.Frm_Ventas();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        /// <summary>
        /// Evento que cierra la aplicación.
        /// </summary>
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Frm_Menu_Load(object sender, EventArgs e)
        {

        }
    }
}
