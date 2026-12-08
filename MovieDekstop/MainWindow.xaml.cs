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

namespace MovieDekstop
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
            } catch (Exception ex)
            {
                MessageBox.Show("Nem sikerült kapcsolódni az adatbázsihoz\n" 
                    + ex.Message, "Adatbázis hiba", MessageBoxButton.OK,
                    MessageBoxImage.Error);

                Application.Current.Shutdown();
            }
        }

        private void dgMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                selectedMovieId = film.Id;
                tbTitle.Text=film.Title;
                tbGenre.Text=film.Genre;
                tbYear.Text=film.Year.ToString();
                tbRate.Text=film.Rating.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                if(string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbGenre.Text)||
                    string.IsNullOrWhiteSpace(tbYear.Text) || string.IsNullOrWhiteSpace(tbRate.Text))
                {
                    MessageBox.Show(
                        "Mindewn mező kitöltése kötelező!",
                        "Figyelmeztetés",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
                else if(!int.TryParse(tbYear.Text, out var year))
                {
                    MessageBox.Show(
                        "A megjelenés éve csak szám lehet",
                        "Figyelmeztetés",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
                else if (!double.TryParse(tbRate.Text, out double rate))
                {
                    MessageBox.Show(
                        "Az értékelés csak szám lehet",
                        "Figyelmeztetés",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
                else
                {
                    try
                    {
                        Database.updateMovie(selectedMovieId, tbTitle.Text, tbGenre.Text, year, rate);
                        dgMovies.ItemsSource = Database.GetMovies();

                        MessageBox.Show(
                        "A FILM ADATAI SIKERESEK",
                        "Jó",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                       
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show(
                        "Hiba történt  amódosításban\n" + ex.Message,
                        "Hiba",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                        
                    }
                    tbTitle.Clear();
                    tbGenre.Clear();
                    tbYear.Clear();
                    tbRate.Clear();
                }
            }
            else
            {
                MessageBox.Show(
                    "Elösször válasszon ki egy filmet!",
                    "Figyelmeztetés",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning); return;
            }
        }
    }
}