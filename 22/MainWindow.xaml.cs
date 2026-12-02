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
            int n = 10;
            int[,] matrix = new int[n, n];

            int num = 1;
            int row = 0;
            int col = 0;

            for (int k = 0; k < 2 * n - 1; k++)
            {
                if (k % 2 == 0)
                {

                    for (int i = Math.Min(k, n - 1); i >= Math.Max(0, k - (n - 1)); i--)
                    {
                        matrix[i, k - i] = num++;
                    }
                }
                else
                {
 
                    for (int i = Math.Max(0, k - (n - 1)); i <= Math.Min(k, n - 1); i++)
                    {
                        matrix[i, k - i] = num++;
                    }
                }
            }

            DataTable dt = new DataTable();
            for (int i = 0; i < n; i++)
            {
                dt.Columns.Add(i.ToString());
            }

            for (int i = 0; i < n; i++)
            {
                DataRow newRow = dt.NewRow();
                for (int j = 0; j < n; j++)
                {
                    newRow[j] = matrix[i, j];
                }
                dt.Rows.Add(newRow);
            }

            dataGridView1.ItemsSource = dt.DefaultView;
            textBox1.Text = "Матрица заполнена змейкой (10x10)";
        }
    }
}