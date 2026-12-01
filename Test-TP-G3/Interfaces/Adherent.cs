
using System;

namespace Interfaces
{
    [Serializable]
    public class Adherent
    {
        public int Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public DateTime DateNais { get; set; }
        public int Code { get; set; }
    }
}
