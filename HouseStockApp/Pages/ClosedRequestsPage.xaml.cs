using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace HouseStockApp.Pages
{
    public partial class ClosedRequestsPage : Window
    {
        private readonly HouseStockDBEntities _context;

        // Initialize collections for Original list to filter from
        private System.Collections.Generic.List<Request> _allClosedRequests;

        public ClosedRequestsPage(HouseStockDBEntities context)
        {
            InitializeComponent();
            _context = context ?? throw new ArgumentNullException(nameof(context));
            LoadClosedRequests();
        }

        private void LoadClosedRequests()
        {
            try
            {
                _allClosedRequests = _context.Requests
                    .Where(r => r.Status == "Заявка закрыта")
                    .Include(r => r.Apartment.House)
                    .Include(r => r.Employee)
                    .OrderByDescending(r => r.UpdatedAt)
                    .ThenByDescending(r => r.CreatedAt)
                    .ToList();

                RequestsListView.ItemsSource = _allClosedRequests;
                
                LoadFilterData();

                if (_allClosedRequests.Count == 0)
                {
                    MessageBox.Show("Закрытых заявок не найдено.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить список закрытых заявок.\n\nОшибка: {ex.Message}",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private void LoadFilterData()
        {
            // Employees
            var employees = _allClosedRequests
                .Select(r => r.Employee)
                .Where(e => e != null)
                .GroupBy(e => e.EmployeeId)
                .Select(g => g.FirstOrDefault())
                .OrderBy(e => e.FullName)
                .ToList();
            
            EmployeeFilterComboBox.ItemsSource = employees;
            EmployeeFilterComboBox.DisplayMemberPath = "FullName"; // Assuming FullName property exists or use a converter/ToString override if needed. Using FullName based on binding.

            // Addresses
            var addresses = _allClosedRequests
                .Select(r => r.Apartment.House.Address)
                .Distinct()
                .OrderBy(a => a)
                .ToList();

            AddressFilterComboBox.ItemsSource = addresses;
        }

        private void OnFilterChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void OnResetFiltersClick(object sender, RoutedEventArgs e)
        {
            EmployeeFilterComboBox.SelectedIndex = -1;
            AddressFilterComboBox.SelectedIndex = -1;
            DateFilterComboBox.SelectedIndex = 0; // "Все время"
            
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allClosedRequests == null) return;

            var filtered = _allClosedRequests.AsEnumerable();

            // Employee Filter
            if (EmployeeFilterComboBox.SelectedItem is Employee selectedEmployee)
            {
                filtered = filtered.Where(r => r.EmployeeId == selectedEmployee.EmployeeId);
            }

            // Address Filter
            if (AddressFilterComboBox.SelectedItem is string selectedAddress)
            {
                filtered = filtered.Where(r => r.Apartment.House.Address == selectedAddress);
            }

            // Date Sorting
            // Index 0: Newest First, 1: Oldest First
            if (DateFilterComboBox.SelectedIndex == 1)
            {
                filtered = filtered.OrderBy(r => r.UpdatedAt).ThenBy(r => r.CreatedAt);
            }
            else
            {
                filtered = filtered.OrderByDescending(r => r.UpdatedAt).ThenByDescending(r => r.CreatedAt);
            }

            RequestsListView.ItemsSource = filtered.ToList();
        }

        private void OnBackClick(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
