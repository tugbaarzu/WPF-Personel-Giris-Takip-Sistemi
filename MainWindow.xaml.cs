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
using MySql.Data.MySqlClient;
using System.Data;
namespace tugbaarzuyilmazpersonel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        class personeltakip
        {
            public int id { get; set; }
            public string personel_adi { get; set; }
            public string personel_soyadi { get; set; }
            public string baslangic_tarihi { get; set; }
            public string depertman { get; set; }
            public string telefon { get; set; }
            public string cikis_tarihi { get; set; }

        }

        List<personeltakip> prsliste;
       
        MySqlConnection baglanti;
        public MainWindow()
        {
            InitializeComponent();
            baglanti = new MySqlConnection("SERVER=localhost;DATABASE=personel;Uid=root;Pwd=");
            baglanti.Open();
            oku();

           


        }
        private void oku()
        {
            prsliste = new List<personeltakip>();

           // dg1.ItemsSource = LoadGrid();

            try
            {
               

                MySqlCommand komut = new MySqlCommand("SELECT * FROM personeltakip", baglanti);


                MySqlDataReader oku = komut.ExecuteReader();


                while (oku.Read())
                {
                    prsliste.Add(new personeltakip
                    {
                        id = (int)oku["id"],
                        personel_adi = oku["personel_adi"].ToString(),
                        personel_soyadi = (string)oku["personel_soyadi"],
                        baslangic_tarihi = (string)oku["baslangic_tarihi"],
                        depertman = (string)oku["depertman"],
                        telefon = (string)oku["telefon"],
                        cikis_tarihi = (string)oku["cikis_tarihi"]
                    });
                }
                oku.Close();
                dg1.ItemsSource = prsliste;

            }
            catch (MySqlException e)
            {
             
            }
        }

        private void btn1_Click(object sender, RoutedEventArgs e)
        {

            bool sonuc = veriekle(txt2.Text, txt3.Text, txt4.Text, txt5.Text, txt6.Text, txt7.Text);

            if (sonuc == true)
            {
                oku();
                MessageBox.Show("Eklendi");
            }

            else
            {
                MessageBox.Show("Hata");
            }

        }
    
        public bool veriekle(string personel_adi, string personel_soyadi, string baslangic_tarihi, string depertman, string telefon, string cikis_tarihi)
        {
            try
            {
                
                string komut = "insert into personeltakip(personel_adi,personel_soyadi,baslangic_tarihi,depertman,telefon,cikis_tarihi) values('" + personel_adi + "', '" + personel_soyadi + "', '" + baslangic_tarihi + "', '" + depertman + "', '" + telefon + "','" + cikis_tarihi + "')";
                MySqlCommand kmt = new MySqlCommand(komut, baglanti);
                kmt.ExecuteNonQuery();
                return true;
                //Veritabanına veriler eklenirse "true" değeri gönderecek
            }

            catch (MySqlException hata)
            {
                MessageBox.Show(hata.Message);
                return false;
                //Veriler eklenmezse "false" değeri dönecek
            }

        }
      
        private void btn2_Click(object sender, RoutedEventArgs e)
        {

            if (dg1.SelectedIndex == -1) return;

            personeltakip temp = (personeltakip)dg1.SelectedValue;


            try
            {

                string komut = "DELETE FROM personeltakip WHERE id=" + temp.id.ToString();
                MySqlCommand kmt = new MySqlCommand(komut, baglanti);
                kmt.ExecuteNonQuery();
             
            }

            catch (MySqlException hata)
            {
                MessageBox.Show(hata.Message);
       
            }
            oku();


        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
           // dg1.ItemsSource = context.personeltakips.ToList();
        }
      

        //private void dg1_PreviewKeyDown(object sender, KeyEventArgs e)
        //{
        //    DataGrid dg1 = sender as DataGrid;
        //    if (dg1 != null)
        //    {
        //        DataGridRow dgr = (DataGridRow)(dg1.ItemContainerGenerator.ContainerFromIndex(dg1.SelectedIndex));
        //        if (e.Key == Key.Delete && !dgr.IsEditing)
        //        {
        //            // User is attempting to delete the row
        //            var result = MessageBox.Show(
        //                "About to delete the current row.\n\nProceed?",
        //                "Delete",
        //                MessageBoxButton.YesNo,
        //                MessageBoxImage.Question,
        //                MessageBoxResult.No);
        //            e.Handled = (result == MessageBoxResult.No);
        //        }
        //    }
        //}

        
    }
}
