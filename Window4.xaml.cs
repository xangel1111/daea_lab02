using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Lógica de interacción para Window4.xaml
    /// </summary>
    public partial class Window4 : Window
    {
        public Window4()
        {
            InitializeComponent();
        }

        private void BtnGrabar_Click(object sender, RoutedEventArgs e)
        {
            string modelo = txtModelo.Text.Trim();
            string placa = txtPlaca.Text.Trim();
            string precio = txtPrecio.Text.Trim();

            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(placa) || string.IsNullOrEmpty(precio))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string entrada = $"Modelo: {modelo}, Placa: {placa}, Precio: {precio}";
            listaVehiculos.Items.Add(entrada);

            // Limpiar campos
            txtModelo.Clear();
            txtPlaca.Clear();
            txtPrecio.Clear();
        }
    }
}
