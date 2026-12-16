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

namespace MoziAppMySql13a1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password=;database=mozi;";
        List<string> korhatar = new List<string>() {"Válassz...","KN","12","16","18"};
        List<string> mufajok = new List<string>();
        public MainWindow()
        {
            InitializeComponent();
            mezokAlaphelyzetbe();
        }

        private void mezokAlaphelyzetbe()
        {
            tbx_cim.Text = "";
            tbx_hossz.Text = "";
            cbx_korhatar.ItemsSource = korhatar;
            cbx_korhatar.SelectedIndex = 0;
            mufajfeltolt();
            cbx_mufaj.ItemsSource = mufajok;
            cbx_mufaj.SelectedIndex = 0;
            Betoltes();
            rbn_osszes.IsChecked = true;
        }

        private void Betoltes()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    string sqlBetolt = "SELECT * FROM filmek;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlBetolt,conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dg_filmek.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + " Hiba az adatalérés során!");
                }
            }
        }

        private void mufajfeltolt()
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sqlMufaj = "SELECT DISTINCT mufaj FROM filmek;";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(sqlMufaj, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    mufajok.Add("Válassz...");
                    foreach (DataRow sor in dt.Rows)
                    {
                        mufajok.Add(sor["mufaj"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba történt!");
                }
            }
        }

        private bool szamE(string szoveg)
        {
            return int.TryParse(szoveg, out int num);
        }

        private void btn_hozzaad_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (tbx_cim.Text == "" || tbx_hossz.Text == "")
                    {
                        MessageBox.Show("A mező kitöltése kötelező!","Hiba!",MessageBoxButton.OK,MessageBoxImage.Warning);
                        return;
                    }
                    else if (!szamE(tbx_hossz.Text) || int.Parse(tbx_hossz.Text)<0 || int.Parse(tbx_hossz.Text) > 300)
                    {
                        MessageBox.Show("Hibás számadat", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (cbx_korhatar.SelectedIndex == 0)
                    {
                        MessageBox.Show("Nem választottál korhatárt!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (cbx_mufaj.SelectedIndex == 0)
                    {
                        MessageBox.Show("Nem választottál műfajt!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    conn.Open();
                    string sqlHozzaad = "INSERT INTO filmek(cim,hossz,korhatar,mufaj) VALUES(@c,@h,@k,@m); ";
                    MySqlCommand cmdHozzaad = new MySqlCommand(sqlHozzaad,conn);
                    cmdHozzaad.Parameters.AddWithValue("@c", tbx_cim.Text);
                    cmdHozzaad.Parameters.AddWithValue("@h", tbx_hossz.Text);
                    cmdHozzaad.Parameters.AddWithValue("@k", cbx_korhatar.SelectedItem.ToString());
                    cmdHozzaad.Parameters.AddWithValue("@m", cbx_mufaj.SelectedItem.ToString());
                    int eredmeny = cmdHozzaad.ExecuteNonQuery();
                    if (eredmeny == 0)
                    {
                        MessageBox.Show("Ne lett hozzáadva film!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        MessageBox.Show("A film sikeresen hozzá lett adva!", "Állapot", MessageBoxButton.OK, MessageBoxImage.Information);
                        Betoltes();
                        mezokAlaphelyzetbe();
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba az adatok elérésekor!");
                }
            }
        }

        private void btn_modosit_Click(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    if (tbx_cim.Text == "" || tbx_hossz.Text == "")
                    {
                        MessageBox.Show("A mező kitöltése kötelező!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    else if (!szamE(tbx_hossz.Text) || int.Parse(tbx_hossz.Text) < 0 || int.Parse(tbx_hossz.Text) > 300)
                    {
                        MessageBox.Show("Hibás számadat", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (cbx_korhatar.SelectedIndex == 0)
                    {
                        MessageBox.Show("Nem választottál korhatárt!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (cbx_mufaj.SelectedIndex == 0)
                    {
                        MessageBox.Show("Nem választottál műfajt!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (dg_filmek.SelectedItem == null)
                    {
                        MessageBox.Show("Nem választottál ki elemet!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    DataRowView drv = (DataRowView)dg_filmek.SelectedItem;
                    MessageBoxResult valasz = MessageBox.Show($"Biztosan módosítani szeretnéd a(z){drv["cim"]} című filmet?", "Film módosítása", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning);
                    if (valasz != MessageBoxResult.Yes)
                    {
                        return;
                    }

                    conn.Open();
                    string sqlModosit = "UPDATE filmek SET cim=@c, hossz=@h, korhatar=@k, mufaj=@m WHERE id=@id";
                    MySqlCommand cmdModosit = new MySqlCommand(sqlModosit, conn);
                    cmdModosit.Parameters.AddWithValue("@c", tbx_cim.Text);
                    cmdModosit.Parameters.AddWithValue("@h", tbx_hossz.Text);
                    cmdModosit.Parameters.AddWithValue("@k", cbx_korhatar.SelectedItem.ToString());
                    cmdModosit.Parameters.AddWithValue("@m", cbx_mufaj.SelectedItem.ToString());
                    cmdModosit.Parameters.AddWithValue("@id", drv["id"]);

                    int eredmeny = cmdModosit.ExecuteNonQuery();
                    if (eredmeny == 0)
                    {
                        MessageBox.Show("Ne lett módosítva film!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else
                    {
                        MessageBox.Show("A film sikeresen módosítva lett!", "Film módosítása", MessageBoxButton.OK, MessageBoxImage.Information);
                        Betoltes();
                        mezokAlaphelyzetbe();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba az adatok elérésekor!");
                }
            }
        }

        private void btn_torles_Click(object sender, RoutedEventArgs e)
        {
            if (dg_filmek.SelectedItem == null)
            {
                MessageBox.Show("Nem választottál ki elemet!", "Hiba!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DataRowView drv = (DataRowView)dg_filmek.SelectedItem;
            MessageBoxResult valasz = MessageBox.Show($"Biztosan törölni szeretnéd a(z){drv["cim"]} című filmet?","",MessageBoxButton.YesNoCancel,MessageBoxImage.Warning);
            if (valasz != MessageBoxResult.Yes)
            {
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sqlTorol = "DELETE FROM filmek WHERE id=@id;";
                MySqlCommand cmdTorol = new MySqlCommand(sqlTorol, conn);
                cmdTorol.Parameters.AddWithValue("@id",drv["id"]);
                cmdTorol.ExecuteNonQuery();
            }
            Betoltes();
        }

        private void btn_frissites_Click(object sender, RoutedEventArgs e)
        {
            mezokAlaphelyzetbe();
        }

        private void rbn_osszes_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = (RadioButton)sender;
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string sql;
                string rb_valasztas = rb.Content.ToString();
                if (rb_valasztas=="Összes")
                {
                    sql = "SELECT * FROM filmek;";
                }
                else
                {
                    sql = $"SELECT * FROM filmek WHERE korhatar = '{rb_valasztas}';";
                }
                MySqlDataAdapter da = new MySqlDataAdapter(sql,conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dg_filmek.ItemsSource = dt.DefaultView;
            }
        }

        private void dg_filmek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dg_filmek.SelectedItem==null)
            {
                return;
            }
            DataRowView drv = dg_filmek.SelectedItem as DataRowView;
            tbx_cim.Text = drv["cim"].ToString();
            tbx_hossz.Text = drv["hossz"].ToString();
            cbx_korhatar.SelectedItem = drv["korhatar"].ToString();
            cbx_mufaj.SelectedItem = drv["mufaj"].ToString();
        }
    }
}
