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
        private readonly SessionStatistics sessionStatistics;
        private readonly IChecksumCalculator checksumCalculator;

        private bool isListening = false;

        // Constructor to initialize the listener with a network port and packet channel
        public TelemetryListener(int port, Channel<ReceivedTelemetry> packetChannel, SessionStatistics sessionStatistics, IChecksumCalculator checksumCalculator)
        {
            tcpListener = new TcpListener(IPAddress.Any, port);
            this.packetChannel = packetChannel;
            this.sessionStatistics = sessionStatistics;
            this.checksumCalculator = checksumCalculator;
        }

        // Starts listening for transmitter connections
        public async Task StartListeningAsync()
        {
            tcpListener.Start();
            isListening = true;

            while (isListening)
            {
                try
                {
                    TcpClient client =
                        await tcpListener.AcceptTcpClientAsync();

                    // Start handling this client without waiting for it to finish
                    _ = HandleClientAsync(client);
                }
                catch (SocketException)
                {
                    if (isListening)
                    {
                        throw;
                    }
                }
                catch (ObjectDisposedException)
                {
                    if (isListening)
                    {
                        throw;
                    }
                }
            }
        }

        // Handles one connected transmitter
        private async Task HandleClientAsync(TcpClient client)
        {
            string tailNumber = string.Empty;

            try
            {
                using (client)
                {
                    NetworkStream networkStream = client.GetStream();

                    using (StreamReader reader = new StreamReader(networkStream))
                    {
                        string? packetData = null;

                        while ((packetData = await reader.ReadLineAsync()) != null)
                        {
                            bool isPacketValid = PacketSerializer.TryParse(packetData, checksumCalculator, out TelemetryPacket? packet, out string parseError);

                            string sourceEndpoint = string.Empty;

                            if (client.Client.RemoteEndPoint != null)
                            {
                                string? endpointText = client.Client.RemoteEndPoint.ToString();

                                if (endpointText != null)
                                {
                                    sourceEndpoint = endpointText;
                                }
                            }

                            if (isPacketValid && packet != null && tailNumber == string.Empty)
                            {
                                tailNumber = packet.TailNumber;

                                sessionStatistics.AddConnectedAircraft(tailNumber);
                            }

                            ReceivedTelemetry receivedTelemetry = new ReceivedTelemetry(packetData, packet, sourceEndpoint, parseError);

                            await packetChannel.Writer.WriteAsync(receivedTelemetry);
                        }
                    }
                }
            }
            catch (IOException)
            {
                // Client connection ended unexpectedly
            }
            catch (SocketException)
            {
                // Client socket connection ended unexpectedly
            }
            finally
            {
                if (tailNumber != string.Empty)
                {
                    sessionStatistics.RemoveConnectedAircraft(tailNumber);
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