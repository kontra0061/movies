using System;
using System.Windows;

namespace MovieApp
{
    public partial class MainWindow : Window
    {
        private MovieRepository movieRepository;

        public MainWindow()
        {
            InitializeComponent();

            movieRepository = new MovieRepository("Movie.db");
            LoadMovies();
        }

        private void LoadMovies(string tagFilter = "")
        {
            MoviesListView.ItemsSource = movieRepository.GetMovies(tagFilter);
        }

        private void AddMovieButton_Click(object sender, RoutedEventArgs e)
        {
            var movie = new Movie
            {
                Title = TitleTextBox.Text,
                Description = DescriptionTextBox.Text,
                Tags = TagsTextBox.Text,
                ReleaseDate = ReleaseDatePicker.SelectedDate ?? DateTime.Now
            };
            movieRepository.AddMovie(movie);
            LoadMovies();
            ClearInputs();
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            LoadMovies(TagFilterTextBox.Text);
        }

        private void ClearInputs()
        {
            TitleTextBox.Clear();
            DescriptionTextBox.Clear();
            TagsTextBox.Clear();
            ReleaseDatePicker.SelectedDate = null;
        }
    }
}
