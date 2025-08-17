using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LO1EyeMaxLib.MovieLogic.MovieUtils
{
    public class MovieTMDB
    {
        // properties
        public int id { get; set; }
        public string title { get; set; }
        public string overview { get; set; }
        public string poster_path { get; set; }
        public decimal vote_average { get; set; }
        public int vote_count { get; set; }

    }
}
