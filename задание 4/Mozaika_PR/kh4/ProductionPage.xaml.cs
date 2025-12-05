using Microsoft.Data.SqlClient;
using MosaicSystem.Services;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace MosaicSystem.Pages
{
    public partial class ProductionPage : Page
    {
        private readonly DatabaseService _databaseService;

        public ProductionPage(DatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;
            Loaded += ProductionPage_Loaded;
        }

        private void ProductionPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProductionOrders();
        }

        private void LoadProductionOrders()
        {
            try
            {
                // В реальном приложении здесь будет запрос к базе данных
                // В данном примере создаем тестовые данные
                var ordersTable = new DataTable();
                ordersTable.Columns.Add("OrderID", typeof(int));
                ordersTable.Columns.Add("ProductName", typeof(string));
                ordersTable.Columns.Add("WorkshopNumber", typeof(int));
                ordersTable.Columns.Add("Status", typeof(string));
                ordersTable.Columns.Add("PlannedStartDate", typeof(string));
                ordersTable.Columns.Add("PlannedEndDate", typeof(string));
                ordersTable.Columns.Add("ActualStartDate", typeof(string));
                ordersTable.Columns.Add("ActualEndDate", typeof(string));
                ordersTable.Columns.Add("QualityCheckResult", typeof(string));

                // Добавляем тестовые данные
                ordersTable.Rows.Add(1, "Плитка керамическая белая 30x30 см", 1, "In Progress", "01.12.2025 08:00", "02.12.2025 17:00", "01.12.2025 08:30", "", "Pending");
                ordersTable.Rows.Add(2, "Плитка керамическая цветная 20x20 см", 2, "Planned", "03.12.2025 08:00", "04.12.2025 17:00", "", "", "");
                ordersTable.Rows.Add(3, "Плитка керамическая декоративная 15x15 см", 3, "Completed", "25.11.2025 08:00", "26.11.2025 15:00", "25.11.2025 08:15", "26.11.2025 16:30", "Passed");

                ProductionOrdersDataGrid.ItemsSource = ordersTable.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке производственных заказов: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void NewOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var window = new Window
            {
                Title = "Новое производственное задание",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = "Новое производственное задание",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для создания нового задания
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Продукция:", out ComboBox productComboBox);
            AddFormRow(formGrid, 1, "Количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 2, "Планируемая дата начала:", out DatePicker startDatePicker);
            AddFormRow(formGrid, 3, "Планируемая дата окончания:", out DatePicker endDatePicker);
            AddFormRow(formGrid, 4, "Цех:", out ComboBox workshopComboBox);
            AddFormRow(formGrid, 5, "Ответственный:", out ComboBox employeeComboBox);

            quantityTextBox.Text = "100";
            startDatePicker.SelectedDate = DateTime.Today;
            endDatePicker.SelectedDate = DateTime.Today.AddDays(2);

            // Загрузка данных
            LoadProducts(productComboBox);
            LoadWorkshops(workshopComboBox);
            LoadEmployees(employeeComboBox);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Создать задание",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0),
                Width = 130,  // Уменьшенная ширина для длинного текста
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(10, 4, 10, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };
            saveButton.Click += (s, ev) => CreateProductionOrder(productComboBox, quantityTextBox, startDatePicker, endDatePicker, workshopComboBox, employeeComboBox, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 6);

            window.Content = grid;
            window.ShowDialog();
        }

        private void EditOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = ProductionOrdersDataGrid.SelectedItem as DataRowView;
            if (selectedOrder == null)
            {
                MessageBox.Show("Пожалуйста, выберите производственное задание для редактирования.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = "Редактирование производственного задания",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = "Редактирование производственного задания",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма для редактирования задания
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Продукция:", out ComboBox productComboBox);
            AddFormRow(formGrid, 1, "Количество:", out TextBox quantityTextBox);
            AddFormRow(formGrid, 2, "Планируемая дата начала:", out DatePicker startDatePicker);
            AddFormRow(formGrid, 3, "Планируемая дата окончания:", out DatePicker endDatePicker);
            AddFormRow(formGrid, 4, "Цех:", out ComboBox workshopComboBox);
            AddFormRow(formGrid, 5, "Ответственный:", out ComboBox employeeComboBox);

            // Заполняем данными
            productComboBox.Text = selectedOrder["ProductName"].ToString();
            quantityTextBox.Text = "100"; // В реальном приложении здесь будет значение из БД
            startDatePicker.SelectedDate = DateTime.Parse(selectedOrder["PlannedStartDate"].ToString());
            endDatePicker.SelectedDate = DateTime.Parse(selectedOrder["PlannedEndDate"].ToString());
            workshopComboBox.Text = selectedOrder["WorkshopNumber"].ToString();

            // Загрузка данных
            LoadProducts(productComboBox);
            LoadWorkshops(workshopComboBox);
            LoadEmployees(employeeComboBox);

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Сохранить изменения",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0),
                Width = 150,  // Уменьшенная ширина для длинного текста
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(10, 4, 10, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };
            saveButton.Click += (s, ev) => UpdateProductionOrder(selectedOrder, productComboBox, quantityTextBox, startDatePicker, endDatePicker, workshopComboBox, employeeComboBox, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 6);

            window.Content = grid;
            window.ShowDialog();
        }

        private void StartProductionBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = ProductionOrdersDataGrid.SelectedItem as DataRowView;
            if (selectedOrder == null)
            {
                MessageBox.Show("Пожалуйста, выберите производственное задание для запуска в работу.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (selectedOrder["Status"].ToString() != "Planned")
            {
                MessageBox.Show("Задание может быть запущено только из статуса 'Planned'.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show($"Вы уверены, что хотите запустить в работу задание для \"{selectedOrder["ProductName"]}\"?",
                                "Подтверждение запуска", MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    int orderId = Convert.ToInt32(selectedOrder["OrderID"]);

                    var parameters = new[] { new SqlParameter("@OrderID", orderId) };
                    _databaseService.ExecuteNonQuery(
                        "UPDATE Production SET Status = 'In Progress', ActualStartDate = GETDATE() WHERE OrderID = @OrderID",
                        parameters);

                    MessageBox.Show("Производственное задание успешно запущено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadProductionOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при запуске задания: {ex.Message}",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void QualityReportBtn_Click(object sender, RoutedEventArgs e)
        {
            var selectedOrder = ProductionOrdersDataGrid.SelectedItem as DataRowView;
            if (selectedOrder == null)
            {
                MessageBox.Show("Пожалуйста, выберите производственное задание для формирования отчета.",
                                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var window = new Window
            {
                Title = "Отчет о качестве",
                Width = 1110,
                Height = 700,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Background = System.Windows.Media.Brushes.White
            };

            var grid = new Grid { Margin = new Thickness(20) };

            var header = new TextBlock
            {
                Text = $"Отчет о качестве для задания: {selectedOrder["ProductName"]}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#546F94")),
                Margin = new Thickness(0, 0, 0, 20)
            };

            // Форма отчета о качестве
            var formGrid = new Grid { Margin = new Thickness(0, 20, 0, 0) };
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            formGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            formGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Поля формы
            AddFormRow(formGrid, 0, "Дата проверки:", out DatePicker checkDate);
            AddFormRow(formGrid, 1, "Проверяющий:", out TextBox inspector);
            AddFormRow(formGrid, 2, "Результат:", out ComboBox resultComboBox);
            AddFormRow(formGrid, 3, "Показатели качества:", out TextBox qualityMetrics);
            AddFormRow(formGrid, 4, "Дефекты:", out TextBox defects);
            AddFormRow(formGrid, 5, "Рекомендации:", out TextBox recommendations, true);

            checkDate.SelectedDate = DateTime.Today;
            inspector.Text = "Иванов И.И.";
            resultComboBox.Items.Add("Passed");
            resultComboBox.Items.Add("Failed");
            resultComboBox.Items.Add("Pending");
            resultComboBox.SelectedIndex = 0;
            qualityMetrics.Text = "Соответствует ГОСТ 6787-2001";
            defects.Text = "Нет";

            // Кнопка сохранения
            var saveButton = new Button
            {
                Content = "Сохранить отчет",
                Style = (Style)Application.Current.FindResource("ActionBtnStyle"),
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 20, 0, 0),
                Width = 130,  // Уменьшенная ширина
                Height = 28,  // Уменьшенная высота
                Padding = new Thickness(10, 4, 10, 4),  // Уменьшенные отступы
                FontSize = 12  // Уменьшенный шрифт
            };
            saveButton.Click += (s, ev) => SaveQualityReport(selectedOrder, checkDate, inspector, resultComboBox, qualityMetrics, defects, recommendations, window);

            grid.Children.Add(header);
            grid.Children.Add(formGrid);
            grid.Children.Add(saveButton);
            Grid.SetRow(saveButton, 7);

            window.Content = grid;
            window.ShowDialog();
        }

        private void AddFormRow(Grid grid, int row, string labelText, out TextBox textBox, bool isMultiline = false)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            textBox = new TextBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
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

        private void AddFormRow(Grid grid, int row, string labelText, out ComboBox comboBox)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            comboBox = new ComboBox { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
            Grid.SetRow(comboBox, row);
            Grid.SetColumn(comboBox, 1);
            grid.Children.Add(comboBox);
        }

        private void AddFormRow(Grid grid, int row, string labelText, out DatePicker datePicker)
        {
            var label = new TextBlock { Text = labelText, VerticalAlignment = VerticalAlignment.Center, FontSize = 14 };
            Grid.SetRow(label, row);
            Grid.SetColumn(label, 0);
            grid.Children.Add(label);

            datePicker = new DatePicker { FontFamily = new System.Windows.Media.FontFamily("Comic Sans MS"), FontSize = 14, Padding = new Thickness(5) };
            Grid.SetRow(datePicker, row);
            Grid.SetColumn(datePicker, 1);
            grid.Children.Add(datePicker);
        }

        private void LoadProducts(ComboBox comboBox)
        {
            try
            {
                var productsTable = _databaseService.GetProducts();
                comboBox.ItemsSource = productsTable.DefaultView;
                comboBox.DisplayMemberPath = "Name";
                comboBox.SelectedValuePath = "ProductID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке продукции: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadWorkshops(ComboBox comboBox)
        {
            try
            {
                // В реальном приложении здесь будет запрос к БД
                comboBox.Items.Add("Цех 1");
                comboBox.Items.Add("Цех 2");
                comboBox.Items.Add("Цех 3");
                comboBox.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке цехов: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEmployees(ComboBox comboBox)
        {
            try
            {
                var employeesTable = _databaseService.GetEmployees();
                comboBox.ItemsSource = employeesTable.DefaultView;
                comboBox.DisplayMemberPath = "FullName";
                comboBox.SelectedValuePath = "UserID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке сотрудников: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateProductionOrder(ComboBox productComboBox, TextBox quantityTextBox, DatePicker startDatePicker, DatePicker endDatePicker, ComboBox workshopComboBox, ComboBox employeeComboBox, Window window)
        {
            try
            {
                if (productComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите продукцию.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!startDatePicker.SelectedDate.HasValue || !endDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите даты начала и окончания.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (endDatePicker.SelectedDate < startDatePicker.SelectedDate)
                {
                    MessageBox.Show("Дата окончания не может быть раньше даты начала.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (workshopComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите цех.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (employeeComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите ответственного.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем производственное задание в БД
                var productId = Convert.ToInt32(((DataRowView)productComboBox.SelectedItem)["ProductID"]);
                var workshop = Convert.ToInt32(workshopComboBox.Text.Replace("Цех ", ""));
                var employeeId = Convert.ToInt32(((DataRowView)employeeComboBox.SelectedItem)["UserID"]);

                var parameters = new[]
                {
                    new SqlParameter("@OrderID", 0), // В реальном приложении будет генерироваться автоматически
                    new SqlParameter("@ProductID", productId),
                    new SqlParameter("@PlannedStartDate", startDatePicker.SelectedDate.Value),
                    new SqlParameter("@PlannedEndDate", endDatePicker.SelectedDate.Value),
                    new SqlParameter("@AssignedWorkerID", employeeId),
                    new SqlParameter("@Status", "Planned"),
                    new SqlParameter("@WorkshopNumber", workshop)
                };

                _databaseService.ExecuteNonQuery(@"
                    INSERT INTO Production (OrderID, ProductID, PlannedStartDate, PlannedEndDate, AssignedWorkerID, Status, WorkshopNumber)
                    VALUES (@OrderID, @ProductID, @PlannedStartDate, @PlannedEndDate, @AssignedWorkerID, @Status, @WorkshopNumber)", parameters);

                MessageBox.Show("Производственное задание успешно создано.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
                LoadProductionOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании производственного задания: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateProductionOrder(DataRowView selectedOrder, ComboBox productComboBox, TextBox quantityTextBox, DatePicker startDatePicker, DatePicker endDatePicker, ComboBox workshopComboBox, ComboBox employeeComboBox, Window window)
        {
            try
            {
                if (productComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите продукцию.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!int.TryParse(quantityTextBox.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Пожалуйста, введите корректное количество.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (!startDatePicker.SelectedDate.HasValue || !endDatePicker.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите даты начала и окончания.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (endDatePicker.SelectedDate < startDatePicker.SelectedDate)
                {
                    MessageBox.Show("Дата окончания не может быть раньше даты начала.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (workshopComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите цех.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (employeeComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, выберите ответственного.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Обновляем производственное задание в БД
                var orderId = Convert.ToInt32(selectedOrder["OrderID"]);
                var productId = Convert.ToInt32(((DataRowView)productComboBox.SelectedItem)["ProductID"]);
                var workshop = Convert.ToInt32(workshopComboBox.Text.Replace("Цех ", ""));
                var employeeId = Convert.ToInt32(((DataRowView)employeeComboBox.SelectedItem)["UserID"]);

                var parameters = new[]
                {
                    new SqlParameter("@OrderID", orderId),
                    new SqlParameter("@ProductID", productId),
                    new SqlParameter("@PlannedStartDate", startDatePicker.SelectedDate.Value),
                    new SqlParameter("@PlannedEndDate", endDatePicker.SelectedDate.Value),
                    new SqlParameter("@AssignedWorkerID", employeeId),
                    new SqlParameter("@WorkshopNumber", workshop)
                };

                _databaseService.ExecuteNonQuery(@"
                    UPDATE Production 
                    SET ProductID = @ProductID, 
                        PlannedStartDate = @PlannedStartDate, 
                        PlannedEndDate = @PlannedEndDate, 
                        AssignedWorkerID = @AssignedWorkerID, 
                        WorkshopNumber = @WorkshopNumber
                    WHERE OrderID = @OrderID", parameters);

                MessageBox.Show("Изменения успешно сохранены.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
                LoadProductionOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении изменений: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveQualityReport(DataRowView selectedOrder, DatePicker checkDate, TextBox inspector, ComboBox resultComboBox, TextBox qualityMetrics, TextBox defects, TextBox recommendations, Window window)
        {
            try
            {
                if (!checkDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Пожалуйста, укажите дату проверки.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(inspector.Text))
                {
                    MessageBox.Show("Пожалуйста, укажите проверяющего.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (resultComboBox.SelectedItem == null)
                {
                    MessageBox.Show("Пожалуйста, укажите результат проверки.",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Сохраняем отчет о качестве в БД
                var orderId = Convert.ToInt32(selectedOrder["OrderID"]);

                var parameters = new[]
                {
                    new SqlParameter("@OrderID", orderId),
                    new SqlParameter("@CheckDate", checkDate.SelectedDate.Value),
                    new SqlParameter("@Inspector", inspector.Text),
                    new SqlParameter("@Result", resultComboBox.SelectedItem.ToString()),
                    new SqlParameter("@Metrics", qualityMetrics.Text),
                    new SqlParameter("@Defects", defects.Text),
                    new SqlParameter("@Recommendations", recommendations.Text)
                };

                _databaseService.ExecuteNonQuery(@"
                    UPDATE Production 
                    SET QualityCheckResult = @Result,
                        LastQualityCheckDate = @CheckDate
                    WHERE OrderID = @OrderID", parameters);

                MessageBox.Show("Отчет о качестве успешно сохранен.",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                window.Close();
                LoadProductionOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении отчета о качестве: {ex.Message}",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}