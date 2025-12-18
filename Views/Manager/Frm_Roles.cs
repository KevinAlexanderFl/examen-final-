using CRUD.Controllers;
using CRUD.Modelo;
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
    /// Formulario que permite gestionar los roles (crear, editar, eliminar, listar).
    /// </summary>
    public partial class Frm_Roles : Form
    {
        private RolesController rolesController = new RolesController(); // Controlador de roles
        private int rolEditandoId = -1; // Almacena el ID del rol que se está editando

        /// <summary>
        /// Constructor principal del formulario de roles.
        /// </summary>
        public Frm_Roles()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        /// <summary>
        /// Configura el formulario al inicio: carga datos y configura botones.
        /// </summary>
        private void InicializarFormulario()
        {
            CargarRoles();
            btnGuardarCambios.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        /// <summary>
        /// Carga los roles desde la base de datos y los muestra en el ListView.
        /// </summary>
        private void CargarRoles()
        {
            lstRoles.Clear();
            lstRoles.View = View.Details;
            lstRoles.Columns.Add("Rol", 150);

            var roles = rolesController.ObtenerRoles();
            foreach (var rol in roles)
            {
                var item = new ListViewItem(rol.Detalle);
                item.Tag = rol;
                lstRoles.Items.Add(item);
            }
        }

        /// <summary>
        /// Valida que el campo de rol no esté vacío.
        /// </summary>
        /// <returns>True si el campo es válido, de lo contrario False.</returns>
        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtRol.Text))
            {
                MessageBox.Show("Complete el campo de rol.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Evento del botón Guardar. Guarda un nuevo rol si es válido.
        /// </summary>
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                string detalle = txtRol.Text.Trim();

                bool existe = rolesController.ObtenerRoles()
                    .Any(r => r.Detalle.Equals(detalle, StringComparison.OrdinalIgnoreCase));

                if (existe)
                {
                    MessageBox.Show("Ese rol ya existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var nuevoRol = new RolesModel { Detalle = detalle };

                if (rolesController.AgregarRol(nuevoRol))
                {
                    MessageBox.Show("Rol guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarRoles();
                }
                else
                {
                    MessageBox.Show("Error al guardar el rol.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Evento al cambiar la selección del ListView. Habilita botones según selección.
        /// </summary>
        private void lstRoles_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            bool seleccionado = lstRoles.SelectedItems.Count > 0;
            btnEditar.Enabled = seleccionado;
            btnEliminar.Enabled = seleccionado;
        }

        /// <summary>
        /// Evento del botón Editar. Carga el rol seleccionado en el campo de texto.
        /// </summary>
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstRoles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un rol para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rol = (RolesModel)lstRoles.SelectedItems[0].Tag;

            txtRol.Text = rol.Detalle;
            rolEditandoId = rol.RolesId;

            btnGuardar.Enabled = false;
            btnGuardarCambios.Enabled = true;
        }

        /// <summary>
        /// Evento del botón Guardar Cambios. Actualiza el rol seleccionado con los nuevos datos.
        /// </summary>
        private void btnGuardarCambios_Click(object sender, EventArgs e)
        {
            if (rolEditandoId == -1) return;

            if (ValidarCampos())
            {
                var rolEditado = new RolesModel
                {
                    RolesId = rolEditandoId,
                    Detalle = txtRol.Text.Trim()
                };

                bool existe = rolesController.ObtenerRoles()
                    .Any(r => r.Detalle.Equals(rolEditado.Detalle, StringComparison.OrdinalIgnoreCase)
                           && r.RolesId != rolEditado.RolesId);

                if (existe)
                {
                    MessageBox.Show("Ya existe otro rol con el mismo nombre.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (rolesController.ActualizarRol(rolEditado))
                {
                    MessageBox.Show("Cambios guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarRoles();
                    btnGuardar.Enabled = true;
                    btnGuardarCambios.Enabled = false;
                    rolEditandoId = -1;
                }
                else
                {
                    MessageBox.Show("Error al guardar los cambios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Evento del botón Eliminar. Elimina el rol seleccionado si se confirma.
        /// </summary>
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstRoles.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un rol para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rol = (RolesModel)lstRoles.SelectedItems[0].Tag;

            var confirmar = MessageBox.Show($"¿Está seguro de eliminar el rol '{rol.Detalle}'?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar == DialogResult.Yes)
            {
                if (rolesController.EliminarRol(rol.Detalle))
                {
                    MessageBox.Show("Rol eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarRoles();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar el rol.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// Evento del botón Salir. Cierra la aplicación.
        /// </summary>
        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        /// <summary>
        /// Limpia los campos de entrada y reinicia el estado de los botones.
        /// </summary>
        private void LimpiarCampos()
        {
            txtRol.Clear();
            rolEditandoId = -1;
            btnGuardar.Enabled = true;
            btnGuardarCambios.Enabled = false;
        }

        private void Frm_Roles_Load(object sender, EventArgs e)
        {

        }
    }
}
