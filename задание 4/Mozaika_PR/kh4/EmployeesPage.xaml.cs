using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;
using MosaicSystem.Services;

namespace MosaicSystem.Pages
{
    public partial class EmployeesPage : Page
    {
        private readonly DatabaseService _databaseService;
        private DataRowView _selectedEmployee;

        public EmployeesPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            Loaded += EmployeesPage_Loaded;
        }

        private void EmployeesPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                var employeesTable = _databaseService.GetEmployees();
                EmployeesDataGrid.ItemsSource = employeesTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сотрудников: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EmployeesDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EmployeesDataGrid.SelectedItem != null)
            {
                _selectedEmployee = (DataRowView)EmployeesDataGrid.SelectedItem;
            }
        }

        private void AddEmployeeBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Добавление нового сотрудника",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20, 20, 20, 20) };

            var header = new TextBlock
            {
                Text = "Добавление нового сотрудника",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            for (int i = 0; i < 8; i++)
            {
                formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            AddFormRow(formGrid, 0, "ФИО:", out TextBox fullNameTextBox);
            AddFormRow(formGrid, 1, "Дата рождения:", out DatePicker birthDatePicker);
            AddFormRow(formGrid, 2, "Должность:", out TextBox positionTextBox);
            AddFormRow(formGrid, 3, "Паспортные данные:", out TextBox passportTextBox, true);
            AddFormRow(formGrid, 4, "Банковские реквизиты:", out TextBox bankDetailsTextBox, true);
            AddFormRow(formGrid, 5, "Семейное положение:", out TextBox familyStatusTextBox);
            AddFormRow(formGrid, 6, "Состояние здоровья:", out TextBox healthTextBox);
            AddFormRow(formGrid, 7, "Дата приема:", out DatePicker hireDatePicker);

            birthDatePicker.SelectedDate = DateTime.Today.AddYears(-30);
            hireDatePicker.SelectedDate = DateTime.Today;
            healthTextBox.Text = "Здоров";

            var saveButton = new Button
            {
                Content = "Сохранить",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,  // Выравнивание по низу
                Margin = new Thickness(0, 0, 10, 10),  // Убрали верхний отступ, добавили правый и нижний
                Width = 100,  // Уменьшенная ширина
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(10, 4, 10, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };
            saveButton.Click += (s, ev) => SaveEmployee(
                fullNameTextBox,
                birthDatePicker,
                positionTextBox,
                passportTextBox,
                bankDetailsTextBox,
                familyStatusTextBox,
                healthTextBox,
                hireDatePicker,
                window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 13);

            window.Content = grid;
            window.ShowDialog();
            LoadEmployees();
        }

        private void EditEmployeeBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для редактирования.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = "Редактирование сотрудника",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20, 20, 20, 20) };

            var header = new TextBlock
            {
                Text = $"Редактирование сотрудника: {_selectedEmployee["FullName"]}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            for (int i = 0; i < 8; i++)
            {
                formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            }

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            AddFormRow(formGrid, 0, "ФИО:", out TextBox fullNameTextBox);
            AddFormRow(formGrid, 1, "Дата рождения:", out DatePicker birthDatePicker);
            AddFormRow(formGrid, 2, "Должность:", out TextBox positionTextBox);
            AddFormRow(formGrid, 3, "Паспортные данные:", out TextBox passportTextBox, true);
            AddFormRow(formGrid, 4, "Банковские реквизиты:", out TextBox bankDetailsTextBox, true);
            AddFormRow(formGrid, 5, "Семейное положение:", out TextBox familyStatusTextBox);
            AddFormRow(formGrid, 6, "Состояние здоровья:", out TextBox healthTextBox);
            AddFormRow(formGrid, 7, "Дата приема:", out DatePicker hireDatePicker);

            fullNameTextBox.Text = _selectedEmployee["FullName"].ToString();
            birthDatePicker.SelectedDate = Convert.ToDateTime(_selectedEmployee["BirthDate"]);
            positionTextBox.Text = _selectedEmployee["Position"].ToString();
            passportTextBox.Text = _selectedEmployee["Passport"].ToString();
            bankDetailsTextBox.Text = _selectedEmployee["BankDetails"].ToString();
            familyStatusTextBox.Text = _selectedEmployee["FamilyStatus"].ToString();
            healthTextBox.Text = _selectedEmployee["HealthStatus"].ToString();
            hireDatePicker.SelectedDate = Convert.ToDateTime(_selectedEmployee["HireDate"]);

            var saveButton = new Button
            {
                Content = "Сохранить изменения",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,  // Выравнивание по низу
                Margin = new Thickness(0, 0, 10, 10),  // Убрали верхний отступ, добавили правый и нижний
                Width = 150,  // Уменьшенная ширина
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(10, 4, 10, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };
            saveButton.Click += (s, ev) => UpdateEmployee(
                _selectedEmployee,
                fullNameTextBox,
                birthDatePicker,
                positionTextBox,
                passportTextBox,
                bankDetailsTextBox,
                familyStatusTextBox,
                healthTextBox,
                hireDatePicker,
                window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 11);

            window.Content = grid;
            window.ShowDialog();
            LoadEmployees();
        }

        private void DocumentsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для просмотра документов.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = $"Кадровые документы: {_selectedEmployee["FullName"]}",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20, 20, 20, 20) };

            var header = new TextBlock
            {
                Text = $"Кадровые документы сотрудника: {_selectedEmployee["FullName"]}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Таблица с документами
            var documentsGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(0, 20, 0, 0),
                Height = 300
            };

            documentsGrid.Columns.Add(new DataGridTextColumn { Header = "Тип документа", Binding = new System.Windows.Data.Binding("DocumentType") });
            documentsGrid.Columns.Add(new DataGridTextColumn { Header = "Дата создания", Binding = new System.Windows.Data.Binding("CreateDate") });
            documentsGrid.Columns.Add(new DataGridTextColumn { Header = "Состояние", Binding = new System.Windows.Data.Binding("Status") });
            documentsGrid.Columns.Add(new DataGridTextColumn { Header = "Ответственный", Binding = new System.Windows.Data.Binding("Responsible") });

            // Добавляем тестовые данные
            var documentItems = new System.Collections.ObjectModel.ObservableCollection<DocumentItem>
            {
                new DocumentItem { DocumentType = "Трудовой договор", CreateDate = "15.01.2025", Status = "Подписан", Responsible = "HR-менеджер" },
                new DocumentItem { DocumentType = "Приказ о приеме", CreateDate = "15.01.2025", Status = "Оформлен", Responsible = "Директор" },
                new DocumentItem { DocumentType = "Карточка Т-2", CreateDate = "15.01.2025", Status = "Заполнена", Responsible = "Кадровик" },
                new DocumentItem { DocumentType = "Соглашение о NDA", CreateDate = "15.01.2025", Status = "Подписан", Responsible = "Юрист" },
                new DocumentItem { DocumentType = "Медицинская справка", CreateDate = "10.01.2025", Status = "Действует до 10.01.2026", Responsible = "Врач" }
            };

            documentsGrid.ItemsSource = documentItems;

            // Кнопки действий внизу окна
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 0, 0, 10)  // Убрали верхний отступ, добавили нижний
            };

            // Делаем кнопки меньше
            var addButton = new Button
            {
                Content = "Добавить документ",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Margin = new Thickness(0, 0, 10, 0),
                Width = 140,  // Уменьшенная ширина
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(10, 4, 10, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };

            var viewButton = new Button
            {
                Content = "Просмотреть",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Margin = new Thickness(0, 0, 10, 0),
                Width = 110,
                Height = 28,
                Padding = new Thickness(10, 4, 10, 4),
                FontSize = 12
            };

            var printButton = new Button
            {
                Content = "Печать",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Width = 90,
                Height = 28,
                Padding = new Thickness(10, 4, 10, 4),
                FontSize = 12
            };

            addButton.Click += (s, ev) => AddDocument(_selectedEmployee);
            viewButton.Click += (s, ev) => ViewSelectedDocument(documentsGrid);
            printButton.Click += (s, ev) => PrintDocuments(documentsGrid);

            buttonPanel.Children.Add(addButton);
            buttonPanel.Children.Add(viewButton);
            buttonPanel.Children.Add(printButton);

            // Настраиваем строки Grid для размещения кнопок внизу
            // Убедитесь, что grid имеет минимум 3 строки:
            // grid.RowDefinitions должно содержать как минимум:
            // 0: для header (GridLength.Auto)
            // 1: для documentsGrid (new GridLength(1, GridUnitType.Star))
            // 2: для buttonPanel (GridLength.Auto)

            grid.Children.Add(header);
            grid.Children.Add(documentsGrid);
            grid.Children.Add(buttonPanel);

            Grid.SetRow(header, 0);
            Grid.SetRow(documentsGrid, 1);
            Grid.SetRow(buttonPanel, 2);  // Кнопки в последней строке

            window.Content = grid;
            window.ShowDialog();
        }

        private void EquipmentAccessBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для управления доступом.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = $"Доступ к оборудованию: {_selectedEmployee["FullName"]}",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20, 20, 20, 20) };

            var header = new TextBlock
            {
                Text = $"Управление доступом к оборудованию для {_selectedEmployee["FullName"]}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Таблица с оборудованием
            var equipmentGrid = new DataGrid
            {
                AutoGenerateColumns = false,
                Margin = new Thickness(0, 20, 0, 0),
                Height = 300,
                SelectionMode = DataGridSelectionMode.Single
            };

            equipmentGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new System.Windows.Data.Binding("EquipmentID") });
            equipmentGrid.Columns.Add(new DataGridTextColumn { Header = "Оборудование", Binding = new System.Windows.Data.Binding("EquipmentName") });
            equipmentGrid.Columns.Add(new DataGridTextColumn { Header = "Тип", Binding = new System.Windows.Data.Binding("EquipmentType") });
            equipmentGrid.Columns.Add(new DataGridCheckBoxColumn { Header = "Доступ", Binding = new System.Windows.Data.Binding("HasAccess") });
            equipmentGrid.Columns.Add(new DataGridTextColumn { Header = "Дата выдачи", Binding = new System.Windows.Data.Binding("IssueDate") });
            equipmentGrid.Columns.Add(new DataGridTextColumn { Header = "Срок действия", Binding = new System.Windows.Data.Binding("ExpiryDate") });

            // Добавляем тестовые данные
            var equipmentItems = new System.Collections.ObjectModel.ObservableCollection<EquipmentItem>
            {
                new EquipmentItem { EquipmentID = 1, EquipmentName = "Пресс ГПК-250", EquipmentType = "Гидравлический пресс", HasAccess = true, IssueDate = "01.02.2025", ExpiryDate = "01.02.2026" },
                new EquipmentItem { EquipmentID = 2, EquipmentName = "Печь обжига", EquipmentType = "Термическая печь", HasAccess = false, IssueDate = "", ExpiryDate = "" },
                new EquipmentItem { EquipmentID = 3, EquipmentName = "Глазировочный станок", EquipmentType = "Распылительное оборудование", HasAccess = true, IssueDate = "15.03.2025", ExpiryDate = "15.03.2026" },
                new EquipmentItem { EquipmentID = 4, EquipmentName = "Печь сушки", EquipmentType = "Сушильная камера", HasAccess = false, IssueDate = "", ExpiryDate = "" },
                new EquipmentItem { EquipmentID = 5, EquipmentName = "Упаковочный станок", EquipmentType = "Фасовочное оборудование", HasAccess = true, IssueDate = "10.01.2025", ExpiryDate = "10.01.2026" }
            };

            equipmentGrid.ItemsSource = equipmentItems;

            // Кнопки действий
            // Кнопки внизу окна
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 0, 0, 10)  // Убрали верхний отступ, оставили только нижний
            };

            // Делаем кнопки меньше
            var grantButton = new Button
            {
                Content = "Предоставить доступ",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Margin = new Thickness(0, 0, 5, 0),
                Width = 140,  // Уменьшенная ширина
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(8, 4, 8, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };

            var revokeButton = new Button
            {
                Content = "Отозвать доступ",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Margin = new Thickness(0, 0, 5, 0),
                Width = 130,
                Height = 28,
                Padding = new Thickness(8, 4, 8, 4),
                FontSize = 12
            };

            var trainingButton = new Button
            {
                Content = "Обучение",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Margin = new Thickness(0, 0, 5, 0),
                Width = 100,
                Height = 28,
                Padding = new Thickness(8, 4, 8, 4),
                FontSize = 12
            };

            var certificateButton = new Button
            {
                Content = "Сертификат",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Width = 110,
                Height = 28,
                Padding = new Thickness(8, 4, 8, 4),
                FontSize = 12
            };

            grantButton.Click += (s, ev) => GrantEquipmentAccess(equipmentGrid, _selectedEmployee);
            revokeButton.Click += (s, ev) => RevokeEquipmentAccess(equipmentGrid, _selectedEmployee);
            trainingButton.Click += (s, ev) => ScheduleTraining(equipmentGrid, _selectedEmployee);
            certificateButton.Click += (s, ev) => GenerateCertificate(equipmentGrid, _selectedEmployee);

            buttonPanel.Children.Add(grantButton);
            buttonPanel.Children.Add(revokeButton);
            buttonPanel.Children.Add(trainingButton);
            buttonPanel.Children.Add(certificateButton);

            // Настраиваем строки Grid для размещения кнопок внизу
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Строка 0: header
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Строка 1: equipmentGrid (занимает все пространство)
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Строка 2: кнопки (только необходимая высота)

            grid.Children.Add(header);
            grid.Children.Add(equipmentGrid);
            grid.Children.Add(buttonPanel);

            Grid.SetRow(header, 0);
            Grid.SetRow(equipmentGrid, 1);
            Grid.SetRow(buttonPanel, 2);  // Кнопки в последней строке

            window.Content = grid;
            window.ShowDialog();
        }

        private void AnalyticsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEmployee == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для формирования аналитики.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = $"Аналитика по сотруднику: {_selectedEmployee["FullName"]}",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20, 20, 20, 20) };

            var header = new TextBlock
            {
                Text = $"Аналитика по эффективности работы {_selectedEmployee["FullName"]}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Вкладки аналитики
            var tabControl = new TabControl { Margin = new Thickness(0, 10, 0, 0) };

            // Вкладка "Производительность"
            var productivityTab = new TabItem { Header = "Производительность" };
            var productivityGrid = new Grid { Margin = new Thickness(10, 10, 10, 10) };

            // График производительности
            var productivityChart = new System.Windows.Shapes.Rectangle
            {
                Width = 600,
                Height = 200,
                Fill = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ABCFCE")),
                Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                StrokeThickness = 2
            };

            var productivityText = new TextBlock
            {
                Text = "График производительности за последние 6 месяцев\n(В реальном приложении здесь будет интерактивный график)",
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94"))
            };

            Grid.SetRow(productivityText, 0);
            productivityGrid.Children.Add(productivityChart);
            productivityGrid.Children.Add(productivityText);

            productivityTab.Content = productivityGrid;
            tabControl.Items.Add(productivityTab);

            // Вкладка "Качество работы"
            var qualityTab = new TabItem { Header = "Качество работы" };
            var qualityGrid = new Grid { Margin = new Thickness(10, 10, 10, 10) };

            // Диаграмма качества
            var qualityChart = new System.Windows.Shapes.Ellipse
            {
                Width = 250,
                Height = 250,
                Fill = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ABCFCE")),
                Stroke = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                StrokeThickness = 2
            };

            var qualityText = new TextBlock
            {
                Text = "Диаграмма качества работы\nКачество: 92%\nРейтинг: 4.7/5",
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94"))
            };

            Grid.SetRow(qualityText, 0);
            qualityGrid.Children.Add(qualityChart);
            qualityGrid.Children.Add(qualityText);

            qualityTab.Content = qualityGrid;
            tabControl.Items.Add(qualityTab);

            // Вкладка "Посещаемость"
            var attendanceTab = new TabItem { Header = "Посещаемость" };
            var attendanceGrid = new Grid { Margin = new Thickness(10, 10, 10, 10) };

            // Таблица посещаемости
            var attendanceGridTable = new DataGrid
            {
                AutoGenerateColumns = false,
                Height = 200,
                Margin = new Thickness(0, 10, 0, 0)
            };

            attendanceGridTable.Columns.Add(new DataGridTextColumn { Header = "Месяц", Binding = new System.Windows.Data.Binding("Month") });
            attendanceGridTable.Columns.Add(new DataGridTextColumn { Header = "Дней работы", Binding = new System.Windows.Data.Binding("WorkDays") });
            attendanceGridTable.Columns.Add(new DataGridTextColumn { Header = "Дней отсутствия", Binding = new System.Windows.Data.Binding("AbsenceDays") });
            attendanceGridTable.Columns.Add(new DataGridTextColumn { Header = "Посещаемость", Binding = new System.Windows.Data.Binding("AttendanceRate") });

            // Тестовые данные
            var attendanceItems = new System.Collections.ObjectModel.ObservableCollection<AttendanceItem>
            {
                new AttendanceItem { Month = "Январь 2025", WorkDays = "20", AbsenceDays = "2", AttendanceRate = "90.9%" },
                new AttendanceItem { Month = "Февраль 2025", WorkDays = "19", AbsenceDays = "1", AttendanceRate = "95.0%" },
                new AttendanceItem { Month = "Март 2025", WorkDays = "22", AbsenceDays = "0", AttendanceRate = "100%" },
                new AttendanceItem { Month = "Апрель 2025", WorkDays = "21", AbsenceDays = "1", AttendanceRate = "95.5%" },
                new AttendanceItem { Month = "Май 2025", WorkDays = "18", AbsenceDays = "3", AttendanceRate = "85.7%" },
                new AttendanceItem { Month = "Июнь 2025", WorkDays = "20", AbsenceDays = "1", AttendanceRate = "95.2%" }
            };

            attendanceGridTable.ItemsSource = attendanceItems;

            attendanceGrid.Children.Add(attendanceGridTable);
            attendanceTab.Content = attendanceGrid;
            tabControl.Items.Add(attendanceTab);

            // Кнопки действий
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 10, 0, 10)  // Убрали верхний отступ, добавили нижний
            };

            var exportButton = new Button
            {
                Content = "Экспорт в Excel",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                Margin = new Thickness(0, 0, 10, 0)
            };

            var printButton = new Button
            {
                Content = "Печать отчета",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle")
            };

            exportButton.Click += (s, ev) => ExportAnalyticsToExcel();
            printButton.Click += (s, ev) => PrintAnalyticsReport();

            buttonPanel.Children.Add(exportButton);
            buttonPanel.Children.Add(printButton);

            // Добавляем строку для кнопок внизу
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Для заголовка (если header)
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Для tabControl
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Для кнопок внизу

            grid.Children.Add(header);
            grid.Children.Add(tabControl);
            grid.Children.Add(buttonPanel);

            Grid.SetRow(header, 0);
            Grid.SetRow(tabControl, 1);
            Grid.SetRow(buttonPanel, 2);  // Кнопки в последней строке

            window.Content = grid;
            window.ShowDialog();
        }

        private void AddFormRow(Grid grid, int row, string labelText, out TextBox textBox, bool isMultiline = false)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            textBox = new TextBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5, 5, 5, 5) };
            if (isMultiline)
            {
                textBox.Height = 60;
                textBox.AcceptsReturn = true;
                textBox.TextWrapping = TextWrapping.Wrap;
            }

            Grid.SetRow(textBox, row);
            Grid.SetColumn(textBox, 1);
            grid.Children.Add(textBox);
        }

        private void AddFormRow(Grid grid, int row, string labelText, out DatePicker datePicker)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            datePicker = new DatePicker { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5, 5, 5, 5) };
            Grid.SetRow(datePicker, row);
            Grid.SetColumn(datePicker, 1);
            grid.Children.Add(datePicker);
        }

        private void SaveEmployee(
            TextBox fullNameTextBox,
            DatePicker birthDatePicker,
            TextBox positionTextBox,
            TextBox passportTextBox,
            TextBox bankDetailsTextBox,
            TextBox familyStatusTextBox,
            TextBox healthTextBox,
            DatePicker hireDatePicker,
            Window window)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullNameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите ФИО сотрудника.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (birthDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Пожалуйста, укажите дату рождения.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(positionTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите должность.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(passportTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите паспортные данные.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(bankDetailsTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите банковские реквизиты.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(passportTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите паспортные данные.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(bankDetailsTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите банковские реквизиты.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@FullName", fullNameTextBox.Text),
                    new SqlParameter("@BirthDate", birthDatePicker.SelectedDate.Value),
                    new SqlParameter("@Passport", passportTextBox.Text),
                    new SqlParameter("@BankDetails", bankDetailsTextBox.Text),
                    new SqlParameter("@FamilyStatus", string.IsNullOrWhiteSpace(familyStatusTextBox.Text) ? (object)DBNull.Value : familyStatusTextBox.Text),
                    new SqlParameter("@HealthStatus", string.IsNullOrWhiteSpace(healthTextBox.Text) ? (object)DBNull.Value : healthTextBox.Text),
                    new SqlParameter("@Position", positionTextBox.Text),
                    new SqlParameter("@HireDate", hireDatePicker.SelectedDate.Value)
                };

                _databaseService.ExecuteNonQuery(@"
                    INSERT INTO employees (full_name, birth_date, passport, bank_details, family_status, health_status, position, hire_date)
                    VALUES (@FullName, @BirthDate, @Passport, @BankDetails, @FamilyStatus, @HealthStatus, @Position, @HireDate)", parameters);

                MessageBox.Show("Сотрудник успешно добавлен.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении сотрудника: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateEmployee(
            DataRowView employee,
            TextBox fullNameTextBox,
            DatePicker birthDatePicker,
            TextBox positionTextBox,
            TextBox passportTextBox,
            TextBox bankDetailsTextBox,
            TextBox familyStatusTextBox,
            TextBox healthTextBox,
            DatePicker hireDatePicker,
            Window window)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fullNameTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите ФИО сотрудника.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (birthDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Пожалуйста, укажите дату рождения.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(positionTextBox.Text))
                {
                    MessageBox.Show("Пожалуйста, введите должность.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var employeeId = Convert.ToInt32(employee["EmployeeID"]);
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@FullName", fullNameTextBox.Text),
                    new SqlParameter("@BirthDate", birthDatePicker.SelectedDate.Value),
                    new SqlParameter("@Passport", passportTextBox.Text),
                    new SqlParameter("@BankDetails", bankDetailsTextBox.Text),
                    new SqlParameter("@FamilyStatus", string.IsNullOrWhiteSpace(familyStatusTextBox.Text) ? (object)DBNull.Value : familyStatusTextBox.Text),
                    new SqlParameter("@HealthStatus", string.IsNullOrWhiteSpace(healthTextBox.Text) ? (object)DBNull.Value : healthTextBox.Text),
                    new SqlParameter("@Position", positionTextBox.Text),
                    new SqlParameter("@HireDate", hireDatePicker.SelectedDate.Value),
                    new SqlParameter("@EmployeeID", employeeId)
                };

                _databaseService.ExecuteNonQuery(@"
                    UPDATE employees 
                    SET full_name = @FullName,
                        birth_date = @BirthDate,
                        passport = @Passport,
                        bank_details = @BankDetails,
                        family_status = @FamilyStatus,
                        health_status = @HealthStatus,
                        position = @Position,
                        hire_date = @HireDate
                    WHERE employee_id = @EmployeeID", parameters);

                MessageBox.Show("Данные сотрудника успешно обновлены.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении данных сотрудника: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddDocument(DataRowView employee)
        {
            MessageBox.Show("Функционал добавления кадрового документа будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ViewSelectedDocument(DataGrid documentsGrid)
        {
            if (documentsGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите документ для просмотра.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedDocument = (DocumentItem)documentsGrid.SelectedItem;
            MessageBox.Show($"Просмотр документа: {selectedDocument.DocumentType}\n\nВ реальном приложении здесь будет отображаться содержимое документа.",
                            "Просмотр документа", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void PrintDocuments(DataGrid documentsGrid)
        {
            MessageBox.Show("Функционал печати кадровых документов будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void GrantEquipmentAccess(DataGrid equipmentGrid, DataRowView employee)
        {
            if (equipmentGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите оборудование для предоставления доступа.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedEquipment = (EquipmentItem)equipmentGrid.SelectedItem;
            if (selectedEquipment.HasAccess)
            {
                MessageBox.Show($"Сотрудник {_selectedEmployee["FullName"]} уже имеет доступ к оборудованию \"{selectedEquipment.EquipmentName}\".",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Вы действительно хотите предоставить доступ к оборудованию \"{selectedEquipment.EquipmentName}\" для сотрудника {_selectedEmployee["FullName"]}?",
                                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                selectedEquipment.HasAccess = true;
                selectedEquipment.IssueDate = DateTime.Today.ToString("dd.MM.yyyy");
                selectedEquipment.ExpiryDate = DateTime.Today.AddYears(1).ToString("dd.MM.yyyy");

                MessageBox.Show($"Доступ к оборудованию \"{selectedEquipment.EquipmentName}\" успешно предоставлен.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RevokeEquipmentAccess(DataGrid equipmentGrid, DataRowView employee)
        {
            if (equipmentGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите оборудование для отзыва доступа.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedEquipment = (EquipmentItem)equipmentGrid.SelectedItem;
            if (!selectedEquipment.HasAccess)
            {
                MessageBox.Show($"Сотрудник {_selectedEmployee["FullName"]} не имеет доступа к оборудованию \"{selectedEquipment.EquipmentName}\".",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Вы действительно хотите отозвать доступ к оборудованию \"{selectedEquipment.EquipmentName}\" у сотрудника {_selectedEmployee["FullName"]}?",
                                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                selectedEquipment.HasAccess = false;
                selectedEquipment.IssueDate = "";
                selectedEquipment.ExpiryDate = "";

                MessageBox.Show($"Доступ к оборудованию \"{selectedEquipment.EquipmentName}\" успешно отозван.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ScheduleTraining(DataGrid equipmentGrid, DataRowView employee)
        {
            if (equipmentGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите оборудование для обучения.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedEquipment = (EquipmentItem)equipmentGrid.SelectedItem;
            MessageBox.Show($"Запланировано обучение работе с оборудованием \"{selectedEquipment.EquipmentName}\" для сотрудника {_selectedEmployee["FullName"]}.\n\nДата обучения: {DateTime.Today.AddDays(7).ToString("dd.MM.yyyy")}\nВремя: 10:00\nМесто: Учебный класс",
                            "Обучение запланировано", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void GenerateCertificate(DataGrid equipmentGrid, DataRowView employee)
        {
            if (equipmentGrid.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите оборудование для генерации сертификата.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var selectedEquipment = (EquipmentItem)equipmentGrid.SelectedItem;
            if (!selectedEquipment.HasAccess)
            {
                MessageBox.Show($"Для генерации сертификата необходимо предоставить доступ к оборудованию \"{selectedEquipment.EquipmentName}\".",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            MessageBox.Show($"Сертификат на право работы с оборудованием \"{selectedEquipment.EquipmentName}\" успешно сгенерирован для сотрудника {_selectedEmployee["FullName"]}.\n\nСертификат сохранен в системе и доступен для печати.",
                            "Сертификат сгенерирован", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportAnalyticsToExcel()
        {
            MessageBox.Show("Функционал экспорта аналитики в Excel будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void PrintAnalyticsReport()
        {
            MessageBox.Show("Функционал печати отчета аналитики будет реализован в следующей версии системы.",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private class DocumentItem
        {
            public string DocumentType { get; set; }
            public string CreateDate { get; set; }
            public string Status { get; set; }
            public string Responsible { get; set; }
        }

        private class EquipmentItem
        {
            public int EquipmentID { get; set; }
            public string EquipmentName { get; set; }
            public string EquipmentType { get; set; }
            public bool HasAccess { get; set; }
            public string IssueDate { get; set; }
            public string ExpiryDate { get; set; }
        }

        private class AttendanceItem
        {
            public string Month { get; set; }
            public string WorkDays { get; set; }
            public string AbsenceDays { get; set; }
            public string AttendanceRate { get; set; }
        }
    }
}