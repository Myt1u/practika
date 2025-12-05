using System.Windows;
using MosaicSystem.Core;
using MosaicSystem.Pages;
using MosaicSystem.Services;
using MosaicSystem.Auth;

namespace MosaicSystem
{
    public partial class MainWindow : Window
    {
        public DatabaseService DatabaseService { get; private set; }
        public NotificationService NotificationService { get; private set; }
        private readonly ProductionCalculator _calculator;
        private readonly UserSession _user;

        public MainWindow(UserSession user)
        {
            InitializeComponent();
            _user = user;

            var connectionString = "Server=adclg1;Database=mosaic_company;Trusted_Connection=True;TrustServerCertificate=True;";
            DatabaseService = new DatabaseService(connectionString);
            _calculator = new ProductionCalculator(connectionString);
            NotificationService = new NotificationService(DatabaseService);

            MainContentFrame.Navigate(new HomePage());

            if (_user.Role == UserRole.Analit)
            {
                EmployeesBtn.IsEnabled = false;
                EmployeesBtn.Visibility = Visibility.Collapsed;
            }
        }

        private void ProductsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ProductsPage(DatabaseService));
        }

        private void MaterialsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new MaterialsPage(DatabaseService));
        }

        private void ProductionBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ProductionPage(DatabaseService));
        }

        private void EmployeesBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new EmployeesPage(DatabaseService));
        }

        private void PartnersBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new PartnersPage(DatabaseService));
        }

        private void ReportsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new ReportsPage(DatabaseService));
        }

        private void CalculatorBtn_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(new CalculatorPage(_calculator));
        }
    }
}