using System;
using System.Linq;
using System.Windows;

namespace HouseStockApp
{
    public partial class MainWindow : Window
    {
        private HouseStockDBEntities _context;

        public MainWindow()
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

                RequestsListView.ItemsSource = requests;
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

        private void OnAddRequestClick(object sender, RoutedEventArgs e)
        {
            var editPage = new Pages.RequestEditPage(_context, null);
            if (editPage.ShowDialog() == true)
            {
                LoadRequests();
            }
        }

        private void RequestsListView_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (RequestsListView.SelectedItem is Request selectedRequest)
            {
                var editPage = new Pages.RequestEditPage(_context, selectedRequest);
                if (editPage.ShowDialog() == true)
                {
                    LoadRequests();
                }
            }
        }

        private void OnDeleteRequestClick(object sender, RoutedEventArgs e)
        {
            if (RequestsListView.SelectedItem is Request request)
            {
                var result = MessageBox.Show(
                    $"Удалить заявку от {request.ApplicantName} по адресу {request.Apartment.House.Address}, кв. {request.Apartment.ApartmentNumber}?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _context.Requests.Remove(request);
                        _context.SaveChanges();
                        LoadRequests();
                        MessageBox.Show("Заявка успешно удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            $"Не удалось удалить заявку.\n\nОшибка: {ex.Message}",
                            "Ошибка удаления",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите заявку для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            // Создаем новое окно
            SecondWindow secondWindow = new SecondWindow();

            // Показываем новое окно
            secondWindow.Show();

            // Закрываем текущее окно
            this.Close();
        }

        private void OnHistoryByAddressClick(object sender, RoutedEventArgs e)
        {
            if (RequestsListView.SelectedItem is Request request)
            {
                var address = request.Apartment.House.Address;
                var historyPage = new Pages.HistoryByAddressPage(_context, address);
                historyPage.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заявку, чтобы посмотреть историю по адресу.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnHistoryByEmployeeClick(object sender, RoutedEventArgs e)
        {
            if (RequestsListView.SelectedItem is Request request && request.Employee != null)
            {
                var historyPage = new Pages.HistoryByEmployeePage(_context, request.EmployeeId.Value);
                historyPage.ShowDialog();
            }
            else
            {
                MessageBox.Show("Выберите заявку с назначенным исполнителем.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnViewAddressesClick(object sender, RoutedEventArgs e)
        {
            var addressesPage = new Pages.AddressesPage(_context);
            addressesPage.ShowDialog();
        }

        private void OnViewEmployeesClick(object sender, RoutedEventArgs e)
        {
            var employeesPage = new Pages.EmployeesPage(_context);
            employeesPage.ShowDialog();
        }

        private void OnShowClosedRequestsClick(object sender, RoutedEventArgs e)
        {
            var closedRequestsPage = new Pages.ClosedRequestsPage(_context);
            closedRequestsPage.ShowDialog();
        }

        protected override void OnClosed(EventArgs e)
        {
            _context?.Dispose();
            base.OnClosed(e);
        }
    }
}
