using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LO1EyeMaxLib.MovieData.ConnectionHandler;
using LO1EyeMaxLib.MovieLogic.CategoryUtils;
using LO1EyeMaxLib.MovieLogic.FactUtils;
using LO1EyeMaxLib.MovieLogic.MovieUtils;

namespace LO1EyeMaxLib.MovieData
{
    internal class MovieDAO
    {
        public List<Movie> MovieSelectAll()
        {

            List<Movie> movies = new List<Movie>();

            SqlConnection con = new SqlConnection(Connections.ConnectionString());

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText = "SELECT Id, Title, Director, Description, DateReleased FROM Movies";
            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    movies.Add(
                        new Movie(
                            (int)reader["Id"],
                            (string)reader["Title"],
                            (string)reader["Description"],
                            (string)reader["Director"],
                            (DateTime)reader["DateReleased"],
                            ""
                            ));
                }
                con.Close();
            }
            return movies;
        }

        public List<Movie> NowPlayingMovies()
        {
            List<Movie> movies = new List<Movie>();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText = @"SELECT Id, Title, Director, Description, DateReleased,CategoryId, InTheaters 
                                                        FROM Movies WHERE InTheaters = 1";

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    movies.Add(
                        new Movie(
                            (int)reader["Id"],
                            (string)reader["Title"],
                            (string)reader["Description"],
                            (string)reader["Director"],
                            (DateTime)reader["DateReleased"],
                            (int)reader["CategoryId"],
                            (bool)reader["InTheaters"]
                    ));
                }
            }
            return movies;
        }

        public List<Movie> MovieSelectByCategory(int categoryId)
        {
            List<Movie> movies = new List<Movie>();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;

            cmd.CommandText = @"SELECT Id, Title, Director, Description, DateReleased,CategoryId, InTheaters 
                                                        FROM Movies WHERE CategoryId = @CategoryId";
            cmd.Parameters.AddWithValue("@CategoryId", categoryId);

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    movies.Add(
                        new Movie(
                            (int)reader["Id"],
                            (string)reader["Title"],
                            (string)reader["Description"],
                            (string)reader["Director"],
                            (DateTime)reader["DateReleased"],
                            (int)reader["CategoryId"],
                            (bool)reader["InTheaters"]
                    ));
                }
            }
            return movies;
        }

        public List<Category> GetAllCategories()
        {
            List<Category> categories = new List<Category>();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());

            SqlCommand cmd = new SqlCommand();
            cmd.Connection= con;

            cmd.CommandText = "SELECT CategoryID, Description FROM Categories";
            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    categories.Add(
                        new Category(
                            (int)reader["CategoryID"],
                            (string)reader["Description"]
                            ));
                }
                con.Close();

            }
            return categories;  
        }
        public void InsertMovie(Movie newMovie)
        {
            using (SqlConnection con = new SqlConnection(Connections.ConnectionString()))
            {
                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                cmd.CommandText = @"INSERT INTO Movies 
                            (Title, Director, DateReleased, Description, CategoryId, InTheaters)
                            VALUES 
                            (@Title, @Director, @DateReleased, @Description, @CategoryId, @InTheaters)";

                cmd.Parameters.AddWithValue("@Title", newMovie.Title);
                cmd.Parameters.AddWithValue("@Director", newMovie.Director);
                cmd.Parameters.AddWithValue("@DateReleased", newMovie.DateReleased);
                cmd.Parameters.AddWithValue("@Description", newMovie.Description);
                cmd.Parameters.AddWithValue("@CategoryId", newMovie.CategoryId);
                cmd.Parameters.AddWithValue("@InTheaters", newMovie.InTheaters);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }


        // LO2_Ex
        public Fact SelectRandomFact()
        {
            Fact randomFact = new Fact();
            SqlConnection con = new SqlConnection(Connections.ConnectionString());

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = @"SELECT TOP 1 FactId, Fact FROM MovieFacts ORDER BY NEWID();";

            using (con)
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read()) // You must call Read() to move to the first row
                {
                    randomFact = new Fact(
                        (int)reader["FactId"],
                        (string)reader["Fact"]
                    );
                }

            }

            return randomFact;
        }

    }
}
