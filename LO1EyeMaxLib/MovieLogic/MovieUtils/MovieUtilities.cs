using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LO1EyeMaxLib.MovieData;
using LO1EyeMaxLib.MovieService;

namespace LO1EyeMaxLib.MovieLogic.MovieUtils
{
    public class MovieUtilities
    {
        // Loic Tier passed the request for Data on to the DAO layer of the Data Tier
        public List<Movie> SelectAll()
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.MovieSelectAll();
        }
        public List<Movie> SelectByCategory(int categoryId)
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.MovieSelectByCategory(categoryId);
        }

        public static List<Movie> NowPlayingMovie()
        {
            return new MovieDAO().NowPlayingMovies();
        }

        // we need an Asynchronous method that combines local data from SelectAllByCategory(int categoryId)
        // with an async Web API call to get the movie poster image url
        public async Task<List<Movie>> SelectAllMovieWithPosterByCategoryAsync(int categoryId)
        {
            // get the lists of movies from our local database
            List<Movie> movies = SelectByCategory(categoryId);

            // create an instance of image service
            ImageService service = new ImageService();

            // loop over our movies, look up the poster url and add it to the movie.ImageUrl property

            foreach(Movie movie in movies)
            {
                // call the serivce layer to get the image url and add it to the movie object
                // GetPosterImageAsync returns a Task<string>
                // the await statement, waits for the task to finish and pulls the string out of it
                movie.ImageUrl = await service.getPosterImageAsync(movie.Title);
            }

            // return the list of movie with image Url
            return movies;
        }

        // method for final project COMP266
        public async Task<List<MovieTMDB>> SelectMoviesTMDBAsync(string searchTypeList)
        {

            // create an instance of image service
            ImageService service = new ImageService();

            // return List of movies based on search type from service
            List<MovieTMDB> movieTMDBs = await service.getMoviesTMDBAsync(searchTypeList);

            return movieTMDBs;
        }

        public void AddNewMovie(Movie movie)
        {
            MovieDAO movieDAO = new MovieDAO();
            movieDAO.InsertMovie(movie);
        }

    }
}
