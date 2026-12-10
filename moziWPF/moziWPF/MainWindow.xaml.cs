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
using MySqlConnector;
using System.Data;

namespace moziWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password=;database=mozi;";
        List<string> korhatarlista = new List<string>() {"válassz...", "KN", "12", "16", "18" };
        List<string> mufajlista = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
            mezokalaphelyzet();
        }

        private void Betoltes()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
                try
                {
                            conn.Open();
                            string sqlBetolt = "Select * from filmek;";
                            MySqlDataAdapter adapter = new MySqlDataAdapter(sqlBetolt, conn);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                    DG_filmek.ItemsSource = dt.DefaultView;

                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
        }

        private void mufajFeltolt()
        {
            using(MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sqlMufaj = "SELECT DISTINCT mufaj FROM `filmek` WHERE 1;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlMufaj,conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    mufajlista.Add("válassz...");
                    foreach (DataRow sor in dt.Rows)
                    {
                        mufajlista.Add(sor["mufaj"].ToString());
                        
                    }
                    
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem "+ex.Message);
                }
            }
        }

        private void BT_hozzaad_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (TB_cim.Text=="" || TB_hossz.Text=="")
                    {
                        MessageBox.Show("A cim és hossz kötelező","Hiba!",MessageBoxButton.OK,MessageBoxImage.Warning);
                        return;
                    }
                    else if (!szamE(TB_hossz.Text) || int.Parse(TB_hossz.Text)<0 || int.Parse(TB_hossz.Text) > 300)
                    {
                        MessageBox.Show("Hibás számadat", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (CB_korhatar.SelectedIndex == 0)
                    {
                        MessageBox.Show("Válassz egy korhatárt", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (CB_mufaj.SelectedIndex == 0)
                    {
                        MessageBox.Show("Válassz egy mufajt", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    conn.Open();
                    string sqlHozzaad = "insert into filmek(cim,hossz,korhatar,mufaj) Values (@c,@h,@k,@m);";

                    MySqlCommand cmdHozzaad = new MySqlCommand(sqlHozzaad,conn);
                    cmdHozzaad.Parameters.AddWithValue("@c", TB_cim.Text);
                    cmdHozzaad.Parameters.AddWithValue("@h", TB_hossz.Text);
                    cmdHozzaad.Parameters.AddWithValue("@k", CB_korhatar.SelectedItem.ToString());
                    cmdHozzaad.Parameters.AddWithValue("@m", CB_mufaj.SelectedItem.ToString());

                    int result =cmdHozzaad.ExecuteNonQuery();
                    if (result == 0)
                    {
                        MessageBox.Show("nem lett hozzáadva", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        MessageBox.Show("A film hozzá let adva", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        mezokalaphelyzet();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
        }

        private void mezokalaphelyzet()
        {
            TB_cim.Text = "";
            TB_hossz.Text = "";
            CB_korhatar.ItemsSource = korhatarlista;
            mufajFeltolt();
            CB_mufaj.ItemsSource = mufajlista;
            CB_korhatar.SelectedIndex = 0;
            CB_mufaj.SelectedIndex = 0;
            RB_osszes.IsChecked=true;
            Betoltes();
        }

        private void BT_modosit_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (DG_filmek.SelectedItem==null)
                    {
                        MessageBox.Show("Nincs kiválasztott elem", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (TB_cim.Text == "" || TB_hossz.Text == "")
                    {
                        MessageBox.Show("A cim és hossz kötelező", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else if (!szamE(TB_hossz.Text) || int.Parse(TB_hossz.Text) < 0 || int.Parse(TB_hossz.Text) > 300)
                    {
                        MessageBox.Show("Hibás számadat", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (CB_korhatar.SelectedIndex == 0)
                    {
                        MessageBox.Show("Válassz egy korhatárt", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (CB_mufaj.SelectedIndex == 0)
                    {
                        MessageBox.Show("Válassz egy mufajt", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    DataRowView dtr = (DataRowView)DG_filmek.SelectedItem;

                    MessageBoxResult valasz = MessageBox.Show($"Biztosan mododsitot a(z) {dtr["cim"]} című filmet?", "Tőrlés megerősítése!", MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.No);
                    if (valasz != MessageBoxResult.Yes) {
                        mezokalaphelyzet();
                        return;
                    } 
                        conn.Open();
                    string sqlModosit = "update filmek set cim=@c,hossz=@h,korhatar=@k,mufaj=@m where id=@id";

                    MySqlCommand cmdModosit = new MySqlCommand(sqlModosit, conn);
                    cmdModosit.Parameters.AddWithValue("@c", TB_cim.Text);
                    cmdModosit.Parameters.AddWithValue("@h", TB_hossz.Text);
                    cmdModosit.Parameters.AddWithValue("@k", CB_korhatar.SelectedItem.ToString());
                    cmdModosit.Parameters.AddWithValue("@m", CB_mufaj.SelectedItem.ToString());
                    cmdModosit.Parameters.AddWithValue("@id", dtr["id"]);

                    int result = cmdModosit.ExecuteNonQuery();
                    if (result == 0)
                    {
                        MessageBox.Show("nem lett módosítva!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else
                    {
                        MessageBox.Show($"A(z) {dtr["cim"]} című film adatai módosulva lett!", "Módosítás állapota!", MessageBoxButton.OK, MessageBoxImage.Information);
                        mezokalaphelyzet();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("problem " + ex.Message);
                }
            }
        }

        private void BT_torol_Click(object sender, RoutedEventArgs e)
        {
            if (DG_filmek.SelectedItem == null)
            {
                MessageBox.Show("Nincs kiválasztott elem", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            DataRowView drv = (DataRowView)DG_filmek.SelectedItem;
            MessageBoxResult valasz = MessageBox.Show($"Biztosan törlöd a(z) {drv["cim"]} című filmet?","Tőrlés megerősítése!",MessageBoxButton.YesNoCancel,MessageBoxImage.Question,MessageBoxResult.No);
            if (valasz != MessageBoxResult.Yes) return;
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                    string sqlTorol = "Delete from filmek where id=@id;";
                    MySqlCommand cmdTorol=new MySqlCommand(sqlTorol, conn);
                    cmdTorol.Parameters.AddWithValue("@id", drv["id"]);
                    int result = cmdTorol.ExecuteNonQuery();
                if (result==1)
                {
                    MessageBox.Show($"Sikeresen törölve a(z) {drv["cim"]} című film.", "Tőrlés állapota!", MessageBoxButton.OK, MessageBoxImage.Information);
                    mezokalaphelyzet();
                }
            }
        }

        private void BT_frissit_Click(object sender, RoutedEventArgs e)
        {
            mezokalaphelyzet();
        }

        private void RB_osszes_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                string sql;
                string rb_valasz = rb.Content.ToString();
                if (rb_valasz == "Összes")
                {
                    sql = "select * from filmek";
                }
                else
                {
                    sql = $"select * from filmek where korhatar='{rb_valasz}'";
                }
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                DG_filmek.ItemsSource = dt.DefaultView;
            }
        }

        private void DG_filmek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DG_filmek.SelectedItem==null)
            {
                return;
            }
            DataRowView drv = DG_filmek.SelectedItem as DataRowView;
            TB_cim.Text=drv["cim"].ToString();
            TB_hossz.Text=drv["hossz"].ToString();
            CB_korhatar.SelectedItem=drv["korhatar"].ToString();
            CB_mufaj.SelectedItem=drv["mufaj"].ToString();
        }
        private bool szamE(string szoveg)
        {
            return int.TryParse(szoveg, out int szam);
        }
    }
}
