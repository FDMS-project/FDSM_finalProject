using FDMS.Common;
using System.Threading.Channels;

namespace FDMS.GroundTerminal.Core
{
    // Class to process telemetry packets received by the ground terminal
    public class TelemetryProcessor
    {
        private readonly IChecksumCalculator checksumCalculator;
        private readonly ITelemetryRepository telemetryRepository;
        private readonly SessionStatistics sessionStatistics;
        private readonly Channel<ReceivedTelemetry> packetChannel;

        // Event to notify subscribers when valid telemetry has been processed
        public event Action<TelemetryPacket, TelemetryRecord>? TelemetryProcessed;

        // Constructor to initialize the telemetry processor
        public TelemetryProcessor(IChecksumCalculator checksumCalculator, ITelemetryRepository telemetryRepository, SessionStatistics sessionStatistics, Channel<ReceivedTelemetry> packetChannel)
        {
            this.checksumCalculator = checksumCalculator;
            this.telemetryRepository = telemetryRepository;
            this.sessionStatistics = sessionStatistics;
            this.packetChannel = packetChannel;
        }

        // Processes telemetry messages from the packet channel
        public async Task ProcessPacketsAsync()
        {
            while (await packetChannel.Reader.WaitToReadAsync())
            {
                ReceivedTelemetry receivedTelemetry = await packetChannel.Reader.ReadAsync();

                sessionStatistics.RecordReceivedPacket();

                if (receivedTelemetry.Packet != null)
                {
                    bool isValid = TryValidatePacket(receivedTelemetry.Packet, out TelemetryRecord? record, out string reason);

                    if (isValid && record != null)
                    {
                        await telemetryRepository.SaveTelemetryAsync(receivedTelemetry.Packet.TailNumber, receivedTelemetry.Packet.SequenceNumber, record);

                        sessionStatistics.RecordGoodPacket();

                        sessionStatistics.UpdateLastPacketNumber(receivedTelemetry.Packet.TailNumber, receivedTelemetry.Packet.SequenceNumber);
                        
                        Action<TelemetryPacket, TelemetryRecord>? handler = TelemetryProcessed;

                        if (handler != null)
                        {
                            handler(receivedTelemetry.Packet, record);
                        }
                    }
                    else
                    {
                        await telemetryRepository.SaveErrorPacketAsync(receivedTelemetry.RawPacket, receivedTelemetry.SourceEndpoint, reason);

                        sessionStatistics.RecordBadPacket();
                    }
                }
                else
                {
                    await telemetryRepository.SaveErrorPacketAsync(receivedTelemetry.RawPacket, receivedTelemetry.SourceEndpoint, receivedTelemetry.ParseError);

                    sessionStatistics.RecordBadPacket();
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