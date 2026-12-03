using System.Globalization;

namespace FDMS.Common
{
    // Class to build and parse telemetry packets
    public static class PacketSerializer
    {
        // Builds a telemetry packet string
        public static string Build(TelemetryPacket packet)
        {
            string sequenceNumber = packet.SequenceNumber.ToString(CultureInfo.InvariantCulture);

            string checksum = packet.Checksum.ToString(CultureInfo.InvariantCulture);

            string packetData = $"{packet.TailNumber};{sequenceNumber};{packet.Data};{checksum}";

            return packetData;
        }

        // Parses the basic packet fields
        public static bool TryParse(string packetData, out TelemetryPacket? packet)
        {
            bool isValid = false;
            packet = null;

            string cleanPacketData = packetData.TrimEnd('\r', '\n');

            string[] packetFields = cleanPacketData.Split(';');

            if (packetFields.Length == 4)
            {
                string tailNumber = packetFields[0];
                string data = packetFields[2];

                bool isSequenceValid = uint.TryParse(packetFields[1], NumberStyles.None, CultureInfo.InvariantCulture, out uint sequenceNumber);

                bool isChecksumValid = int.TryParse(packetFields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int checksum);

                if (isSequenceValid && isChecksumValid)
                {
                    packet = new TelemetryPacket(tailNumber, sequenceNumber, data, checksum);

                    isValid = true;
                }
            }

            return isValid;
        }

        // Parses and validates all values in a telemetry packet
        public static bool TryParse(string packetData, IChecksumCalculator checksumCalculator, out TelemetryPacket? packet, out string reason)
        {
            bool isValid = false;
            packet = null;
            reason = string.Empty;

            string cleanPacketData = packetData.TrimEnd('\r', '\n');

            string[] packetFields = cleanPacketData.Split(';');

            if (packetFields.Length != 4)
            {
                reason = "Packet does not contain exactly four fields";

                return false;
            }

            string tailNumber = packetFields[0];

            if (string.IsNullOrWhiteSpace(tailNumber) || tailNumber.Length > 10)
            {
                reason = "Aircraft tail number is invalid";

                return false;
            }

            bool isSequenceValid = uint.TryParse(packetFields[1], NumberStyles.None, CultureInfo.InvariantCulture, out uint sequenceNumber);

            if (!isSequenceValid)
            {
                reason = "Packet sequence number is invalid";

                return false;
            }

            string data = packetFields[2];

            bool isChecksumValid = int.TryParse(packetFields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int checksum);

            if (!isChecksumValid)
            {
                reason = "Checksum is invalid";

                return false;
            }

            bool isDataValid = TelemetryRecord.TryParse(data, out TelemetryRecord? record);

            if (!isDataValid || record == null)
            {
                reason = "Telemetry data does not contain nine readable values";

                return false;
            }

            int calculatedChecksum = checksumCalculator.Calculate(record);

            if (calculatedChecksum != checksum)
            {
                reason = $"Checksum mismatch (got {checksum}, expected {calculatedChecksum})";

                return false;
            }

            packet = new TelemetryPacket(tailNumber, sequenceNumber, data, checksum);

            isValid = true;

            return isValid;
        }
    }
}