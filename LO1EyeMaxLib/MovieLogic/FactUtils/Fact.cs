using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LO1EyeMaxLib.MovieLogic.FactUtils
{
    public class Fact
    {
        private int id;
        private string factText;

        public int Id { get => id; set => id = value; }
        public string FactText { get => factText; set => factText = value; }


        public Fact() { }
        public Fact(int id, string factText)
        {
            Id = id;
            FactText = factText;
        }
    }
}
