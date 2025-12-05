using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class ReportsPage : Page
    {
        private readonly DatabaseService _databaseService;
        private readonly List<ReportOption> _reportOptions;
        private DataTable _currentReport;

        public ReportsPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            _reportOptions = BuildReportOptions();
            ReportTypeComboBox.ItemsSource = _reportOptions;
            ReportTypeComboBox.DisplayMemberPath = nameof(ReportOption.Title);
            ReportTypeComboBox.SelectedIndex = 0;
            UpdateFiltersState();
        }

        private List<ReportOption> BuildReportOptions()
        {
            return new List<ReportOption>
            {
                new ReportOption(ReportType.ProductionOrders, "Производственные заказы", true),
                new ReportOption(ReportType.MaterialsStock, "Остатки материалов", false),
                new ReportOption(ReportType.SalesByPartner, "Продажи по партнерам", true),
                new ReportOption(ReportType.WarehouseOperations, "Движение материалов (склад)", true)
            };
        }

        private void ReportTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateFiltersState();
            ClearReport();
        }

        private void UpdateFiltersState()
        {
            if (ReportTypeComboBox.SelectedItem is not ReportOption option)
            {
                StartDatePicker.IsEnabled = false;
                EndDatePicker.IsEnabled = false;
                return;
            }

            StartDatePicker.IsEnabled = option.SupportsPeriod;
            EndDatePicker.IsEnabled = option.SupportsPeriod;

            if (!option.SupportsPeriod)
            {
                StartDatePicker.SelectedDate = null;
                EndDatePicker.SelectedDate = null;
            }
        }

        private void GenerateReportBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ReportTypeComboBox.SelectedItem is not ReportOption option)
            {
                MessageBox.Show("Пожалуйста, выберите тип отчета.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (option.SupportsPeriod &&
                StartDatePicker.SelectedDate is DateTime start &&
                EndDatePicker.SelectedDate is DateTime end &&
                start > end)
            {
                MessageBox.Show("Дата начала периода не может быть больше даты окончания.", "Некорректный период", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Cursor = System.Windows.Input.Cursors.Wait;
                var startDate = StartDatePicker.SelectedDate;
                var endDate = EndDatePicker.SelectedDate?.AddDays(1).AddTicks(-1); // включительно

                _currentReport = GetReport(option, startDate, endDate);
                ReportDataGrid.ItemsSource = _currentReport?.DefaultView;

                ReportTitleTextBlock.Text = option.Title;
                UpdateSummary(option);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при формировании отчета: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Cursor = System.Windows.Input.Cursors.Arrow;
            }
        }

        private DataTable GetReport(ReportOption option, DateTime? startDate, DateTime? endDate)
        {
            return option.Type switch
            {
                ReportType.ProductionOrders => _databaseService.GetProductionOrdersReport(startDate, endDate),
                ReportType.MaterialsStock => _databaseService.GetMaterialsStockReport(),
                ReportType.SalesByPartner => _databaseService.GetSalesByPartnerReport(startDate, endDate),
                ReportType.WarehouseOperations => _databaseService.GetWarehouseOperationsReport(startDate, endDate),
                _ => throw new NotSupportedException("Неизвестный тип отчета")
            };
        }

        private void UpdateSummary(ReportOption option)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                ReportSummaryTextBlock.Text = "Данные отсутствуют.";
                return;
            }

            var rows = _currentReport.Rows.Count;
            string summary = $"Строк: {rows}";

            if (_currentReport.Columns.Contains("TotalAmount"))
            {
                decimal total = _currentReport.AsEnumerable()
                    .Where(r => r["TotalAmount"] != DBNull.Value)
                    .Sum(r => Convert.ToDecimal(r["TotalAmount"]));
                summary += $", сумма: {total:C2}";
            }

            if (_currentReport.Columns.Contains("StockQty") && _currentReport.Columns.Contains("MinStock"))
            {
                int critical = _currentReport.AsEnumerable()
                    .Count(r => r["StockStatus"]?.ToString()?.StartsWith("Ниже") == true);
                summary += $", критичных позиций: {critical}";
            }

            ReportSummaryTextBlock.Text = summary;
        }

        private void ClearReport()
        {
            _currentReport = null;
            ReportDataGrid.ItemsSource = null;
            ReportSummaryTextBlock.Text = "Нет данных";
            ReportTitleTextBlock.Text = "Выберите отчет";
        }

        private void ExportToCsvBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv",
                FileName = $"{ReportTitleTextBlock.Text}_{DateTime.Now:yyyyMMddHHmm}.csv"
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                using var writer = new StreamWriter(dialog.FileName, false, System.Text.Encoding.UTF8);

                // Заголовки
                var columnNames = _currentReport.Columns.Cast<DataColumn>().Select(c => c.ColumnName);
                writer.WriteLine(string.Join(";", columnNames));

                // Данные
                foreach (DataRow row in _currentReport.Rows)
                {
                    var values = row.ItemArray.Select(v => v?.ToString()?.Replace(";", ","));
                    writer.WriteLine(string.Join(";", values));
                }

                MessageBox.Show("Файл успешно сохранен.", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PrintReportBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReport == null || _currentReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для печати.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                printDialog.PrintVisual(ReportDataGrid, $"Отчет: {ReportTitleTextBlock.Text}");
            }
        }

        private class ReportOption
        {
            public ReportOption(ReportType type, string title, bool supportsPeriod)
            {
                Type = type;
                Title = title;
                SupportsPeriod = supportsPeriod;
            }

            public ReportType Type { get; }
            public string Title { get; }
            public bool SupportsPeriod { get; }
        }

        private enum ReportType
        {
            ProductionOrders,
            MaterialsStock,
            SalesByPartner,
            WarehouseOperations
        }
    }
}