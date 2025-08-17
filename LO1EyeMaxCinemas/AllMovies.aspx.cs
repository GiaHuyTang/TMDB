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
    public partial class AllMovies : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MovieUtilities movieUtilities = new MovieUtilities();

                List<Movie> movies = await movieUtilities.SelectAllMovieWithPosterByCategoryAsync(1);

                grdMoviesByCategory.DataSource = movies;
                grdMoviesByCategory.DataBind();
            }
        }

        protected async void frnMovies_ItemInserted(object sender, FormViewInsertedEventArgs e)
        {
            int categoryId = ddlCategories.SelectedIndex + 1;
            MovieUtilities movieUtilities = new MovieUtilities();

            List<Movie> movies = await movieUtilities.SelectAllMovieWithPosterByCategoryAsync(categoryId);

            grdMoviesByCategory.DataSource = movies;
            grdMoviesByCategory.DataBind();
        }

        protected async void ddlCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            int categoryId = ddlCategories.SelectedIndex + 1;
            MovieUtilities movieUtilities = new MovieUtilities();

            List<Movie> movies = await movieUtilities.SelectAllMovieWithPosterByCategoryAsync(categoryId);

            grdMoviesByCategory.DataSource = movies;
            grdMoviesByCategory.DataBind();
        }
    }
}