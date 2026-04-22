namespace Assignment01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            using AppDbContext appDb = new AppDbContext();

            //appDb.Dispose();

        }
    }
}
