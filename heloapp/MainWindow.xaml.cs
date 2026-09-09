using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace heloapp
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

        private void BT_hello_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TB_kerenev.Text) || int.TryParse(TB_kerenev.Text,out int kerenev) || int.TryParse(TB_vezenev.Text, out int vazenev))
            {
                MessageBox.Show("A *-al jelölt-et ki kell tölteni! vagy számot adtál meg","problem",MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }
            MessageBox.Show($"Szia {TB_kerenev.Text} {TB_vezenev.Text}\nHogy vagy?");
        }
    }
}
