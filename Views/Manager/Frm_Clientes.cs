using CRUD.Controllers;
using CRUD.Modelo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CRUD.Views.Manager
{
 public class Frm_Clientes : Form
 {
 private ClienteController _controller = new ClienteController();
 private ListView lstClientes;
 private TextBox txtNombre;
 private TextBox txtTelefono;
 private TextBox txtDireccion;
 private Button btnAgregar;
 private Button btnEliminar;
 private Button btnRefrescar;
 private Button btnLimpiar;

 public Frm_Clientes()
 {
 InitializeComponent();
 CargarClientes();
 }

 private void InitializeComponent()
 {
 this.Text = "Gestión de Clientes";
 this.Size = new Size(700,450);

 lstClientes = new ListView { Location = new Point(10,10), Size = new Size(460,380), View = View.Details, FullRowSelect = true };
 lstClientes.Columns.Add("ID",50);
 lstClientes.Columns.Add("Nombre",150);
 lstClientes.Columns.Add("Teléfono",120);
 lstClientes.Columns.Add("Dirección",140);
 lstClientes.SelectedIndexChanged += LstClientes_SelectedIndexChanged;

 var lblNombre = new Label { Text = "Nombre", Location = new Point(480,10) };
 txtNombre = new TextBox { Location = new Point(480,30), Width =180 };

 var lblTelefono = new Label { Text = "Teléfono", Location = new Point(480,60) };
 txtTelefono = new TextBox { Location = new Point(480,80), Width =180 };

 var lblDireccion = new Label { Text = "Dirección", Location = new Point(480,110) };
 txtDireccion = new TextBox { Location = new Point(480,130), Width =180 };

 btnAgregar = new Button { Text = "Agregar", Location = new Point(480,170), Width =85 };
 btnAgregar.Click += BtnAgregar_Click;

 btnEliminar = new Button { Text = "Eliminar", Location = new Point(575,170), Width =85, Enabled = false };
 btnEliminar.Click += BtnEliminar_Click;

 btnRefrescar = new Button { Text = "Refrescar", Location = new Point(480,210), Width =85 };
 btnRefrescar.Click += (s, e) => CargarClientes();

 btnLimpiar = new Button { Text = "Limpiar", Location = new Point(575,210), Width =85 };
 btnLimpiar.Click += (s, e) => LimpiarCampos();

 this.Controls.Add(lstClientes);
 this.Controls.Add(lblNombre);
 this.Controls.Add(txtNombre);
 this.Controls.Add(lblTelefono);
 this.Controls.Add(txtTelefono);
 this.Controls.Add(lblDireccion);
 this.Controls.Add(txtDireccion);
 this.Controls.Add(btnAgregar);
 this.Controls.Add(btnEliminar);
 this.Controls.Add(btnRefrescar);
 this.Controls.Add(btnLimpiar);
 }

 private void LstClientes_SelectedIndexChanged(object sender, EventArgs e)
 {
 bool sel = lstClientes.SelectedItems.Count >0;
 btnEliminar.Enabled = sel;
 if (sel)
 {
 var cliente = (ClienteModel)lstClientes.SelectedItems[0].Tag;
 txtNombre.Text = cliente.Nombre;
 txtTelefono.Text = cliente.Telefono;
 txtDireccion.Text = cliente.Direccion;
 }
 }

 private void CargarClientes()
 {
 lstClientes.Items.Clear();
 var lista = _controller.ObtenerClientes();
 foreach (var c in lista)
 {
 var item = new ListViewItem(c.ClienteId.ToString());
 item.SubItems.Add(c.Nombre);
 item.SubItems.Add(c.Telefono);
 item.SubItems.Add(c.Direccion);
 item.Tag = c;
 lstClientes.Items.Add(item);
 }
 }

 private bool Validar()
 {
 if (string.IsNullOrWhiteSpace(txtNombre.Text))
 {
 MessageBox.Show("Ingrese el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return false;
 }
 return true;
 }

 private void BtnAgregar_Click(object sender, EventArgs e)
 {
 if (!Validar()) return;
 var cliente = new ClienteModel
 {
 Nombre = txtNombre.Text.Trim(),
 Telefono = txtTelefono.Text.Trim(),
 Direccion = txtDireccion.Text.Trim()
 };

 if (_controller.AgregarCliente(cliente))
 {
 MessageBox.Show("Cliente agregado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCampos();
 CargarClientes();
 }
 else
 {
 MessageBox.Show("Error al agregar cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }

 private void BtnEliminar_Click(object sender, EventArgs e)
 {
 if (lstClientes.SelectedItems.Count ==0) return;
 var cliente = (ClienteModel)lstClientes.SelectedItems[0].Tag;
 var res = MessageBox.Show($"¿Eliminar cliente {cliente.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
 if (res == DialogResult.Yes)
 {
 if (_controller.EliminarCliente(cliente.ClienteId))
 {
 MessageBox.Show("Cliente eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCampos();
 CargarClientes();
 }
 else
 {
 MessageBox.Show("Error al eliminar cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }
 }

 private void LimpiarCampos()
 {
 txtNombre.Clear();
 txtTelefono.Clear();
 txtDireccion.Clear();
 lstClientes.SelectedItems.Clear();
 btnEliminar.Enabled = false;
 }
 }
}
