namespace ConsoleApp1DemandeNiveau
{
    internal class Program
    { 
        static int ExperienceRequise(int niveau)
        {
            return 20 * niveau * niveau + 30 * niveau + 50;
        }   
        static void Main(string[] args)
        {
            Console.WriteLine("Niveau à atteindre : ");
            int niveau = int.Parse(Console.ReadLine());
            Console.WriteLine("Expérience requise pour atteindre le niveau " + niveau + " : " + ExperienceRequise(niveau));

        }
    }
}
