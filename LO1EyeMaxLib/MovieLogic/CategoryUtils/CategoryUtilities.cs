using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LO1EyeMaxLib.MovieData;

namespace LO1EyeMaxLib.MovieLogic.CategoryUtils
{
    internal class CategoryUtilities
    {
        public List<Category> GetCategories()
        {
            MovieDAO movieDAO = new MovieDAO();
            return movieDAO.GetAllCategories();
        }
    }
}
