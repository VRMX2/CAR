using System;

namespace Interfaces
{
    [Serializable]
    public class Livre
    {
        public int Code {get ; set;}
        public string Titre {get ; set;}
        public string Langue {get; set;}
        public int Annee {get;set;}
        public int Matricule {get ; set;}
    }
}
