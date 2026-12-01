using System.Collections.Generic;

namespace Interfaces
{
    public interface IFiltre
    {
        List<Adherent> Filtrer(List<Adherent> adherents);
    }
}