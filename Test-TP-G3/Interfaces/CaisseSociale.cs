
using System;

namespace Interfaces
{
    [Serializable]
    public class CaisseSociale
    {
        public int Code { get; set; }
        public string Designation { get; set; }
        public string Type { get; set; }
        public int NbAdherent { get; set; }
        public string Adresse { get; set; }
        public DateTime DateCreation { get; set; }
    }
}
