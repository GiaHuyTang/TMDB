using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LO1EyeMaxLib.MovieLogic.MovieUtils;

namespace LO1EyeMaxCinemas
{
    public partial class AllMoviesShowPosterText : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        // NOTE: must add Async = "true" to aspx page directives(rather than use .Configuration
        protected async void btnShowPoster_Click(object sender, EventArgs e)
        {
            int movieCategoryId = Int32.Parse(txtCategoryId.Text);

            // get MovieUtilities layer object
            MovieUtilities movieUtilities = new MovieUtilities();

            // get the list<movies with Image URLs
            var movies = await movieUtilities.SelectAllMovieWithPosterByCategoryAsync(movieCategoryId);

            // did we get any match movies
            if(movies.Count > 0)
            {
                // put the image url in the image on the page 
                // from the first movie in the list
                imgMoviePoster.ImageUrl = movies[0].ImageUrl;
            }
            else
            {
                // no movies in this category, show the "no image"
                imgMoviePoster.ImageUrl = "~/Images/no-image.png";
            }
        }
    }
}