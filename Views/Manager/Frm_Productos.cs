using CRUD.Controllers;
using CRUD.Modelo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CRUD.Views.Manager
{
 public class Frm_Productos : Form
 {
 private ProductoController _controller = new ProductoController();
 private ListView lstProductos;
 private TextBox txtNombre;
 private TextBox txtPrecio;
 private TextBox txtStock;
 private Button btnAgregar;
 private Button btnEliminar;
 private Button btnRefrescar;
 private Button btnLimpiar;

 public Frm_Productos()
 {
 InitializeComponent();
 CargarProductos();
 }

 private void InitializeComponent()
 {
 this.Text = "Gestión de Productos";
 this.Size = new Size(800,500);

 lstProductos = new ListView { Location = new Point(10,10), Size = new Size(560,430), View = View.Details, FullRowSelect = true };
 lstProductos.Columns.Add("ID",50);
 lstProductos.Columns.Add("Nombre",220);
 lstProductos.Columns.Add("Precio",120);
 lstProductos.Columns.Add("Stock",120);
 lstProductos.SelectedIndexChanged += LstProductos_SelectedIndexChanged;

 var lblNombre = new Label { Text = "Nombre", Location = new Point(580,10) };
 txtNombre = new TextBox { Location = new Point(580,30), Width =200 };

 var lblPrecio = new Label { Text = "Precio", Location = new Point(580,60) };
 txtPrecio = new TextBox { Location = new Point(580,80), Width =200 };

 var lblStock = new Label { Text = "Stock", Location = new Point(580,110) };
 txtStock = new TextBox { Location = new Point(580,130), Width =200 };

 btnAgregar = new Button { Text = "Agregar", Location = new Point(580,170), Width =95 };
 btnAgregar.Click += BtnAgregar_Click;

 btnEliminar = new Button { Text = "Eliminar", Location = new Point(685,170), Width =95, Enabled = false };
 btnEliminar.Click += BtnEliminar_Click;

 btnRefrescar = new Button { Text = "Refrescar", Location = new Point(580,210), Width =95 };
 btnRefrescar.Click += (s, e) => CargarProductos();

 btnLimpiar = new Button { Text = "Limpiar", Location = new Point(685,210), Width =95 };
 btnLimpiar.Click += (s, e) => LimpiarCampos();

 this.Controls.Add(lstProductos);
 this.Controls.Add(lblNombre);
 this.Controls.Add(txtNombre);
 this.Controls.Add(lblPrecio);
 this.Controls.Add(txtPrecio);
 this.Controls.Add(lblStock);
 this.Controls.Add(txtStock);
 this.Controls.Add(btnAgregar);
 this.Controls.Add(btnEliminar);
 this.Controls.Add(btnRefrescar);
 this.Controls.Add(btnLimpiar);
 }

 private void LstProductos_SelectedIndexChanged(object sender, EventArgs e)
 {
 bool sel = lstProductos.SelectedItems.Count >0;
 btnEliminar.Enabled = sel;
 if (sel)
 {
 var producto = (ProductoModel)lstProductos.SelectedItems[0].Tag;
 txtNombre.Text = producto.Nombre;
 txtPrecio.Text = producto.Precio.ToString();
 txtStock.Text = producto.Stock.ToString();
 }
 }

 private void CargarProductos()
 {
 lstProductos.Items.Clear();
 var lista = _controller.ObtenerProductos();
 foreach (var p in lista)
 {
 var item = new ListViewItem(p.ProductoId.ToString());
 item.SubItems.Add(p.Nombre);
 item.SubItems.Add(p.Precio.ToString("0.00"));
 item.SubItems.Add(p.Stock.ToString());
 item.Tag = p;
 lstProductos.Items.Add(item);
 }
 }

 private bool Validar()
 {
 decimal precio;
 int stock;
 if (string.IsNullOrWhiteSpace(txtNombre.Text))
 {
 MessageBox.Show("Ingrese el nombre del producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return false;
 }
 if (!decimal.TryParse(txtPrecio.Text, out precio))
 {
 MessageBox.Show("Precio inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return false;
 }
 if (!int.TryParse(txtStock.Text, out stock))
 {
 MessageBox.Show("Stock inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return false;
 }
 return true;
 }

 private void BtnAgregar_Click(object sender, EventArgs e)
 {
 if (!Validar()) return;
 var producto = new ProductoModel
 {
 Nombre = txtNombre.Text.Trim(),
 Precio = decimal.Parse(txtPrecio.Text),
 Stock = int.Parse(txtStock.Text)
 };

 if (_controller.AgregarProducto(producto))
 {
 MessageBox.Show("Producto agregado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCampos();
 CargarProductos();
 }
 else
 {
 MessageBox.Show("Error al agregar producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }

 private void BtnEliminar_Click(object sender, EventArgs e)
 {
 if (lstProductos.SelectedItems.Count ==0) return;
 var producto = (ProductoModel)lstProductos.SelectedItems[0].Tag;
 var res = MessageBox.Show($"¿Eliminar producto {producto.Nombre}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
 if (res == DialogResult.Yes)
 {
 if (_controller.EliminarProducto(producto.ProductoId))
 {
 MessageBox.Show("Producto eliminado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
 LimpiarCampos();
 CargarProductos();
 }
 else
 {
 MessageBox.Show("Error al eliminar producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }
 }

 private void LimpiarCampos()
 {
 txtNombre.Clear();
 txtPrecio.Clear();
 txtStock.Clear();
 lstProductos.SelectedItems.Clear();
 btnEliminar.Enabled = false;
 }
 }
}
