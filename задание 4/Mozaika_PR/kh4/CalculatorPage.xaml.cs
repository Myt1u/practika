using System.Windows;
using System.Windows.Controls;
using MosaicSystem.Core;

namespace MosaicSystem.Pages
{
    public partial class CalculatorPage : Page
    {
        private readonly ProductionCalculator _calculator;

        public CalculatorPage(ProductionCalculator calculator)
        {
            InitializeComponent();
            _calculator = calculator;
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(ProductIdTextBox.Text, out int productId) ||
                    !int.TryParse(MaterialIdTextBox.Text, out int materialId) ||
                    !int.TryParse(RawMaterialTextBox.Text, out int rawMaterialAmount) ||
                    !double.TryParse(Param1TextBox.Text, out double param1) ||
                    !double.TryParse(Param2TextBox.Text, out double param2))
                {
                    ResultTextBlock.Text = "Ошибка: введите корректные числовые значения.";
                    ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                    return;
                }

                int result = _calculator.CalculateProductQuantity(
                    productId,
                    materialId,
                    rawMaterialAmount,
                    param1,
                    param2
                );

                if (result < 0)
                {
                    ResultTextBlock.Text = "Ошибка в расчете. Проверьте корректность введенных данных.";
                    ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                }
                else
                {
                    ResultTextBlock.Text = $"Количество продукции: {result} ед.";
                    ResultTextBlock.Foreground = System.Windows.Media.Brushes.Green;
                }
            }
            catch (System.Exception ex)
            {
                ResultTextBlock.Text = $"Произошла ошибка: {ex.Message}";
                ResultTextBlock.Foreground = System.Windows.Media.Brushes.Red;
            }
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            string helpText = @"ИНСТРУКЦИЯ ПО ИСПОЛЬЗОВАНИЮ КАЛЬКУЛЯТОРА

1. ID продукции - идентификатор типа продукции из справочника
2. ID материала - идентификатор типа материала из справочника
3. Количество сырья - общее количество сырья для производства
4. Параметр 1 продукции - первый параметр продукции (влияет на расчет)
5. Параметр 2 продукции - второй параметр продукции (влияет на расчет)

АЛГОРИТМ РАСЧЕТА:
Количество продукции = (Количество сырья) / (Параметр1 × Параметр2 × Коэффициент продукции × (1 + Процент потерь материала/100))

ПРИМЕЧАНИЕ:
- Все параметры должны быть положительными числами
- При некорректных данных выводится ошибка
- Результат округляется до целого числа в меньшую сторону";

            MessageBox.Show(helpText, "Справка по калькулятору", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
    }
}