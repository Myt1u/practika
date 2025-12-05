using System.Data;
using System.Windows;
using System.Windows.Controls;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class PartnersPage : Page
    {
        private readonly DatabaseService _databaseService;
        private DataRowView _selectedPartner;

        public PartnersPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            Loaded += PartnersPage_Loaded;
        }

        private void PartnersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPartners();
        }

        private void LoadPartners()
        {
            try
            {
                var partnersTable = _databaseService.GetPartners();
                PartnersDataGrid.ItemsSource = partnersTable.DefaultView;
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке партнеров: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PartnersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PartnersDataGrid.SelectedItem != null)
            {
                _selectedPartner = (DataRowView)PartnersDataGrid.SelectedItem;
            }
        }

        private void AddPartnerBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал добавления партнера будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditPartnerBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал редактирования партнера будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RatingDiscountsBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал расчета рейтингов и скидок будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void RequestsBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал приема и обработки заявок от партнеров будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OffersBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования коммерческих предложений будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void SalesReportsBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функционал формирования отчетов для аналитики продаж будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}