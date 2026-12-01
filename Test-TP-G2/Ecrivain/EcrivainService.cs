
using System;
using Oracle.ManagedDataAccess.Client;
using Interfaces;

namespace Ecrivain
{
    public class EcrivainService : IPub
    {
        private string connexion =
            "Data Source=localhost:1521/XE;" +
            "User Id=system;Password=lahcengrissi123;";

        private IArchive archive;

        public EcrivainService(IArchive arc)
        {
            archive = arc;
        }

        public void Ajouter(
            Interfaces.Livre livre,
            Interfaces.Ecrivain ecrivain)
        {
            using (OracleConnection cn =
                new OracleConnection(connexion))
            {
                cn.Open();

                OracleTransaction transaction =
                    cn.BeginTransaction();

                try
                {
                    string sql1 = @"
                        SELECT COUNT(*)
                        FROM ECRIVAIN
                        WHERE MATRICULE = :matricule";

                    OracleCommand cmd1 =
                        new OracleCommand(sql1, cn);

                    cmd1.Transaction = transaction;

                    cmd1.Parameters.Add(
                        "matricule", OracleDbType.Int32
                    ).Value = ecrivain.Matricule;

                    int existe = Convert.ToInt32(
                        cmd1.ExecuteScalar()
                    );

                    if (existe == 0)
                    {
                        string sql2 = @"
                            INSERT INTO ECRIVAIN
                            VALUES (:matricule, :nom, :prenom)";

                        OracleCommand cmd2 =
                            new OracleCommand(sql2, cn);

                        cmd2.Transaction = transaction;

                        cmd2.Parameters.Add(
                            "matricule", OracleDbType.Int32
                        ).Value = ecrivain.Matricule;

                        cmd2.Parameters.Add(
                            "nom", OracleDbType.Varchar2
                        ).Value = ecrivain.Nom;

                        cmd2.Parameters.Add(
                            "prenom", OracleDbType.Varchar2
                        ).Value = ecrivain.Prenom;

                        cmd2.ExecuteNonQuery();
                    }

                    string sql3 = @"
                        INSERT INTO LIVRE
                        VALUES (:code, :titre, :langue,
                                :annee, :matricule)";

                    OracleCommand cmd3 =
                        new OracleCommand(sql3, cn);

                    cmd3.Transaction = transaction;

                    cmd3.Parameters.Add(
                        "code", OracleDbType.Int32
                    ).Value = livre.Code;

                    cmd3.Parameters.Add(
                        "titre", OracleDbType.Varchar2
                    ).Value = livre.Titre;

                    cmd3.Parameters.Add(
                        "langue", OracleDbType.Varchar2
                    ).Value = livre.Langue;

                    cmd3.Parameters.Add(
                        "annee", OracleDbType.Int32
                    ).Value = livre.Annee;

                    cmd3.Parameters.Add(
                        "matricule", OracleDbType.Int32
                    ).Value = ecrivain.Matricule;

                    cmd3.ExecuteNonQuery();

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
