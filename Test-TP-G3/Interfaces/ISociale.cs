
using System.Collections.Generic;

namespace Interfaces
{
    public interface ISociale
    {
        CaisseSociale Rechercher(string type);

        List<Adherent> ListeAdherents(string type);

        string ObtenirXml(string type);
    }
}
