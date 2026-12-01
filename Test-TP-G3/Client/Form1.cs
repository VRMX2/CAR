using System;
using System.IO;
using System.Windows.Forms;
using System.Runtime.Remoting;
using Interfaces;

namespace Client
{
    public partial class Form1 : Form
    {
        ISociale service;
        public Form1()
        {
            InitializeComponent();
            cmbType.Items.Add("CNAS");
            cmbType.Items.Add("CASNOS");
            cmbType.Items.Add("CNR");

            cmbType.SelectedIndex = 0;

            dgvAdherents.Columns.Clear();

            dgvAdherents.Columns.Add("Matricule", "Matricule");
            dgvAdherents.Columns.Add("Nom", "Nom");
            dgvAdherents.Columns.Add("Prenom", "Prenom");
            dgvAdherents.Columns.Add("DateNais", "Date naissance");

            ConnecterServeur();
        }

        private void ConnecterServeur()
        {
            try
            {
                service = (ISociale)Activator.GetObject(
                    typeof(ISociale),
                    "tcp://localhost:8085/Sociale"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            try
            {
                string type = cmbType.Text;

                CaisseSociale c =
                    service.Rechercher(type);

                if (c == null)
                {
                    MessageBox.Show("Caisse introuvable");
                    return;
                }

                txtCode.Text = c.Code.ToString();
                txtDesignation.Text = c.Designation;
                txtNb.Text = c.NbAdherent.ToString();
                txtAdresse.Text = c.Adresse;

                txtDate.Text =
                    c.DateCreation.ToString("dd/MM/yyyy");

                // Afficher les adherents
                dgvAdherents.Rows.Clear();

                var liste = service.ListeAdherents(type);

                foreach (Adherent a in liste)
                {
                    dgvAdherents.Rows.Add(
                        a.Matricule,
                        a.Nom,
                        a.Prenom,
                        a.DateNais.ToString("dd/MM/yyyy")
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message
                );
            }
        }

        private void btnXML_Click(object sender, EventArgs e)
        {
            try
            {
                string xml =
                    service.ObtenirXml(cmbType.Text);

                File.WriteAllText(
                    "Assurance.xml",
                    xml
                );

                MessageBox.Show(
                    "Fichier XML genere avec succes"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
