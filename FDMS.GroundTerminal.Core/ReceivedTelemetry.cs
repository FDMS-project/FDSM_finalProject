using FDMS.Common;

namespace FDMS.GroundTerminal.Core
{
    // Class to represent one telemetry message received from an aircraft transmitter
    public class ReceivedTelemetry
    {
        private readonly string rawPacket;
        private readonly TelemetryPacket? packet;
        private readonly string sourceEndpoint;
        private readonly string parseError;

        // Properties to provide read-only access to the received telemetry values
        public string RawPacket
        {
            get
            {
                return rawPacket;
            }
        }

        public TelemetryPacket? Packet
        {
            get
            {
                return packet;
            }
        }

        public string SourceEndpoint
        {
            get
            {
                return sourceEndpoint;
            }
        }

        public string ParseError
        {
            get
            {
                return parseError;
            }
        }

        // Constructor to initialize one received telemetry message
        public ReceivedTelemetry(string rawPacket, TelemetryPacket? packet, string sourceEndpoint, string parseError)
        {
            this.rawPacket = rawPacket;
            this.packet = packet;
            this.sourceEndpoint = sourceEndpoint;
            this.parseError = parseError;
        }
    }
}