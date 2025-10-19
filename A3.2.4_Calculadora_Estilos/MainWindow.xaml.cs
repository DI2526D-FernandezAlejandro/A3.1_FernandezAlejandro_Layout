using System;
using System.Windows;
using System.Windows.Controls;

namespace Calculadora
{
    public partial class MainWindow : Window
    {
        private double lastValue = 0;
        private string lastOperator = "";
        private bool isNewEntry = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string content = btn.Content.ToString();

            if (double.TryParse(content, out _) || content == ".")
            {
                // Entrada de números
                if (isNewEntry)
                {
                    Display.Text = content == "." ? "0." : content;
                    isNewEntry = false;
                }
                else
                {
                    if (content == "." && Display.Text.Contains(".")) return;
                    Display.Text += content;
                }
            }
            else
            {
                // Operaciones
                switch (content)
                {
                    case "C":
                        Display.Text = "0";
                        lastValue = 0;
                        lastOperator = "";
                        isNewEntry = true;
                        break;
                    case "±":
                        Display.Text = (-double.Parse(Display.Text)).ToString();
                        break;
                    case "%":
                        Display.Text = (double.Parse(Display.Text) / 100).ToString();
                        break;
                    case "+":
                    case "−":
                    case "×":
                    case "÷":
                        lastValue = double.Parse(Display.Text);
                        lastOperator = content;
                        isNewEntry = true;
                        break;
                    case "=":
                        double current = double.Parse(Display.Text);
                        switch (lastOperator)
                        {
                            case "+": current = lastValue + current; break;
                            case "−": current = lastValue - current; break;
                            case "×": current = lastValue * current; break;
                            case "÷": current = lastValue / current; break;
                        }
                        Display.Text = current.ToString();
                        lastOperator = "";
                        isNewEntry = true;
                        break;
                }
            }

            // Ajuste dinámico de fuente según longitud del número
            AdjustFontSize();
        }

        private void AdjustFontSize()
        {
            double maxFont = 36;
            double minFont = 16;
            int length = Display.Text.Length;

            if (length <= 10)
                Display.FontSize = maxFont;
            else
            {
                double newSize = maxFont - (length - 10) * 2;
                Display.FontSize = Math.Max(newSize, minFont);
            }
        }
    }
}
