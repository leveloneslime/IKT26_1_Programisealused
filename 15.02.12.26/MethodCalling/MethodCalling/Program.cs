namespace MethodCalling
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //te meetod sayHelloo ja SayGoodbye
            //mõlema meetodi sees on tekst mis ütleb vastavat
            //Hello ja Goodbye
            //peab seda tuleb meetod jülja kutsuda
            SayHello();
            SayGoodbye();
        }

        static void SayHello()
        {
            Console.WriteLine("HELLO");
        }
        static void SayGoodbye()
        {
            Console.WriteLine("goodbye");
        }


    }
}
