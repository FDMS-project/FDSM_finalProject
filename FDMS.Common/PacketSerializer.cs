namespace FDMS.Common
{
    // Class to build and read telemetry packets used by both applications
    public static class PacketSerializer
    {
        // Builds a packet string in the format used for TCP transmission
        public static string Build(TelemetryPacket packet)
        {
            string packetData = $"{packet.TailNumber};{packet.SequenceNumber};{packet.Data};{packet.Checksum}";

            return packetData;
        }

        // Converts a received packet string into a TelemetryPacket object
        public static bool TryParse(string packetData, out TelemetryPacket? packet)
        {
            bool isValid = false;
            packet = null;

            string[] packetFields = packetData.Split(';');

            if (packetFields.Length == 4)
            {
                string tailNumber = packetFields[0];
                string data = packetFields[2];

                uint sequenceNumber = 0;
                int checksum = 0;

                bool isSequenceValid = uint.TryParse(packetFields[1], out sequenceNumber);

                bool isChecksumValid = int.TryParse(packetFields[3], out checksum);

                if (isSequenceValid && isChecksumValid)
                {
                    packet = new TelemetryPacket(tailNumber, sequenceNumber, data, checksum);

                    isValid = true;
                }
            }

            return isValid;
        }
    }
}