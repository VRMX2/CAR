
using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using Sociale;

namespace Serveur
{
    class Program
    {
        static void Main(string[] args)
        {
            // Creation du canal TCP
            TcpChannel canal = new TcpChannel(8085);

            ChannelServices.RegisterChannel(canal, false);

            // Enregistrement du composant distant
            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(SocialeService),
                "Sociale",
                WellKnownObjectMode.Singleton
            );

            Console.WriteLine("================================");
            Console.WriteLine("       SERVEUR SOCIALE");
            Console.WriteLine("================================");

            Console.WriteLine("Serveur demarre...");
            Console.WriteLine("Port : 8085");
            Console.WriteLine("Service : Sociale");

            Console.WriteLine("Appuyez sur Entree pour quitter.");

            Console.ReadLine();
        }
    }
}
