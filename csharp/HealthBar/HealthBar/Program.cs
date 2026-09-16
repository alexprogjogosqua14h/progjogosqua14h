namespace HealthBar
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int life = 10; 

            while (life > 0)
            {
                Console.Clear();
                ShowLife(life);




            }

        

            Console.WriteLine();
            Console.WriteLine("press ENTER to take damage...);
            Console.ReadKey();

            life--;
        }

        Console.WriteLine("\nGameOver")

    }


