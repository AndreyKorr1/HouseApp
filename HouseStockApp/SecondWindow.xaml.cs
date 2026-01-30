using HouseStockApp;
using HouseStockApp.Pages;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace HouseStockApp
{
    public partial class SecondWindow : Window
    {
        private HouseStockDBEntities _context;
        public SecondWindow()
        {
            InitializeComponent();
            LoadRequests();
        }


        private void LoadRequests()
        {
            try
            {
                _context = new HouseStockDBEntities();
                var requests = _context.Requests
                    .Include("Apartment.House")
                    .Include("Employee")
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();

                //RequestsListView.ItemsSource = requests;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить список заявок.\n\nОшибка: {ex.Message}",
                    "Ошибка загрузки",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
        // Обработчик клика по кнопке
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToSelectedWindow();
        }

        // Метод для навигации к выбранному окну
        private void NavigateToSelectedWindow()
        {
            if (WindowSelector.SelectedItem is ComboBoxItem selectedItem)
            {
                string windowType = selectedItem.Tag?.ToString();

                switch (windowType)
                {
                    case "Admin":
                        OpenWindow(new MainWindow());
                        break;

                    case "Zil":
                        var editPage = new Pages.RequestEditPage(_context, null);
                        if (editPage.ShowDialog() == true)
                        {
                            LoadRequests();
                        }

                        break;

                    default:
                        MessageBox.Show("Выберите роль для перехода", "Предупреждение",
                                      MessageBoxButton.OK, MessageBoxImage.Warning);
                        break;
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите роль из списка", "Предупреждение",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Общий метод для открытия окна
        private void OpenWindow(Window windowToOpen)
        {
            try
            {
                windowToOpen.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}