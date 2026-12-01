
using System;
using Interfaces;

namespace Diffusion
{
    public class DiffusionService : MarshalByRefObject, IServeur
    {
        private IPub publication;
        private IArchive archive;

        public DiffusionService(IPub pub, IArchive arc)
        {
            publication = pub;
            archive = arc;
        }

        public void AjouterLivre(
            Interfaces.Livre livre,
            Interfaces.Ecrivain ecrivain)
        {
            publication.Ajouter(livre, ecrivain);
        }

        public string GenererCatalogue()
        {
            return archive.GenererXml();
        }

        public override object InitializeLifetimeService()
        {
            return null;
        }
    }
}
