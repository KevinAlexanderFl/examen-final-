using CRUD.Controllers;
using CRUD.Modelo;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace CRUD.Views.Manager
{
 public class Frm_Ventas : Form
 {
 private VentaController _controller = new VentaController();
 private ClienteController _clienteController = new ClienteController();
 private ProductoController _productoController = new ProductoController();

 private ListView lstVentas;
 private ComboBox cboClientes;
 private ComboBox cboProductos;
 private DateTimePicker dtpFecha;
 private NumericUpDown nudCantidad;
 private Button btnAgregar;
 private Button btnEliminar;
 private Button btnRefrescar;

 public Frm_Ventas()
 {
 InitializeComponent();
 CargarCombos();
 CargarVentas();
 }

 private void InitializeComponent()
 {
 this.Text = "Registro de Ventas";
 this.Size = new Size(900,500);

 lstVentas = new ListView { Location = new Point(10,10), Size = new Size(600,420), View = View.Details, FullRowSelect = true };
 lstVentas.Columns.Add("ID",60);
 lstVentas.Columns.Add("Cliente",180);
 lstVentas.Columns.Add("Producto",180);
 lstVentas.Columns.Add("Fecha",140);
 lstVentas.Columns.Add("Cantidad",80);
 lstVentas.SelectedIndexChanged += LstVentas_SelectedIndexChanged;

 var lblCliente = new Label { Text = "Cliente", Location = new Point(620,10) };
 cboClientes = new ComboBox { Location = new Point(620,30), Width =240, DropDownStyle = ComboBoxStyle.DropDownList };

 var lblProducto = new Label { Text = "Producto", Location = new Point(620,70) };
 cboProductos = new ComboBox { Location = new Point(620,90), Width =240, DropDownStyle = ComboBoxStyle.DropDownList };

 var lblFecha = new Label { Text = "Fecha", Location = new Point(620,130) };
 dtpFecha = new DateTimePicker { Location = new Point(620,150), Width =240 };

 var lblCantidad = new Label { Text = "Cantidad", Location = new Point(620,190) };
 nudCantidad = new NumericUpDown { Location = new Point(620,210), Width =100, Minimum =1, Maximum =1000, Value =1 };

 btnAgregar = new Button { Text = "Registrar Venta", Location = new Point(620,250), Width =120 };
 btnAgregar.Click += BtnAgregar_Click;

 btnEliminar = new Button { Text = "Eliminar Venta", Location = new Point(750,250), Width =110, Enabled = false };
 btnEliminar.Click += BtnEliminar_Click;

 btnRefrescar = new Button { Text = "Refrescar", Location = new Point(620,290), Width =120 };
 btnRefrescar.Click += (s, e) => CargarVentas();

 this.Controls.Add(lstVentas);
 this.Controls.Add(lblCliente);
 this.Controls.Add(cboClientes);
 this.Controls.Add(lblProducto);
 this.Controls.Add(cboProductos);
 this.Controls.Add(lblFecha);
 this.Controls.Add(dtpFecha);
 this.Controls.Add(lblCantidad);
 this.Controls.Add(nudCantidad);
 this.Controls.Add(btnAgregar);
 this.Controls.Add(btnEliminar);
 this.Controls.Add(btnRefrescar);
 }

 private void LstVentas_SelectedIndexChanged(object sender, EventArgs e)
 {
 bool sel = lstVentas.SelectedItems.Count >0;
 btnEliminar.Enabled = sel;
 }

 private void CargarCombos()
 {
 cboClientes.Items.Clear();
 cboProductos.Items.Clear();
 var clientes = _clienteController.ObtenerClientes();
 foreach (var c in clientes)
 {
 cboClientes.Items.Add(new ComboItem { Id = c.ClienteId, Texto = c.Nombre });
 }
 var productos = _productoController.ObtenerProductos();
 foreach (var p in productos)
 {
 cboProductos.Items.Add(new ComboItem { Id = p.ProductoId, Texto = p.Nombre });
 }
 if (cboClientes.Items.Count>0) cboClientes.SelectedIndex =0;
 if (cboProductos.Items.Count>0) cboProductos.SelectedIndex =0;
 }

 private void CargarVentas()
 {
 lstVentas.Items.Clear();
 var lista = _controller.ObtenerVentas();
 foreach (var v in lista)
 {
 var cliente = _clienteController.ObtenerClientes().FirstOrDefault(c => c.ClienteId == v.ClienteId);
 var producto = _productoController.ObtenerProductos().FirstOrDefault(p => p.ProductoId == v.ProductoId);
 var item = new ListViewItem(v.VentaId.ToString());
 item.SubItems.Add(cliente != null ? cliente.Nombre : "-" );
 item.SubItems.Add(producto != null ? producto.Nombre : "-" );
 item.SubItems.Add(v.Fecha.ToString("yyyy-MM-dd"));
 item.SubItems.Add(v.Cantidad.ToString());
 item.Tag = v;
 lstVentas.Items.Add(item);
 }
 }

 private void BtnAgregar_Click(object sender, EventArgs e)
 {
 if (cboClientes.SelectedItem == null || cboProductos.SelectedItem == null)
 {
 MessageBox.Show("Seleccione cliente y producto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
 return;
 }
 var clienteItem = (ComboItem)cboClientes.SelectedItem;
 var productoItem = (ComboItem)cboProductos.SelectedItem;
 var venta = new VentaModel
 {
 ClienteId = clienteItem.Id,
 ProductoId = productoItem.Id,
 Fecha = dtpFecha.Value,
 Cantidad = (int)nudCantidad.Value
 };
 if (_controller.AgregarVenta(venta))
 {
 MessageBox.Show("Venta registrada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
 CargarVentas();
 }
 else
 {
 MessageBox.Show("Error al registrar venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }

 private void BtnEliminar_Click(object sender, EventArgs e)
 {
 if (lstVentas.SelectedItems.Count ==0) return;
 var venta = (VentaModel)lstVentas.SelectedItems[0].Tag;
 var res = MessageBox.Show($"¿Eliminar venta {venta.VentaId}?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
 if (res == DialogResult.Yes)
 {
 if (_controller.EliminarVenta(venta.VentaId))
 {
 MessageBox.Show("Venta eliminada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
 CargarVentas();
 }
 else
 {
 MessageBox.Show("Error al eliminar venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
 }
 }
 }

 private class ComboItem
 {
 public int Id { get; set; }
 public string Texto { get; set; }
 public override string ToString() => Texto;
 }
 }
}
