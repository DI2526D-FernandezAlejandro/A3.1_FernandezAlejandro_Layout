using System.Windows;
using System.Windows.Controls;

namespace A3._2._6_Calculadora_Dinamica
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            CrearBotonesDinamicos();
        }

        private void CrearBotonesDinamicos()
        {
            // Botones 1 al 9
            int numero = 1;

            // Se llenan las filas de abajo hacia arriba
            for (int fila = 3; fila >= 1; fila--)
            {
                for (int col = 0; col < 3; col++)
                {
                    Button btn = new Button
                    {
                        Content = numero.ToString(),
                        FontSize = 24,
                        Margin = new Thickness(5)
                    };

                    btn.Click += Button_Click;

                    Grid.SetRow(btn, fila);
                    Grid.SetColumn(btn, col);

                    BotonesGrid.Children.Add(btn);

                    numero++;
                }
            }

            // Otros botones estáticos
            AgregarBoton("0", 4, 0, 2); // botón 0 ocupa 2 columnas
            AgregarBoton(".", 4, 2);
            AgregarBoton("=", 4, 3);

            // Operaciones
            AgregarBoton("C", 0, 0);
            AgregarBoton("±", 0, 1);
            AgregarBoton("%", 0, 2);
            AgregarBoton("÷", 0, 3);

            AgregarBoton("×", 1, 3);
            AgregarBoton("−", 2, 3);
            AgregarBoton("+", 3, 3);
        }

        private void AgregarBoton(string contenido, int fila, int columna, int colspan = 1)
        {
            Button btn = new Button
            {
                Content = contenido,
                FontSize = 24,
                Margin = new Thickness(5)
            };
            btn.Click += Button_Click;

            Grid.SetRow(btn, fila);
            Grid.SetColumn(btn, columna);

            if (colspan > 1)
                Grid.SetColumnSpan(btn, colspan);

            BotonesGrid.Children.Add(btn);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            string valor = btn.Content.ToString();

            // Ejemplo simple: reemplaza el display si es número
            if (Display.Text == "0")
                Display.Text = valor;
            else
                Display.Text += valor;
        }
    }
}
