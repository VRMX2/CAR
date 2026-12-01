
using System.Collections.Generic;
using Interfaces;

namespace Affiche
{
    public class FiltreService : IFiltre
    {
        public List<Adherent> Filtrer(
            List<Adherent> adherents)
        {
            List<Adherent> resultat =
                new List<Adherent>();

            foreach (Adherent a in adherents)
            {
                Adherent nouveau = new Adherent();

                nouveau.Matricule = a.Matricule;
                nouveau.Nom = a.Nom;
                nouveau.Prenom = a.Prenom;
                nouveau.DateNais = a.DateNais;

                resultat.Add(nouveau);
            }

            return resultat;
        }
    }
}
