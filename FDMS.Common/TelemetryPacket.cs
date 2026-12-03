namespace FDMS.Common
{
    // Class to represent one telemetry packet sent between the transmitter and ground terminal
    public class TelemetryPacket
    {
        // Private fields to store the values that make up one telemetry packet
        private readonly string tailNumber = string.Empty;
        private readonly uint sequenceNumber = 0;
        private readonly string data = string.Empty;
        private readonly int checksum = 0;

        // Properties to provide read-only access to the packet fields
        public string TailNumber
        {
            get
            {
                return tailNumber;
            }
        }

        public uint SequenceNumber
        {
            get
            {
                return sequenceNumber;
            }
        }

        public string Data
        {
            get
            {
                return data;
            }
        }

        public int Checksum
        {
            get
            {
                return checksum;
            }
        }

        // Constructor to initialize one packet with its header, body, and checksum values
        public TelemetryPacket(string tailNumber, uint sequenceNumber, string data, int checksum)
        {
            this.tailNumber = tailNumber;
            this.sequenceNumber = sequenceNumber;
            this.data = data;
            this.checksum = checksum;
        }
    }
}