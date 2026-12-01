
using System;
using System.IO;
using System.Windows.Forms;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using Interfaces;

namespace Client
{
    public partial class Form1 : Form
    {
        IServeur service;
        public Form1()
        {
            InitializeComponent();
            ConnecterServeur();
        }
        private void ConnecterServeur()
        {
            try
            {
                TcpChannel canal = new TcpChannel();

                ChannelServices.RegisterChannel(canal, false);

                service = (IServeur)Activator.GetObject(
                    typeof(IServeur),
                    "tcp://localhost:8085/Catalogue"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
try
            {
                // Creer le livre
                Livre livre = new Livre();

                livre.Code = int.Parse(txtCode.Text);
                livre.Titre = txtTitre.Text;
                livre.Langue = txtLangue.Text;
                livre.Annee = int.Parse(txtAnnee.Text);

                // Creer l'ecrivain
                Ecrivain ecrivain = new Ecrivain();

                ecrivain.Matricule =
                    int.Parse(txtMatricule.Text);

                ecrivain.Nom = txtNom.Text;
                ecrivain.Prenom = txtPrenom.Text;

                // Envoyer au serveur
                service.AjouterLivre(livre, ecrivain);

                MessageBox.Show(
                    "Livre ajoute avec succes !"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur : " + ex.Message
                );
            }
        }

        private void btnCatalogue_Click(object sender, EventArgs e)
        {
            try
            {
                string xml = service.GenererCatalogue();

                string path = Path.Combine(
                    Application.StartupPath,
                    "Catalogue.xml"
                );

                File.WriteAllText(path, xml);

                System.Diagnostics.Process.Start(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
