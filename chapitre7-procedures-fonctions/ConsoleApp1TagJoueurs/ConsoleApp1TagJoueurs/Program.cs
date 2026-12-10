namespace ConsoleApp1TagJoueurs
{
    internal class Program
    {
        static string tagJoueur(string pseudo, string classe, string serveur)
        {
            return $"Votre tag est : {pseudo}.{classe}@{serveur}";
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Entrez le pseudo du joueur :");
            string pseudo = Console.ReadLine();
            Console.WriteLine("Entrez la classe du joueur :");
            string classe = Console.ReadLine();
            Console.WriteLine("Entrez le serveur du joueur :");
            string serveur = Console.ReadLine();
            string tag = tagJoueur(pseudo, classe, serveur);
            Console.WriteLine($"Le tag du joueur est : {tag}");
        }
    }
}
