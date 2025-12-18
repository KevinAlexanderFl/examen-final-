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
    public partial class Frm_Usuario : Form
    {
        private UsuarioController usuarioController = new UsuarioController();
        private RolesController rolesController = new RolesController();
        private int usuarioEditandoId = -1;
        public Frm_Usuario()
        {
            InitializeComponent();
            InicializarFormulario();
        }
        private void InicializarFormulario()
        {
            CargarRoles();
            CargarUsuarios();
            btnGuardarCambios.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
        }

        private void CargarRoles()
        {
            cmbRol.DataSource = rolesController.ObtenerRoles();
            cmbRol.DisplayMember = "Detalle";
            cmbRol.ValueMember = "RolesId";
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList; // Solo selección, sin escritura
        }

        private void CargarUsuarios()
        {
            lstUsuarios.Clear();
            lstUsuarios.View = View.Details;
            lstUsuarios.Columns.Add("Nombre", 150);
            lstUsuarios.Columns.Add("Correo", 200);
            lstUsuarios.Columns.Add("Rol", 120);

            var usuarios = usuarioController.ObtenerUsuarios();
            foreach (var usuario in usuarios)
            {
                var item = new ListViewItem(usuario.Nombre);
                item.SubItems.Add(usuario.correo);
                item.SubItems.Add(usuario.Rol);
                item.Tag = usuario;
                lstUsuarios.Items.Add(item);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                var nuevoUsuario = new UsuarioModel
                {
                    Nombre = txtNombre.Text.Trim(),
                    correo = txtCorreo.Text.Trim(),
                    RolesId = (int)cmbRol.SelectedValue
                };

                // Verificar si ya existe un usuario con ese nombre y rol
                bool existe = usuarioController.ObtenerUsuarios()
                                .Any(u => u.Nombre.Equals(nuevoUsuario.Nombre, StringComparison.OrdinalIgnoreCase)
                                    && u.RolesId == nuevoUsuario.RolesId);

                if (existe)
                {
                    MessageBox.Show("Ya existe un usuario con ese nombre para el rol seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Agregar usuario
                if (usuarioController.AgregarUsuario(nuevoUsuario, txtPassword.Text.Trim()))
                {
                    MessageBox.Show("Usuario guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarUsuarios();
                }
                else
                {
                    MessageBox.Show("Error al guardar el usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void lstUsuarios_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool seleccionado = lstUsuarios.SelectedItems.Count > 0;
            btnEditar.Enabled = seleccionado;
            btnEliminar.Enabled = seleccionado;
        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (lstUsuarios.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario para editar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = (UsuarioModel)lstUsuarios.SelectedItems[0].Tag;

            txtNombre.Text = usuario.Nombre;
            txtCorreo.Text = usuario.correo;
            cmbRol.SelectedValue = usuario.RolesId;

            usuarioEditandoId = usuario.UsuarioId;

            btnGuardar.Enabled = false;
            btnGuardarCambios.Enabled = true;
        }

        private void btnGuardarCambios_Click_1(object sender, EventArgs e)
        {
            if (usuarioEditandoId == -1)
            {
                MessageBox.Show("No hay usuario seleccionado para guardar cambios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ValidarCampos())
            {
                var usuarioEditado = new UsuarioModel
                {
                    UsuarioId = usuarioEditandoId,
                    Nombre = txtNombre.Text.Trim(),
                    correo = txtCorreo.Text.Trim(),
                    RolesId = (int)cmbRol.SelectedValue
                };

                // Validar que no exista otro usuario con el mismo nombre y rol diferente del actual
                bool existeOtro = usuarioController.ObtenerUsuarios()
                    .Any(u => u.UsuarioId != usuarioEditado.UsuarioId
                           && u.Nombre.Equals(usuarioEditado.Nombre, StringComparison.OrdinalIgnoreCase)
                           && u.RolesId == usuarioEditado.RolesId);

                if (existeOtro)
                {
                    MessageBox.Show("Ya existe otro usuario con ese nombre para el rol seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (usuarioController.ActualizarUsuario(usuarioEditado, txtPassword.Text.Trim()))
                {
                    MessageBox.Show("Cambios guardados correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarUsuarios();

                    btnGuardar.Enabled = true;
                    btnGuardarCambios.Enabled = false;
                    usuarioEditandoId = -1;
                }
                else
                {
                    MessageBox.Show("Error al guardar los cambios.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (lstUsuarios.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var usuario = (UsuarioModel)lstUsuarios.SelectedItems[0].Tag;

            var resultado = MessageBox.Show($"¿Está seguro de eliminar al usuario {usuario.Nombre}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                if (usuarioController.EliminarUsuario(usuario.UsuarioId))
                {
                    MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                    LimpiarCampos();
                }
                else
                {
                    MessageBox.Show("Error al eliminar usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSalir_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtCorreo.Clear();
            txtPassword.Clear();
            cmbRol.SelectedIndex = 0;

            btnGuardar.Enabled = true;
            btnGuardarCambios.Enabled = false;
            usuarioEditandoId = -1;
        }
    }
}
