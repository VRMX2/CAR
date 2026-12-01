
using System;
using System.Collections.Generic;
using Interfaces;

namespace Sociale
{
    public class SocialeService : MarshalByRefObject, ISociale
    {
        private IAssure assurance;
        private IAdhere adherent;
        private IFiltre affiche;

        public SocialeService()
        {
            assurance = new Assurance.AssuranceService();
            adherent = new Adherent.AdherentService();
            affiche = new Affiche.FiltreService();
        }

        // Recherche d'une caisse
        public CaisseSociale Rechercher(string type)
        {
            return assurance.RechercherCaisse(type);
        }

        // Construction du fichier XML
        public string ObtenirXml(string type)
        {
            CaisseSociale caisse =
                assurance.RechercherCaisse(type);

            if (caisse == null)
                return "Aucune caisse trouvee";

            List<Interfaces.Adherent> liste =
                assurance.ListeAdherents(caisse.Code);

            liste = affiche.Filtrer(liste);

            return adherent.GenererXml(caisse, liste);
        }


        public List<Interfaces.Adherent> ListeAdherents(string type)
        {
            CaisseSociale caisse =
                assurance.RechercherCaisse(type);

            if (caisse == null)
                return new List<Interfaces.Adherent>();

            List<Interfaces.Adherent> liste =
                assurance.ListeAdherents(caisse.Code);

            return affiche.Filtrer(liste);
        }


        // Garder l'objet disponible pour Remoting
        public override object InitializeLifetimeService()
        {
            return null;
        }
    }
}
