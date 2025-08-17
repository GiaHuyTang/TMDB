using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LO1EyeMaxLib.MovieLogic.CategoryUtils
{
    public class Category
    {
        private int id;
        private string description;

        public Category()
        {
        }

        public Category(int id, string description)
        {
            this.Id = id;
            this.Description = description;
        }

        public int Id { get => id; set => id = value; }
        public string Description { get => description; set => description = value; }
        
    }
}
