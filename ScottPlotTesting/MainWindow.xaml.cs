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

namespace ScottPlotTesting
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double ourPeriod = 0.1;

        public MainWindow()
        {
            InitializeComponent();

            var samplex = new double[1024];
            var sampley = new double[1024];

            for (int index = 0; index < samplex.Length; index++)
            {
                samplex[index] = index;
                sampley[index] = System.Math.Sin(index * ourPeriod);
            }

            SamplePlot.Plot.Add.Scatter(samplex, sampley);
            SamplePlot.Refresh();

            Period.Items.Add("1");
            Period.Items.Add("5");
            Period.Items.Add("10");
        }

        private void Period_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var cb = sender as ComboBox;
            var seladd = e.AddedItems;

            var plotthing = SamplePlot;

            var samplex = new double[1024];
            var sampley = new double[1024];

            ourPeriod += 0.2;

            for (int index = 0; index < samplex.Length; index++)
            {
                samplex[index] = index;
                sampley[index] = System.Math.Sin(index * ourPeriod);
            }

            SamplePlot.Plot.Clear();
            SamplePlot.Plot.Add.Scatter(samplex, sampley);
            SamplePlot.Refresh();
        }
    }
}