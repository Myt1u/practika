using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using MosaicSystem.Models;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class SuppliersPage : Page
    {
        private readonly DatabaseService _databaseService;
        private int _selectedMaterialId = -1;

        public SuppliersPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            Loaded += SuppliersPage_Loaded;
        }

        private void SuppliersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            try
            {
                var materialsTable = _databaseService.GetMaterials();
                MaterialsComboBox.ItemsSource = materialsTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке материалов: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MaterialsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MaterialsComboBox.SelectedItem != null)
            {
                DataRowView selectedRow = (DataRowView)MaterialsComboBox.SelectedItem;
                _selectedMaterialId = Convert.ToInt32(selectedRow["MaterialID"]);
                LoadSuppliers(_selectedMaterialId);
            }
        }

        private void LoadSuppliers(int materialId)
        {
            try
            {
                var suppliersTable = _databaseService.GetSuppliersForMaterial(materialId);

                if (suppliersTable.Rows.Count == 0)
                {
                    suppliersTable = _databaseService.GetAllSuppliers();
                }

                List<SupplierViewModel> suppliers = new List<SupplierViewModel>();
                foreach (DataRow row in suppliersTable.Rows)
                {
                    suppliers.Add(new SupplierViewModel
                    {
                        SupplierName = row["SupplierName"].ToString(),
                        SupplierType = row["SupplierType"].ToString(),
                        ContactInfo = row["ContactInfo"].ToString(),
                        Rating = row["Rating"] != DBNull.Value ? Convert.ToInt32(row["Rating"]) : (int?)null
                    });
                }

                SuppliersDataGrid.ItemsSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке поставщиков: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedMaterialId > 0)
            {
                LoadSuppliers(_selectedMaterialId);
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите материал для просмотра поставщиков.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CloseBtn_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Невозможно вернуться назад.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}