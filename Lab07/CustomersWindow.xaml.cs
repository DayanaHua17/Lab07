using System;
using System.Windows;
using System.Windows.Controls;
using Business;
using Entity;

namespace Lab07Demo
{
    public partial class CustomersWindow : Window
    {
        private readonly BCustomer service = new BCustomer();
        private Customer? selected;

        public CustomersWindow() { InitializeComponent(); }

        private void Read_Click(object sender, RoutedEventArgs e)
            => GridCustomers.ItemsSource = service.Read();

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate(out var name, out var address, out var phone)) return;

            var c = new Customer { Name = name, Address = address, Phone = phone };
            try { service.Create(c); MessageBox.Show("Customer created."); Read_Click(null, null); Clear(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selected is null) { MessageBox.Show("Selecciona un cliente."); return; }
            if (!Validate(out var name, out var address, out var phone)) return;

            selected.Name = name; selected.Address = address; selected.Phone = phone;

            try
            {
                var rows = service.Update(selected);
                MessageBox.Show(rows > 0 ? "Customer updated." : "No se actualizó.");
                Read_Click(null, null); Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selected is null) { MessageBox.Show("Selecciona un cliente."); return; }
            if (MessageBox.Show($"¿Eliminar (lógico) el cliente {selected.CustomerID}?",
                                "Confirmar", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            try
            {
                var rows = service.Delete(selected.CustomerID);
                MessageBox.Show(rows > 0 ? "Customer deleted (soft)." : "No se eliminó.");
                Read_Click(null, null); Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void GridCustomers_SelectionChanged(object s, SelectionChangedEventArgs e)
        {
            selected = GridCustomers.SelectedItem as Customer;
            if (selected == null) return;
            txtName.Text = selected.Name;
            txtAddress.Text = selected.Address;
            txtPhone.Text = selected.Phone;
        }

        private bool Validate(out string name, out string address, out string phone)
        {
            name = txtName.Text.Trim();
            address = txtAddress.Text.Trim();
            phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(name)) { MessageBox.Show("Name es requerido."); return false; }
            if (string.IsNullOrWhiteSpace(address)) { MessageBox.Show("Address es requerido."); return false; }
            return true;
        }

        private void Clear()
        {
            txtName.Clear(); txtAddress.Clear(); txtPhone.Clear();
            selected = null; GridCustomers.SelectedItem = null;
        }
    }
}
