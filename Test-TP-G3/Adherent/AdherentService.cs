
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Interfaces;

namespace Adherent
{
    public class AdherentService : IAdhere
    {
        public string GenererXml(
            CaisseSociale caisse,
            List<Interfaces.Adherent> adherents)
        {
            XElement xml = new XElement("Assurance",

                new XElement("Sociale",
                    new XElement("Code", caisse.Code),
                    new XElement("Designation", caisse.Designation),
                    new XElement("Nb_Adherent", caisse.NbAdherent),
                    new XElement("Adresse", caisse.Adresse),
                    new XElement("Date_creation",
                        caisse.DateCreation.ToString("dd/MM/yyyy")),

                    new XElement("Liste_Adherents",

                        from a in adherents
                        select new XElement("Adherent",
                            new XElement("Matricule", a.Matricule),
                            new XElement("Nom", a.Nom),
                            new XElement("Prenom", a.Prenom),
                            new XElement("Date_nais",
                                a.DateNais.ToString("dd/MM/yyyy"))
                        )
                    )
                )
            );

            return xml.ToString();
        }
    }
}
