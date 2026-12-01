using System.Collections.Generic;

namespace Interfaces
{
    public interface IAssure
    {
        CaisseSociale RechercherCaisse(string type);
        List<Adherent> ListeAdherents(int code);
    }
}
