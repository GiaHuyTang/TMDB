using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LO1EyeMaxLib.MovieLogic.MovieUtils
{
    public class Movie
    {
        // properties
        private int id;
        private string title;
        private string director;
        private string description;
        private DateTime dateReleased;
        private int categoryId;
        private bool inTheaters;
        private string imageUrl; // new in LO4_Ex3 - also make changes to MovieDAO AND constructor


        // constuctors
        public Movie() { }

        // Selecting all Movies
        public Movie( int Id, string Title, string Description, string Director, DateTime DateReleased, string imageUrl)
        {
            this.Id = Id;
            this.Title = Title;
            this.Description = Description;
            this.Director = Director;
            this.DateReleased = DateReleased;
            this.imageUrl = imageUrl;
        }

        // Selecting Movies that are "Now Playing"
        public Movie(int Id, string Title, string Description, string Director, DateTime DateReleased, int CategoryId, bool Intheaters)
        {
            this.Id = Id;
            this.Title = Title;
            this.Description = Description;
            this.Director = Director;
            this.DateReleased = DateReleased;
            this.categoryId = CategoryId;
            this.inTheaters = Intheaters;
        }

        

        // getter and setter methods
        public int Id { get => id; set => id = value; }
        public string Title { get => title; set => title = value; }
        public string Director { get => director; set => director = value; }
        public string Description { get => description; set => description = value; }
        public DateTime DateReleased { get => dateReleased; set => dateReleased = value; }
        public int CategoryId { get => categoryId; set => categoryId = value; }
        public bool InTheaters { get => inTheaters; set => inTheaters = value; }

        public string ImageUrl { get => imageUrl; set => imageUrl = value; }

        
    }
}
