using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using InvoiceSystem.Controller;
using InvoiceSystem.Patterns.Strategy;

namespace InvoiceSystem.View
{
    public partial class MainWindow : Window
    {
        private InvoiceController _controller;

        public MainWindow()
        {
            InitializeComponent();
            _controller = new InvoiceController();
            CmbEmpPosition_SelectionChanged(null, null);
        }

        private void BtnValidate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = TxtEmpName.Text;
                string position = (CmbEmpPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
                if (!decimal.TryParse(TxtEmpSalary.Text, out decimal salary))
                {
                    ShowError("Invalid Salary");
                    return;
                }
                _controller.SetEmployee(name, position, salary);
                string expense = TxtExpense.Text;
                if (!decimal.TryParse(TxtAmount.Text, out decimal amount))
                {
                    ShowError("Invalid Amount");
                    return;
                }
                _controller.CreateInvoice(expense, amount);
                if (RbFixed.IsChecked == true) ApplyFixedAmount();
                if (_controller.ValidateInvoice())
                {
                    TxtStatus.Text = "Validation Successful! You can now export.";
                    TxtStatus.Foreground = Brushes.Green;
                    BtnExport.IsEnabled = true;
                }
                else
                {
                    TxtStatus.Text = "Validation Failed! Expense rejected.";
                    TxtStatus.Foreground = Brushes.Red;
                    BtnExport.IsEnabled = false;
                }
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string format = (CmbFormat.SelectedItem as ComboBoxItem)?.Content.ToString();
                string fileName = $"invoice_{DateTime.Now:yyyyMMddHHmmss}.{format}";
                string projectRoot = System.IO.Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
                string exportDir = System.IO.Path.Combine(projectRoot, "Exports");
                if (!System.IO.Directory.Exists(exportDir))
                {
                    System.IO.Directory.CreateDirectory(exportDir);
                }

                string filePath = System.IO.Path.Combine(exportDir, fileName);
                _controller.ExportInvoice(format, filePath);
                TxtStatus.Text = $"Exported to: {fileName}";
                TxtStatus.Foreground = Brushes.Blue;
                MessageBox.Show($"Successfully exported to:\n{filePath}", "Export Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        private void RbStrategy_Checked(object sender, RoutedEventArgs e)
        {
            if (RbFixed?.IsChecked == true)
            {
                ApplyFixedAmount();
            }
            if (BtnCalculatePercent != null) BtnCalculatePercent.IsEnabled = RbPercent.IsChecked == true;
            if (BtnApplyCustom != null) BtnApplyCustom.IsEnabled = RbCustom.IsChecked == true;
        }

        private void ApplyFixedAmount()
        {
            if (CmbEmpPosition == null || TxtAmount == null || _controller == null) return;

            string position = (CmbEmpPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
            decimal amount = 0;
            switch (position)
            {
                case "Intern": amount = 500; break;
                case "Developer": amount = 600; break;
                case "Manager": amount = 700; break;
            }
            TxtAmount.Text = amount.ToString();
            _controller.SetValidationStrategy(new FixedAmountValidation(amount));
        }

        private void BtnCalculatePercent_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (decimal.TryParse(TxtPercent.Text, out decimal percent) && decimal.TryParse(TxtEmpSalary.Text, out decimal salary))
                {
                    decimal amount = salary * (percent / 100);
                    TxtAmount.Text = amount.ToString("F2");
                    _controller.SetValidationStrategy(new PercentageValidation(percent));
                    ShowInfo($"Calculated Amount: {amount:F2} (based on {percent}%)");
                }
                else
                {
                    ShowError("Invalid Percent or Salary");
                }
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private void BtnApplyCustom_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string rule = TxtCustomRule.Text;
                var parts = rule.Split(':');
                
                if (parts.Length < 2 || parts.Length > 3) 
                    throw new Exception("Invalid format. Use Amount=X:Salary>=Y or Amount=X:Salary>=Y:Amount=Z");
                decimal trueAmount = ParseAmount(parts[0]);
                string conditionPart = parts[1].Trim();
                var (op, threshold) = ParseCondition(conditionPart);
                decimal? falseAmount = null;
                if (parts.Length == 3)
                {
                    falseAmount = ParseAmount(parts[2]);
                }

                if (decimal.TryParse(TxtEmpSalary.Text, out decimal currentSalary))
                {
                    bool conditionMet = EvaluateCondition(currentSalary, op, threshold);
                    
                    if (conditionMet)
                    {
                        TxtAmount.Text = trueAmount.ToString();
                        ShowInfo($"Rule Applied: Salary ({currentSalary}) {op} {threshold}, Amount set to {trueAmount}");
                    }
                    else
                    {
                        if (falseAmount.HasValue)
                        {
                            TxtAmount.Text = falseAmount.Value.ToString();
                            ShowInfo($"Rule Applied: Condition not met, Amount set to {falseAmount}");
                        }
                        else
                        {
                            ShowError($"Condition not met. No 'else' amount specified.");
                            return;
                        }
                    }

                    _controller.SetValidationStrategy(new CustomValidation(inv => 
                    {
                        bool isValid = EvaluateCondition(inv.Employee.Salary, op, threshold);
                        if (isValid) return inv.Amount == trueAmount;
                        if (falseAmount.HasValue) return inv.Amount == falseAmount.Value;
                        return false;
                    }));
                }
                else
                {
                    ShowError("Invalid Salary Input");
                }
            }
            catch (Exception ex) { ShowError(ex.Message); }
        }

        private (string op, decimal value) ParseCondition(string condition)
        {
            string conditionLower = condition.Trim();
            if (!conditionLower.StartsWith("Salary", StringComparison.OrdinalIgnoreCase))
                throw new Exception("Condition must start with 'Salary'");

            string remaining = conditionLower.Substring(6).Trim();
            var operatorMap = new Dictionary<string, string>
            {
                { ">=", ">=" },{ "=>", ">=" },
                { "<=", "<=" },{ "=<", "<=" },
                { ">", ">" },{ "<", "<" },{ "=", "=" }
            };

            foreach (var kvp in operatorMap)
            {
                if (remaining.StartsWith(kvp.Key))
                {
                    string valueStr = remaining.Substring(kvp.Key.Length).Trim();
                    decimal value = decimal.Parse(valueStr);
                    return (kvp.Value, value);
                }
            }

            throw new Exception("Invalid operator. Use >=, <=, >, <, = (or reversed: =>, =<)");
        }

        private bool EvaluateCondition(decimal salary, string op, decimal threshold)
        {
            return op switch
            {
                ">=" => salary >= threshold,
                "<=" => salary <= threshold,
                ">" => salary > threshold,
                "<" => salary < threshold,
                "=" => salary == threshold,
                _ => throw new Exception($"Unknown operator: {op}")
            };
        }

        private decimal ParseAmount(string part)
        {
            var split = part.Split('=');
            if (split.Length != 2 || split[0].Trim() != "Amount") throw new Exception($"Invalid amount format: {part}");
            return decimal.Parse(split[1]);
        }

        private void CmbEmpPosition_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TxtEmpSalary == null) return;

            string position = (CmbEmpPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
            switch (position)
            {
                case "Intern":
                    TxtEmpSalary.Text = "2000";
                    break;
                case "Developer":
                    TxtEmpSalary.Text = "3000";
                    break;
                case "Manager":
                    TxtEmpSalary.Text = "4000";
                    break;
                default:
                    TxtEmpSalary.Text = "0";
                    break;
            }
            if (RbFixed?.IsChecked == true)
            {
                ApplyFixedAmount();
            }
        }

        private void ShowInfo(string message)
        {
            TxtStatus.Text = message;
            TxtStatus.Foreground = Brushes.Blue;
        }

        private void ShowError(string message)
        {
            TxtStatus.Text = $"Error: {message}";
            TxtStatus.Foreground = Brushes.Red;
        }
    }
}
