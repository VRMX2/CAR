
using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;

using Interfaces;

class Program
{
    static void Main(string[] args)
    {
        // Creer les composants
        Inventaire.InventaireService inventaire =
            new Inventaire.InventaireService();

        Livre.LivreService livre =
            new Livre.LivreService(inventaire);

        Ecrivain.EcrivainService ecrivain =
            new Ecrivain.EcrivainService(livre);

        Diffusion.DiffusionService diffusion =
            new Diffusion.DiffusionService(ecrivain, livre);

        // Creer le canal TCP
        TcpChannel canal = new TcpChannel(8085);

        ChannelServices.RegisterChannel(canal, false);

        // Publier le service
        RemotingServices.Marshal(
            diffusion,
            "Catalogue"
        );

        Console.WriteLine("==============================");
        Console.WriteLine("     SERVEUR CATALOGUE");
        Console.WriteLine("==============================");
        Console.WriteLine("Serveur demarre !");
        Console.WriteLine("Port : 8085");
        Console.WriteLine("Service : Catalogue");

        Console.ReadLine();

        RemotingServices.Disconnect(diffusion);
        ChannelServices.UnregisterChannel(canal);
    }
}
