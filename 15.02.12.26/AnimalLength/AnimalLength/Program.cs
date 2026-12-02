namespace AnimalLength
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            //>///////////
            //koer, kass, jänes, sipelgasiil ja lendorav hakkasid vaidlema

            //1. array
            string[] animal = { "koer", "kass", "jänes", "sipelgasiil", "lendorav" };


            //2. programm peab arusaama sõnapikkusest
            int nameLength = animal[0].Length;
            string nameLengthString = animal[0];


            Array.Sort(animal, (x, y) => x.Length.CompareTo(y.Length));
            foreach (string s in animal)
            {

            }
            //3. for loop et saaks nimede pikusest omavahel võrrelda
            //kasuta if-i

            for (int i = 0; i < animal.Length - 1; i++)
            {
                for (int j = 0; j < animal.Length - i - 1; j++)
                {
                    if (animal[j].Length > animal[j + 1].Length)
                    {
                        string temp = animal[j];
                        animal[j] = animal[j + 1];
                        animal[j + 1] = temp;
                    }
                }
            }
            foreach (string word in animal)
            {
                Console.WriteLine(word);
                Console.WriteLine();
            }

        }
        static int AnimalLength(string animal)
        {
            return animal.Length;
        }
        //4. meetod
    }
}
