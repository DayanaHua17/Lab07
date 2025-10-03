using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Business;
using Entity;

namespace Lab07Demo
{
    public partial class MainWindow : Window
    {
        private readonly BProduct business = new BProduct();
        private Product? selected; // item seleccionado en la grilla

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            var products = business.Read();
            ItemsDataGrid.ItemsSource = products;
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInputs(out var name, out var price, out var stock)) return;

            var product = new Product { Name = name, Price = price, Stock = stock };
            try
            {
                business.Create(product);
                MessageBox.Show("Product created.");
                Read_Click(null, null); // refresca
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Create error: {ex.Message}");
            }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selected is null)
            {
                MessageBox.Show("Selecciona un producto de la tabla.");
                return;
            }
            if (!ValidateInputs(out var name, out var price, out var stock)) return;

            selected.Name = name;
            selected.Price = price;
            selected.Stock = stock;

            try
            {
                var rows = business.Update(selected);
                if (rows > 0)
                {
                    MessageBox.Show("Product updated.");
                    Read_Click(null, null);
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("No se actualizó (¿producto inactivo?).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update error: {ex.Message}");
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selected is null)
            {
                MessageBox.Show("Selecciona un producto de la tabla.");
                return;
            }

            if (MessageBox.Show($"¿Eliminar (lógico) el producto {selected.ProductID}?",
                                "Confirmar", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            try
            {
                var rows = business.Delete(selected.ProductID);
                if (rows > 0)
                {
                    MessageBox.Show("Product deleted (soft delete).");
                    Read_Click(null, null);
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("No se eliminó (¿ya estaba inactivo?).");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete error: {ex.Message}");
            }
        }

        private void ItemsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selected = ItemsDataGrid.SelectedItem as Product;
            if (selected == null) return;

            // llena los campos para editar
            txtName.Text = selected.Name;
            txtPrice.Text = selected.Price.ToString(CultureInfo.InvariantCulture);
            txtStock.Text = selected.Stock.ToString();
        }

        // Helpers
        private bool ValidateInputs(out string name, out decimal price, out int stock)
        {
            name = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Name es requerido.");
                price = default; stock = default; return false;
            }
            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out price))
            {
                MessageBox.Show("Price inválido.");
                stock = default; return false;
            }
            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Stock inválido.");
                return false;
            }
            return true;
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            selected = null;
            ItemsDataGrid.SelectedItem = null;
        }
    }
}
