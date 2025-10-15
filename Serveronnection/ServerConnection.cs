using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Serveronnection
{
    public class ServerConnection
    {
        HttpClient client;
        string baseURL = "";
        public ServerConnection(string url)
        {
            client = new HttpClient();
            if (url.StartsWith("http://"))
            {
                baseURL = url;
            }
            else
            {
                throw new ArgumentException("URL ERROR...");
            }
        }


        public async Task<List<userInfo>> getUSers()
        {
            List<userInfo> res = new List<userInfo>();

            string url = baseURL + "/users";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                res = JsonSerializer.Deserialize<List<userInfo>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }

            return res;
        }


        public async Task<List<videogames>> getVideoGames()
        {
            List<videogames> res = new List<videogames>();

            string url = baseURL + "/vgames";
            try
            {
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                res = JsonSerializer.Deserialize<List<videogames>>(await response.Content.ReadAsStringAsync());
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }

            return res;
        }

        //public static async Task<string> LoginAsync(string email, string password)
        //{
        //    var formData = new Dictionary<string, string>
        //{
        //    { "email", email },
        //    { "password", password }
        //};

        //    var content = new FormUrlEncodedContent(formData);

        //    var response = await client.PostAsync("/login", content);
        //    var responseBody = await response.Content.ReadAsStringAsync();

        //    if (!response.IsSuccessStatusCode)
        //    {
        //        return "Error";
        //    }

        //    using var doc = JsonDocument.Parse(responseBody);
        //    var root = doc.RootElement;

        //    if (root.TryGetProperty("token", out var tokenElement))
        //    {
        //        return tokenElement.GetString();
        //    }

        //    return "No token found";
        //}





        public async Task<Message> PostVideoGame(string name, string releaseYear, string company, string type, string price)
        {
            Message ms = new Message();

            string url = baseURL + "/vgames";
            try
            {
                var jsonData = new
                {
                    name = name,
                    releaseYear = releaseYear,
                    company = company,
                    type = type,
                    price = price
                };

                string jsonString = JsonSerializer.Serialize(jsonData);
                HttpContent content = new StringContent(jsonString, Encoding.UTF8, "Application/JSON");

                HttpResponseMessage res = await client.PostAsync(url, content);
                res.EnsureSuccessStatusCode();
                ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
            }
            catch (Exception err)
            {

                Console.WriteLine(err.Message);
            }


            return ms;
        }






        public async Task<Message> DeleteItem(int id)
        {
            Message ms = new Message();

            string url = baseURL + "/vgames/" + id;
            try
            {
                HttpResponseMessage res = await client.DeleteAsync(url);
                res.EnsureSuccessStatusCode();
                ms = JsonSerializer.Deserialize<Message>(await res.Content.ReadAsStringAsync());
            }
            catch (Exception err)
            {
                Console.WriteLine(err.Message);
            }


            return ms;
        }









    }
}
