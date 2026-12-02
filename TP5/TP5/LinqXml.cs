using System;
using System.Linq;
using System.Xml.Linq;

namespace TP5
{
    public class LinqXml
    {
        private XDocument doc;
        private const string FICHIER = "Formations.xml";

        // Création du document XML (nécessaire pour avoir des données)
        public void CreerDocument()
        {
            doc = new XDocument(
                new XElement("Formations",

                    new XElement("Formation",
                        new XAttribute("Id", 1),
                        new XAttribute("Mode", "Présentiel"),
                        new XElement("Intitule", "Programmation C#"),
                        new XElement("Domaine", "Développement"),
                        new XElement("Duree", 30),
                        new XElement("Prix", 18000)
                    ),

                    new XElement("Formation",
                        new XAttribute("Id", 2),
                        new XAttribute("Mode", "Distanciel"),
                        new XElement("Intitule", "Administration Oracle"),
                        new XElement("Domaine", "Bases de données"),
                        new XElement("Duree", 25),
                        new XElement("Prix", 22000)
                    ),

                    new XElement("Formation",
                        new XAttribute("Id", 3),
                        new XAttribute("Mode", "Présentiel"),
                        new XElement("Intitule", "Développement Web"),
                        new XElement("Domaine", "Développement"),
                        new XElement("Duree", 40),
                        new XElement("Prix", 25000)
                    ),

                    new XElement("Formation",
                        new XAttribute("Id", 4),
                        new XAttribute("Mode", "Distanciel"),
                        new XElement("Intitule", "Réseaux informatiques"),
                        new XElement("Domaine", "Réseaux"),
                        new XElement("Duree", 20),
                        new XElement("Prix", 15000)
                    ),

                    new XElement("Formation",
                        new XAttribute("Id", 5),
                        new XAttribute("Mode", "Distanciel"),
                        new XElement("Intitule", "Intelligence artificielle"),
                        new XElement("Domaine", "Développement"),
                        new XElement("Duree", 45),
                        new XElement("Prix", 30000)
                    )
                )
            );
            doc.Save(FICHIER);
            Console.WriteLine("Document XML cree avec succes !");
        }

        /*_____________________________________________________________________________*/
        // 1. Afficher les intitulés des formations en présentiel
        public void AfficherIntitulesPresentiel()
        {
            var formations =
                from f in doc.Descendants("Formation")
                where (string)f.Attribute("Mode") == "Présentiel"
                select f.Element("Intitule").Value;

            Console.WriteLine("\nFormations en présentiel :");
            foreach (var intitule in formations)
                Console.WriteLine(intitule);
        }

        /*_____________________________________________________________________________*/
        // 2. Compter le nombre de formations à distance
        public void CompterFormationsDistanciel()
        {
            int nombre =
                doc.Descendants("Formation")
                   .Count(f => (string)f.Attribute("Mode") == "Distanciel");

            Console.WriteLine("\nNombre de formations à distance : " + nombre);
        }

        /*_____________________________________________________________________________*/
        // 3. Calculer le montant total des formations du domaine Développement
        public void MontantFormationsDeveloppement()
        {
            double montant =
                doc.Descendants("Formation")
                   .Where(f => f.Element("Domaine").Value == "Développement")
                   .Sum(f => (double)f.Element("Prix"));

            Console.WriteLine("\nMontant total des formations de Développement : " + montant + " DA");
        }

        /*_____________________________________________________________________________*/
        // 4. Afficher la formation de durée maximale
        public void AfficherFormationDureeMax()
        {
            double dureeMax = doc.Descendants("Formation")
                                 .Max(f => (double)f.Element("Duree"));

            var formations =
                from f in doc.Descendants("Formation")
                where (double)f.Element("Duree") == dureeMax
                select f;

            Console.WriteLine("\nFormation de durée maximale :");
            foreach (var f in formations)
            {
                Console.WriteLine(f.Element("Intitule").Value + " : " +
                                  f.Element("Duree").Value + " heures");
            }
        }
    }
}