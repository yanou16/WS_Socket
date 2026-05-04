using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main(string[] args)
    {
        // Connexion au serveur
        Socket clientSocket = ConnectToServer();

        // Communication avec le serveur
        ListenToServer(clientSocket);

        // Fermer connexion
        Disconnect(clientSocket);
    }

    // Connexion au serveur
    private static Socket ConnectToServer()
    {
        // IP du serveur
        IPAddress ip = IPAddress.Parse("127.0.0.1");

        // Port du serveur
        int port = 5000;

        // Combine IP + Port
        IPEndPoint endPoint = new IPEndPoint(ip, port);

        // Création socket client
        Socket clientSocket = new Socket(
            AddressFamily.InterNetwork,
            SocketType.Stream,
            ProtocolType.Tcp
        );

        // Connexion au serveur
        clientSocket.Connect(endPoint);

        Console.WriteLine("Connecté au serveur.");

        return clientSocket;
    }

    // Communication avec le serveur
    private static void ListenToServer(Socket client)
    {
        while (true)
        {
            Console.Write("Message : ");

            string message = Console.ReadLine();

            // Convertit texte -> bytes
            byte[] data =
                Encoding.UTF8.GetBytes(message);

            // Envoie au serveur
            client.Send(data);

            // Buffer réception
            byte[] buffer = new byte[1024];

            // Reçoit réponse
            int received = client.Receive(buffer);

            // Convertit bytes -> texte
            string response =
                Encoding.UTF8.GetString(buffer, 0, received);

            Console.WriteLine("Serveur : " + response);
        }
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