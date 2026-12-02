using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _22
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click_1(object sender, RoutedEventArgs e)
        {
            int n = 15;
            int[,] a = new int[n, n];
            Random rand = new Random();

            // 1. Заполняем двумерный массив случайными числами
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    a[i, j] = rand.Next(-100, 100); // Исправлен минус
                }
            }

            // 2. Выводим массив в DataGrid через DataTable
            DataTable dt = new DataTable();
            for (int i = 0; i < n; i++)
            {
                dt.Columns.Add(i.ToString());
            }
            for (int i = 0; i < n; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < n; j++)
                {
                    row[j] = a[i, j];
                }
                dt.Rows.Add(row);
            }
            dataGridView1.ItemsSource = dt.DefaultView;

            // 3. Поиск максимального элемента на дополнительной диагонали
            int m = int.MinValue;
            for (int i = 0; i < n; i++)
            {
                // Дополнительная диагональ: индекс столбца = (n - 1 - i)
                if (a[i, n - 1 - i] > m) // Исправлено тире на минус
                {
                    m = a[i, n - 1 - i];
                }
            }

            // 4. Вывод результата
            textBox1.Text = $"Максимум на доп. диагонали: {m}";
        }
    }
}