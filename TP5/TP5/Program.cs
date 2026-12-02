using System;

namespace TP5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LinqXml lx = new LinqXml();
            lx.CreerDocument();
            lx.AfficherIntitulesPresentiel();
            lx.CompterFormationsDistanciel();
            lx.MontantFormationsDeveloppement();
            lx.AfficherFormationDureeMax();

            Console.ReadKey();
        }
    }
}