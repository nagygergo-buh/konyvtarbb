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

namespace jelszogeneratorWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static string LowerCase = "abcdefghijklmnopqrstuvwxyz";
        private static string UpperCase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static string Numbers = "0123456789";
        private static string SpecialCharacters = "!@#$%^&*()-_+=|<>?{}[]~,.";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BT_newPass_Click(object sender, RoutedEventArgs e)
        {
            string chars = LowerCase;
            int length = (int)SL_slider.Value;
            if (CHB_usenumbers.IsChecked==true)
            {
                chars += Numbers;
            }
            if (CHB_usecapital.IsChecked==true)
            {
                chars += UpperCase;
            }
            if (CHB_usespecial.IsChecked==true)
            {
                chars += SpecialCharacters;
            }
            Random random = new Random();
            char[] password = new char[length];
            for (int i = 0; i < length; i++)
            {
                int index=random.Next(chars.Length);
                password[i] = chars[index];
            }
            TB_passout.Text = String.Join("",password);
        }

        private void BT_copy_Click(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(TB_passout.Text);
            MessageBox.Show("A jelszó vágólapra került");
        }

        private void SL_slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            TB_pwdlenght.Text = $"Hossz: {(int)SL_slider.Value}";
        }
    }
}
