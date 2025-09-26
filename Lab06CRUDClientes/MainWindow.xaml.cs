using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;


namespace Lab06CRUDClientes
{
    public partial class MainWindow : Window
    {
        private string connectionString =
            "Data Source=LAB1502-020\\SQLEXPRESS;" +
            "Initial Catalog=NeptunoDBB;" +
            "User ID=aquino;" +
            "Password=123456;" +
            "TrustServerCertificate=True;";

        public MainWindow()
        {
            InitializeComponent();
            ListarClientes();
        }

        // Clase para mapear los datos del cliente
        public class Cliente
        {
            public string idCliente { get; set; }
            public string NombreCompañia { get; set; }
            public string NombreContacto { get; set; }
            public string CargoContacto { get; set; }
            public string Direccion { get; set; }
            public string Ciudad { get; set; }
            public string Region { get; set; }
            public string CodPostal { get; set; }
            public string Pais { get; set; }
            public string Telefono { get; set; }
            public string Fax { get; set; }
        }

        // Método para listar clientes usando SqlDataReader
        private void ListarClientes()
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("dbo.ListarClientes", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Cliente c = new Cliente()
                            {
                                idCliente = reader.GetString(reader.GetOrdinal("idCliente")),
                                NombreCompañia = reader.GetString(reader.GetOrdinal("NombreCompañia")),
                                NombreContacto = reader.GetString(reader.GetOrdinal("NombreContacto")),
                                CargoContacto = reader.GetString(reader.GetOrdinal("CargoContacto")),
                                Direccion = reader.GetString(reader.GetOrdinal("Direccion")),
                                Ciudad = reader.GetString(reader.GetOrdinal("Ciudad")),
                                Region = reader.IsDBNull(reader.GetOrdinal("Region")) ? null : reader.GetString(reader.GetOrdinal("Region")),
                                CodPostal = reader.IsDBNull(reader.GetOrdinal("CodPostal")) ? null : reader.GetString(reader.GetOrdinal("CodPostal")),
                                Pais = reader.GetString(reader.GetOrdinal("Pais")),
                                Telefono = reader.GetString(reader.GetOrdinal("Telefono")),
                                Fax = reader.IsDBNull(reader.GetOrdinal("Fax")) ? null : reader.GetString(reader.GetOrdinal("Fax"))
                            };
                            lista.Add(c);
                        }
                    }
                }
            }

            dgClientes.ItemsSource = lista;
        }

        // Crear Cliente
        private void BtnCrear_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("dbo.CrearCliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idCliente", txtIdCliente.Text);
                    cmd.Parameters.AddWithValue("@NombreCompañia", txtNombreCompania.Text);
                    cmd.Parameters.AddWithValue("@NombreContacto", txtNombreContacto.Text);
                    cmd.Parameters.AddWithValue("@CargoContacto", txtCargoContacto.Text);
                    cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@Ciudad", txtCiudad.Text);
                    cmd.Parameters.AddWithValue("@Region", txtRegion.Text);
                    cmd.Parameters.AddWithValue("@CodPostal", txtCodPostal.Text);
                    cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@Fax", txtFax.Text);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Cliente creado con éxito.");
                        ListarClientes();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("Error al crear cliente.");
                    }
                }
            }
        }

        // Actualizar Cliente
        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdCliente.Text))
            {
                MessageBox.Show("Seleccione un cliente para actualizar.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("dbo.ActualizarCliente", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@idCliente", (txtIdCliente.Text));
                    cmd.Parameters.AddWithValue("@NombreCompañia", txtNombreCompania.Text);
                    cmd.Parameters.AddWithValue("@NombreContacto", txtNombreContacto.Text);
                    cmd.Parameters.AddWithValue("@CargoContacto", txtCargoContacto.Text);
                    cmd.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@Ciudad", txtCiudad.Text);
                    cmd.Parameters.AddWithValue("@Region", txtRegion.Text);
                    cmd.Parameters.AddWithValue("@CodPostal", txtCodPostal.Text);
                    cmd.Parameters.AddWithValue("@Pais", txtPais.Text);
                    cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@Fax", txtFax.Text);

                    int filas = cmd.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Cliente actualizado con éxito.");
                        ListarClientes();
                        LimpiarCampos();
                    }
                    else
                    {
                        MessageBox.Show("Error al actualizar cliente.");
                    }
                }
            }
        }

        // Eliminar Cliente
        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdCliente.Text))
            {
                MessageBox.Show("Seleccione un cliente para eliminar.");
                return;
            }

            var resultado = MessageBox.Show("¿Está seguro que desea eliminar este cliente?", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("dbo.EliminarCliente", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@idCliente", int.Parse(txtIdCliente.Text));

                        int filas = cmd.ExecuteNonQuery();

                        if (filas > 0)
                        {
                            MessageBox.Show("Cliente eliminado con éxito.");
                            ListarClientes();
                            LimpiarCampos();
                        }
                        else
                        {
                            MessageBox.Show("Error al eliminar cliente.");
                        }
                    }
                }
            }
        }

        // Limpiar campos
        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtIdCliente.Text = "";
            txtNombreCompania.Text = "";
            txtNombreContacto.Text = "";
            txtCargoContacto.Text = "";
            txtDireccion.Text = "";
            txtCiudad.Text = "";
            txtRegion.Text = "";
            txtCodPostal.Text = "";
            txtPais.Text = "";
            txtTelefono.Text = "";
            txtFax.Text = "";
            dgClientes.UnselectAll();
        }

        // Cuando seleccionas un cliente en el DataGrid, cargar datos en formulario para editar
        private void dgClientes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente cliente)
            {
                txtIdCliente.Text = cliente.idCliente;               
                txtNombreCompania.Text = cliente.NombreCompañia;
                txtNombreContacto.Text = cliente.NombreContacto;
                txtCargoContacto.Text = cliente.CargoContacto;
                txtDireccion.Text = cliente.Direccion;
                txtCiudad.Text = cliente.Ciudad;
                txtRegion.Text = cliente.Region;
                txtCodPostal.Text = cliente.CodPostal;
                txtPais.Text = cliente.Pais;
                txtTelefono.Text = cliente.Telefono;
                txtFax.Text = cliente.Fax;
            }
        }
    }
}