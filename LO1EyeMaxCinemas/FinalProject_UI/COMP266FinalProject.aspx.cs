using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using LO1EyeMaxLib.MovieLogic.MovieUtils;

namespace LO1EyeMaxCinemas.FinalProject_UI
{
    public partial class COMP266FinalProject : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            // when first time visit page, it will load now_playing movies ( default one )
            if (!IsPostBack)
            {
                MovieUtilities movieUtilities = new MovieUtilities();

                List<MovieTMDB> movieTMDBs = await movieUtilities.SelectMoviesTMDBAsync("now_playing");

                grdMoviesFromTMDB.DataSource = movieTMDBs;
                grdMoviesFromTMDB.DataBind();
            }

        }

        protected async void ddlMoviesTMDB_SelectedIndexChanged(object sender, EventArgs e)
        {
            // get select type from dropdownlist
            string selectType = ddlMoviesTMDB.SelectedValue;
            
            // get instance from MovieUtilities
            MovieUtilities movieUtilities = new MovieUtilities();

            // get movies List based on select type
            List<MovieTMDB> movieTMDBs = await movieUtilities.SelectMoviesTMDBAsync(selectType);
            
            // Change datasource and data binding in grdMoviesFromTMDB
            grdMoviesFromTMDB.DataSource = movieTMDBs;
            grdMoviesFromTMDB.DataBind();
        }
    }
}