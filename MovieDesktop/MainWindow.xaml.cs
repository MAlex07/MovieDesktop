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

namespace MovieDesktop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int selectedMovieId;

        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgMovies.ItemsSource = Database.GetMovies();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nem sikerült kapcsolódni az adatbázishoz!!\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void dgMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgMovies.SelectedItem is Movie film)
            {
                selectedMovieId = film.Id;

                tbTitle.Text = film.Title;
                tbGenre.Text = film.Genre;
                tbYear.Text = film.Year.ToString();
                tbRating.Text = film.Rating.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (dgMovies.SelectedItem is Movie file)
            {
                if (string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbGenre.Text) || string.IsNullOrWhiteSpace(tbYear.Text) || string.IsNullOrWhiteSpace(tbRating.Text))
                {
                    MessageBox.Show("Minden mező kitöltése kotelező!", "Figylemeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                else if (!int.TryParse(tbYear.Text, out int year))
                {
                    MessageBox.Show("Megjelenés éve csak szám lehet!", "Figylemeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else if (!double.TryParse(tbRating.Text, out double rating))
                {
                    MessageBox.Show("Az értékelés csak szám lehet!", "Figylemeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                else
                {
                    try
                    {
                        Database.UpdateMvie(selectedMovieId, tbTitle.Text, tbGenre.Text, year, rating);
                        dgMovies.ItemsSource = Database.GetMovies();
                        MessageBox.Show("Sikeres módosítás!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Nem sikerült kapcsolódni az adatbázishoz!!\n" + ex.Message, "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    tbTitle.Clear();
                    tbGenre.Clear();
                    tbYear.Clear();
                    tbRating.Clear();
                }

            }
            else
            {
                MessageBox.Show("Nincs kiválasztott film!", "Figylemeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}