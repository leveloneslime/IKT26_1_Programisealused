namespace aeString
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Tuple");
            //näide 1
            var cities = Tuple.Create("tallinn", "pariis", "rooma", "london", "helsinki");
            //massive ehk array on muutuja kus on mitu väärtust sees

            Console.WriteLine("euroopa liit: " + cities.Item4);
            Console.WriteLine("----------------");

            //n. 2
            string[] city = { "tallinn", "pariis", "rooma", "london", "helsinki"};
            // pane muutuja city for loopi ja peab kuvada kõiki varianti massiivis

            for (int i = 0; i < city.Length; i++)
            {
                Console.WriteLine(city[i]);
            }

            Console.WriteLine("----------------");

            //n. 3
            Console.WriteLine("euroopa öomm: " + city[3]);

            Console.WriteLine("----------");
            //n. 4
            //kasutada random ja kuvada konsoolis linna nimi

            Random random = new Random();
            int randomNumber = random.Next(0, 4);
            string randomCity = city[randomNumber];

        }
    }
}
