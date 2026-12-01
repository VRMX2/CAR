
using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using Interfaces;

namespace Assurance
{
    public class AssuranceService : IAssure
    {
        private string connexion =
            "Data Source=localhost:1521/XE;" +
            "User Id=system;Password=lahcengrissi123;";

        // Rechercher une caisse par son type
        public CaisseSociale RechercherCaisse(string type)
        {
            using (OracleConnection cn = new OracleConnection(connexion))
            {
                cn.Open();

                string sql = @"SELECT * FROM SOCIALE
                               WHERE TYPE = :type";

                using (OracleCommand cmd = new OracleCommand(sql, cn))
                {
                    cmd.Parameters.Add("type", OracleDbType.Varchar2).Value = type;

                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            CaisseSociale c = new CaisseSociale();

                            c.Code = Convert.ToInt32(dr["CODE"]);
                            c.Designation = dr["DESIGNATION"].ToString();
                            c.Type = dr["TYPE"].ToString();
                            c.NbAdherent = Convert.ToInt32(dr["NB_ADHERENT"]);
                            c.Adresse = dr["ADRESSE"].ToString();
                            c.DateCreation =
                                Convert.ToDateTime(dr["DATE_CREATION"]);

                            return c;
                        }
                    }
                }
            }

            return null;
        }

        // Récupérer les adhérents d'une caisse
        public List<Adherent> ListeAdherents(int code)
        {
            List<Adherent> liste = new List<Adherent>();

            using (OracleConnection cn =
                new OracleConnection(connexion))
            {
                cn.Open();

                string sql = @"SELECT * FROM ADHERENT
                               WHERE CODE = :code";

                using (OracleCommand cmd =
                    new OracleCommand(sql, cn))
                {
                    cmd.Parameters.Add(
                        "code", OracleDbType.Int32
                    ).Value = code;

                    using (OracleDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Adherent a = new Adherent();

                            a.Matricule =
                                Convert.ToInt32(dr["MATRICULE"]);

                            a.Nom = dr["NOM"].ToString();
                            a.Prenom = dr["PRENOM"].ToString();

                            a.DateNais =
                                Convert.ToDateTime(dr["DATE_NAIS"]);

                            a.Code = Convert.ToInt32(dr["CODE"]);

                            liste.Add(a);
                        }
                    }
                }
            }

            return liste;
        }
    }
}
