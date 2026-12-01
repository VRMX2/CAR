
using System;
using System.Xml.Linq;
using Interfaces;

namespace Livre
{
    public class LivreService : IArchive
    {
        private IRep inventaire;

        public LivreService(IRep inv)
        {
            inventaire = inv;
        }

        public string GenererXml()
        {
            var liste = inventaire.ListeLivres();

            XElement xml = new XElement("Catalogue");

            foreach (Interfaces.Livre l in liste)
            {
                XElement livre = new XElement("Livre");

                livre.Add(new XElement("Code", l.Code));
                livre.Add(new XElement("Titre", l.Titre));
                livre.Add(new XElement("Langue", l.Langue));
                livre.Add(new XElement("Annee", l.Annee));

                // Informations de l'ecrivain
                livre.Add(
                    new XElement("Liste_Ecrivain",
                        new XElement("Ecrivain",
                            new XElement("Matricule", l.Matricule)
                        )
                    )
                );

                xml.Add(livre);
            }

            return xml.ToString();
        }
    }
}
