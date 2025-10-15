using System.Security.Claims;
using System.Threading.Channels;

namespace Serveronnection
{
    internal class Program
    {
        static List<videogames> vgames = new List<videogames>();
        static List<userInfo> users = new List<userInfo>();
        static ServerConnection sc;

        static void Main(string[] args)
        {

            sc = new ServerConnection("http://localhost:3000");
            while (true) { Menu(); }

        }


        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("Videogame Shop");
            Console.WriteLine("1. lIST ALL GAMES   2. CREATE GAME   3. DELETE GAME");
            inputres(Convert.ToInt32(Console.ReadLine()));
            Console.ReadKey();
        }


        static void inputres(int inp)
        {
            switch (inp)
            {
                case 1:
                    GetallVG();
                    break;
                case 2:
                    CreateallVG();
                    break;
                case 3:
                    DeleteVG();
                    break;
                default:
                    Console.WriteLine("rossz command");
                    break;
            }
        }


        static async void DeleteVG()
        {
            Console.WriteLine();
            Console.Write("Adj meg a törlendő elem ID-ját");
            int id = Convert.ToInt32(Console.ReadLine());

            sc.DeleteItem(id);
        }

        static async void GetallVG()
        {
            Console.WriteLine();
            vgames = await sc.getVideoGames();

            if (vgames.Count == 0)
            {
                Console.WriteLine("NIncs adat");
            }

            foreach (videogames item in vgames)
            {
                Console.WriteLine($"ID: {item.id}   name: {item.name}   releaseYear: {item.releaseYear}   company: {item.company}   type: {item.type}   price: {item.price}");
            }

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("[Nyomj mkeg még egy gombot a folytatáshoz]");
        }


        static async void CreateallVG()
        {
            Console.WriteLine("Játék létrehozása");
            Console.WriteLine();
            Console.Write("name: ");
            string name = Console.ReadLine();
            Console.Write("release year (yyyy-mm-dd): ");
            string releaseYear = Console.ReadLine();
            Console.Write("company: ");
            string company = Console.ReadLine();
            Console.Write("type: ");
            string type = Console.ReadLine();
            Console.Write("price: ");
            string price = Console.ReadLine();

            await sc.PostVideoGame(name,releaseYear,company,type,price);
        }
    }
}
