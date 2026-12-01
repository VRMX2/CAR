namespace Interfaces
{
    public interface IServeur
    {
        void AjouterLivre(
            Livre livre,
            Ecrivain ecrivain
        );

        string GenererCatalogue();
    }
}