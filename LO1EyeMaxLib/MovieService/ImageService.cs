using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using LO1EyeMaxLib.MovieLogic.MovieUtils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace LO1EyeMaxLib.MovieService
{
    // NOTE: this code uses a variation of syntax as an alternative to LO3 How to use a WEBAPI example
    public class ImageService
    {
        // here we use the API key, not the Bearer Token
        // the API Key is from TMDB: https://www.themoviedb.org/settings/api
        private const string apiKey = "eb83b88fcbe51de3ebf4cb714454d7a4";
        // TMDB request base url
        private const string basesUrl = "https://api.themoviedb.org/3";
        // the base url for thumbnail size (w92) poster images
        private const string imageBaseUrl = "https://image.tmdb.org/t/p/w92";

        private static HttpClient client = new HttpClient();

        // create async method that accepts a string movie title and returns a Task 
        public async Task<List<MovieTMDB>> getMoviesTMDBAsync(string SearchListType)
        {
            // building the URL for the API call
            string url = $"{basesUrl}/movie/{SearchListType}?api_key={apiKey}&language=en-US&page=1";

            // create the HttpRequest
            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("Accept", "application/json");

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.SendAsync(request);
                    response.EnsureSuccessStatusCode(); // Ensure successful response

                    var payload = await response.Content.ReadAsStringAsync();
                    var results = JObject.Parse(payload)["results"]; // Get "results" array

                    // Return an empty list if no movies are found
                    if (!results.HasValues)
                    {
                        return new List<MovieTMDB>();
                    }

                    // Deserialize the results into the MovieTMDB model
                    return results.ToObject<List<MovieTMDB>>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return new List<MovieTMDB>(); // Return an empty list in case of an error
            }

        }

        public async Task<string> getPosterImageAsync(string title)
        {
            // building the URL for the API call
            string url = $"{basesUrl}/search/movie?api_key={apiKey}&query={title}&include_adult=false&language=en-US&page=1";

            // create the HttpRequest
            var request = new HttpRequestMessage(HttpMethod.Get, url) ;

            // add a header for the type of data to receive in response
            request.Headers.Add("Accept", "application/json");

            // send the request
            try
            {
               // send the request and make the threaded call to API
               var response = await client.SendAsync(request);

                // ensure the result is successful
                response.EnsureSuccessStatusCode();

                // if we have good result - extract the search result from the HttpReponseMessage
                // as a JSON String
                var payLoad = await response.Content.ReadAsStringAsync();

                // parse JSON payload into JSON Object
                // var results = JObject.Parse(payLoad); // whole payload: object with page properties
                // var results = JObject.Parse(payLoad)["page"]; // an interger
                // var results = JObject.Parse(payLoad)["results"]; // an array
                var results = JObject.Parse(payLoad)["results"]; // get the "results" array of movie object

                // if the results array is empty ( 0 elements = no match for title )
                // then return the no-image path
                if (!results.HasValues)
                { 
                    // no results guard caluse
                    return "~/Images/no-image.png";
                }

                // we have at least one result = return the first (0th) element
                // extract the "poster_path" property from the object in the
                // results JSON array
                var image = results[0]["poster_path"].ToString();

                // return the complete image url with the poster path
                return $"{imageBaseUrl}{image}";

            }
            catch (Exception ex)
            {
                //log or bubble up an exception
                Console.WriteLine(ex);

                // return the no-image-path
                return "~/Images/no-image.png";
            }

        }
    }
}
