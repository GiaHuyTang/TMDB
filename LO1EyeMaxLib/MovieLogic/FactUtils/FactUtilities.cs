using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LO1EyeMaxLib.MovieData;

namespace LO1EyeMaxLib.MovieLogic.FactUtils
{
    internal class FactUtilities
    {
        public Fact Select()
        {
            return new MovieDAO().SelectRandomFact();
        }
    }
}
