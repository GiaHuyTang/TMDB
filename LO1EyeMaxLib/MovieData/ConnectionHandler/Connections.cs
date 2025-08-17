using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LO1EyeMaxLib.MovieData.ConnectionHandler
{
    internal class Connections
    {
        private readonly static string conString;

        static Connections()
        {
            // for SQL Server Express:
            //conString = "Data Source=localhost; Initial Catalog=COMP266Movies; Integrated Security=True; Encrypt=False;";
            conString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\\COMP266Movies.mdf;Integrated Security=True";

        }
        public static string ConnectionString()
        {
            return conString;
        }
    }
}
