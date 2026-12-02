using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP5
{
    class LinqSql
    {
        // À ADAPTER : collez ici la Connection String de Database1.mdf
        // (Server Explorer -> clic droit sur Database1.mdf -> Properties -> Connection String)
        private const string CONNEXION =
            @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\chemin\vers\TP5\Database1.mdf;Integrated Security=True;Connect Timeout=30";

        Table<Compte> comptes;
        DataContext db;

        /* 1. Initialisation et accès à la table */
        public void init()
        {
            db = new DataContext(CONNEXION);
            comptes = db.GetTable<Compte>();
        }

        /* 2. Afficher les données de la table */
        public void afficher()
        {
            var all = from c in comptes select c;
            if (all != null)
            {
                foreach (Compte c in all)
                {
                    Console.WriteLine(c.Id + " " + c.Solde);
                }
            }
        }

        /* 3. Insertion de deux éléments */
        public void inserer()
        {
            init();

            // Permet de relancer le programme sans erreur de clé primaire en double
            comptes.DeleteAllOnSubmit(comptes.Where(c => c.Id == 1 || c.Id == 2));
            db.SubmitChanges();

            Compte nco = new Compte { Id = 1, Solde = 27 };
            comptes.InsertOnSubmit(nco);
            nco = new Compte { Id = 2, Solde = 29 };
            comptes.InsertOnSubmit(nco);
            db.SubmitChanges();
        }

        /* 4. Modification d'un élément */
        public void modifier()
        {
            var all = from c in comptes where c.Id == 1 select c;
            foreach (Compte c in all)
            {
                c.Solde = 24;
            }
            db.SubmitChanges();
        }

        /* 5. Suppression d'un élément */
        public void supprimer()
        {
            var all = from c in comptes where c.Id == 2 select c;
            foreach (Compte c in all)
            {
                comptes.DeleteOnSubmit(c);
            }
            db.SubmitChanges();
        }
    }
}