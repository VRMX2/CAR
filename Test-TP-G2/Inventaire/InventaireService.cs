
using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using Interfaces;

namespace Inventaire
{
    public class InventaireService : IRep
    {
        private string connexion =
            "Data Source=localhost:1521/XE;" +
            "User Id=system;Password=lahcengrissi123;";

        public List<Livre> ListeLivres()
        {
            List<Livre> liste = new List<Livre>();

            using (OracleConnection cn =
                new OracleConnection(connexion))
            {
                cn.Open();

                string sql = "SELECT * FROM LIVRE";

                OracleCommand cmd =
                    new OracleCommand(sql, cn);

                OracleDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    Livre l = new Livre();

                    l.Code = Convert.ToInt32(dr["CODE"]);
                    l.Titre = dr["TITRE"].ToString();
                    l.Langue = dr["LANGUE"].ToString();
                    l.Annee = Convert.ToInt32(dr["ANNEE"]);
                    l.Matricule =
                        Convert.ToInt32(dr["MATRICULE"]);

                    liste.Add(l);
                }

                dr.Close();
            }

            return liste;
        }
    }
}
