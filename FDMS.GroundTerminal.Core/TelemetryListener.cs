using FDMS.Common;
using System.Net;
using System.Net.Sockets;
using System.Threading.Channels;

namespace FDMS.GroundTerminal.Core
{
    // Class to listen for telemetry connections from aircraft transmitters
    public class TelemetryListener
    {
        private readonly TcpListener tcpListener;
        private readonly Channel<ReceivedTelemetry> packetChannel;
        private bool isListening = false;

        // Constructor to initialize the listener with a network port and packet channel
        public TelemetryListener(int port, Channel<ReceivedTelemetry> packetChannel)
        {
            tcpListener = new TcpListener(IPAddress.Any, port);
            this.packetChannel = packetChannel;
        }

        // Starts listening for transmitter connections
        public async Task StartListeningAsync()
        {
            tcpListener.Start();
            isListening = true;

            while (isListening)
            {
                TcpClient client = await tcpListener.AcceptTcpClientAsync();

                // Start handling this client without waiting for it to finish
                _ = HandleClientAsync(client);
            }
        }

        // Handles one connected transmitter
        private async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            {
                NetworkStream networkStream = client.GetStream();

                using (StreamReader reader = new StreamReader(networkStream))
                {
                    string? packetData = null;

                    while ((packetData = await reader.ReadLineAsync()) != null)
                    {
                        bool isPacketValid = PacketSerializer.TryParse(packetData, out TelemetryPacket? packet);

                        string sourceEndpoint = string.Empty;

                        if (client.Client.RemoteEndPoint != null)
                        {
                            string? endpointText = client.Client.RemoteEndPoint.ToString();

                            if (endpointText != null)
                            {
                                sourceEndpoint = endpointText;
                            }
                        }

                        string parseError = string.Empty;

                        if (!isPacketValid)
                        {
                            parseError = "Packet format is invalid";
                        }

                        ReceivedTelemetry receivedTelemetry = new ReceivedTelemetry(packetData, packet, sourceEndpoint, parseError);

                        await packetChannel.Writer.WriteAsync(receivedTelemetry);
                    }
                }
            }
        }

        // Stops listening for transmitter connections
        public void StopListening()
        {
            isListening = false;
            tcpListener.Stop();
        }
    }
}