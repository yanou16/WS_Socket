using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Server
{
    static void Main(string[] args)
    {
        // Démarrage du serveur
        Socket serverSocket = StartServer();

        // Attente et acceptation d'un client
        Socket clientSocket = AcceptConnection(serverSocket);

        // Communication avec le client
        ListenToClient(clientSocket);

        // Fermeture connexion client
        Disconnect(clientSocket);

        // Fermeture serveur
        Disconnect(serverSocket);
    }

    // Création du serveur
    private static Socket StartServer()
    {
        // Adresse IP locale
        IPAddress ip = IPAddress.Parse("127.0.0.1");

        // Port utilisé
        int port = 5000;

        // Combine IP + Port
        IPEndPoint endPoint = new IPEndPoint(ip, port);

        // Création du socket serveur
        Socket serverSocket = new Socket(
            AddressFamily.InterNetwork,
            SocketType.Stream,
            ProtocolType.Tcp
        );

        // Association socket à IP + Port
        serverSocket.Bind(endPoint);

        // Mise en écoute
        serverSocket.Listen(5);

        Console.WriteLine("Serveur démarré...");
        Console.WriteLine("En attente d'un client...");

        return serverSocket;
    }

    // Accepter une connexion cliente
    private static Socket AcceptConnection(Socket socket)
    {
        // Accepte le client
        Socket clientSocket = socket.Accept();

        // Récupère infos client
        IPEndPoint clientInfo =
            (IPEndPoint)clientSocket.RemoteEndPoint;

        Console.WriteLine("Client connecté !");
        Console.WriteLine("Adresse IP : " + clientInfo.Address);
        Console.WriteLine("Port : " + clientInfo.Port);

        return clientSocket;
    }

    // Communication avec le client
    private static void ListenToClient(Socket client)
    {
        try
        {
            byte[] buffer = new byte[1024];

            while (true)
            {
                // Réception message
                int received = client.Receive(buffer);

                // Si client déconnecté
                if (received == 0)
                {
                    Console.WriteLine("Client déconnecté.");
                    break;
                }

                // Convertir bytes -> texte
                string message =
                    Encoding.UTF8.GetString(buffer, 0, received);

                Console.WriteLine("Client : " + message);

                // Convertir en majuscule
                string response = message.ToUpper();

                // Convertir texte -> bytes
                byte[] data =
                    Encoding.UTF8.GetBytes(response);

                // Envoyer réponse
                client.Send(data);

                Console.WriteLine("Serveur : " + response);

                // Sauvegarder dans log.txt
                log(response);
            }
        }
        catch (SocketException)
        {
            Console.WriteLine("Connexion perdue avec le client.");
        }
    }

    // Sauvegarde logs
    private static void log(string message)
    {
        File.AppendAllText(
            "log.txt",
            message + Environment.NewLine
        );
    }

    // Fermer connexion
    private static void Disconnect(Socket socket)
    {
        if (socket != null)
        {
            socket.Close();
        }

        Console.WriteLine("Connexion fermée.");
    }
}