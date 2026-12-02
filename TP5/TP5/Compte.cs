using System;
using System.Data.Linq.Mapping;

namespace TP5
{
    [Table(Name = "Comptes")]
    public class Compte
    {
        private int id;
        private double solde;

        [Column(IsPrimaryKey = true)]
        public int Id
        {
            get { return id; }
            set { id = value; }
        }

        [Column]
        public double Solde
        {
            get { return solde; }
            set { solde = value; }
        }
    }
}