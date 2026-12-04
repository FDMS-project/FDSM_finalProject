using FDMS.Common;
using System.Threading.Channels;

namespace FDMS.GroundTerminal.Core
{
    // Class to process telemetry packets received by the ground terminal
    public class TelemetryProcessor
    {
        private readonly IChecksumCalculator checksumCalculator;
        private readonly Channel<TelemetryPacket> packetChannel;

        // Constructor to initialize the telemetry processor
        public TelemetryProcessor(IChecksumCalculator checksumCalculator, Channel<TelemetryPacket> packetChannel)
        {
            this.checksumCalculator = checksumCalculator;
            this.packetChannel = packetChannel;
        }

        // Processes telemetry packets from the packet channel
        public async Task ProcessPacketsAsync()
        {
            while (await packetChannel.Reader.WaitToReadAsync())
            {
                TelemetryPacket packet = await packetChannel.Reader.ReadAsync();

                bool isValid = TryValidatePacket(packet, out TelemetryRecord? record, out string reason);

                if (isValid && record != null)
                {
                    // Good packet handling will be added during integration
                }
                else
                {
                    // Bad packet handling will be added during integration
                }
            }
        }

        // Validates the telemetry data and checksum in a received packet
        public bool TryValidatePacket(TelemetryPacket packet, out TelemetryRecord? record, out string reason)
        {
            bool isValid = false;
            record = null;
            reason = string.Empty;

            bool isDataValid = TelemetryRecord.TryParse(packet.Data, out TelemetryRecord? parsedRecord);

            if (isDataValid && parsedRecord != null)
            {
                int calculatedChecksum = checksumCalculator.Calculate(parsedRecord);

                if (calculatedChecksum == packet.Checksum)
                {
                    record = parsedRecord;
                    isValid = true;
                }
                else
                {
                    reason = $"Checksum mismatch (got {packet.Checksum}, expected {calculatedChecksum})";
                }
            }
            else
            {
                reason = "Telemetry data does not contain nine readable values";
            }

            return isValid;
        }
    }
}