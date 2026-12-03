using System.Net;
using System.Net.Sockets;

namespace FDMS.GroundTerminal.Core
{
    public class TelemetryListener
    {
        private readonly TcpListener tcpListener;
        private bool isListening = false;

        public TelemetryListener(int port)
        {
            tcpListener = new TcpListener(IPAddress.Any, port);
        }
    }
}