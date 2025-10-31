using MovieApp;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

public class MovieRepository
{
    private string connectionString;

    public MovieRepository(string dbPath)
    {
        connectionString = $"Data Source={dbPath};Version=3;";

            
    }

    public List<Movie> GetMovies(string tagFilter = "")
    {
        var movies = new List<Movie>();
        using (var connection = new SQLiteConnection(connectionString))
        {
            connection.Open();
            string query = "SELECT * FROM Movies";
            if (!string.IsNullOrWhiteSpace(tagFilter))
            {
                query += " WHERE Tags LIKE @TagFilter";
            }

            using (var command = new SQLiteCommand(query, connection))
            {
                if (!string.IsNullOrWhiteSpace(tagFilter))
                {
                    command.Parameters.AddWithValue("@TagFilter", $"%{tagFilter}%");
                }

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        movies.Add(new Movie
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Description = reader.GetString(2),
                            Tags = reader.GetString(3),
                            ReleaseDate = DateTime.Parse(reader.GetString(4))
                        });
                    }
                }
            }
        }
        return movies;
    }

    public void AddMovie(Movie movie)
    {

        using (var connection = new SQLiteConnection(connectionString))
        {
            connection.Open();
            string query = "INSERT INTO Movies (Title, Description, Tags, ReleaseDate) VALUES (@Title, @Description, @Tags, @ReleaseDate)";
            using (var command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", movie.Title);
                command.Parameters.AddWithValue("@Description", movie.Description);
                command.Parameters.AddWithValue("@Tags", movie.Tags);
                command.Parameters.AddWithValue("@ReleaseDate", movie.ReleaseDate.ToString("yyyy-MM-dd"));
                command.ExecuteNonQuery();
            }
        }
    }
}
