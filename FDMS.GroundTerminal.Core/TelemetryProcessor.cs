using FDMS.Common;
using System.Threading.Channels;

namespace FDMS.GroundTerminal.Core
{
    // Class to process telemetry packets received by the ground terminal
    public class TelemetryProcessor
    {
        private readonly ITelemetryRepository telemetryRepository;
        private readonly SessionStatistics sessionStatistics;
        private readonly Channel<ReceivedTelemetry> packetChannel;

        private const int DatabaseRetryDelayMilliseconds = 1000;

        // Event to notify subscribers when valid telemetry has been processed
        public event Action<TelemetryPacket, TelemetryRecord>? TelemetryProcessed;

        // Constructor to initialize the telemetry processor
        public TelemetryProcessor(
            ITelemetryRepository telemetryRepository,
            SessionStatistics sessionStatistics,
            Channel<ReceivedTelemetry> packetChannel)
        {
            this.telemetryRepository = telemetryRepository;
            this.sessionStatistics = sessionStatistics;
            this.packetChannel = packetChannel;
        }

        // Processes telemetry messages from the packet channel
        public async Task ProcessPacketsAsync()
        {
            while (await packetChannel.Reader.WaitToReadAsync())
            {
                ReceivedTelemetry receivedTelemetry =
                    await packetChannel.Reader.ReadAsync();

                try
                {
                    sessionStatistics.RecordReceivedPacket();

                    if (receivedTelemetry.Packet != null)
                    {
                        bool isDataValid =
                            TelemetryRecord.TryParse(
                                receivedTelemetry.Packet.Data,
                                out TelemetryRecord? record);

                        if (isDataValid && record != null)
                        {
                            await SaveTelemetryWithRecoveryAsync(
                                receivedTelemetry.Packet.TailNumber,
                                receivedTelemetry.Packet.SequenceNumber,
                                record);

                            sessionStatistics.RecordGoodPacket();

                            sessionStatistics.UpdateLastPacketNumber(
                                receivedTelemetry.Packet.TailNumber,
                                receivedTelemetry.Packet.SequenceNumber);

                            Action<TelemetryPacket, TelemetryRecord>? handler =
                                TelemetryProcessed;

                            if (handler != null)
                            {
                                handler(
                                    receivedTelemetry.Packet,
                                    record);
                            }
                        }
                        else
                        {
                            await SaveErrorPacketWithRecoveryAsync(
                                receivedTelemetry.RawPacket,
                                receivedTelemetry.SourceEndpoint,
                                "Telemetry data could not be read");

                            sessionStatistics.RecordBadPacket();
                        }
                    }
                    else
                    {
                        await SaveErrorPacketWithRecoveryAsync(
                            receivedTelemetry.RawPacket,
                            receivedTelemetry.SourceEndpoint,
                            receivedTelemetry.ParseError);

                        sessionStatistics.RecordBadPacket();
                    }
                }
                catch (Exception)
                {
                    // Skip this packet and continue processing the next packet
                }
            }
        }

        // Keeps retrying a valid packet until the database save succeeds
        private async Task SaveTelemetryWithRecoveryAsync(
            string tailNumber,
            uint sequenceNumber,
            TelemetryRecord record)
        {
            bool isSaved = false;

            while (!isSaved)
            {
                try
                {
                    await telemetryRepository.SaveTelemetryAsync(
                        tailNumber,
                        sequenceNumber,
                        record);

                    isSaved = true;
                }
                catch (DatabaseUnavailableException)
                {
                    await Task.Delay(
                        DatabaseRetryDelayMilliseconds);
                }
            }
        }

        // Keeps retrying an error packet until the database save succeeds
        private async Task SaveErrorPacketWithRecoveryAsync(
            string rawPacket,
            string sourceEndpoint,
            string reason)
        {
            bool isSaved = false;

            while (!isSaved)
            {
                try
                {
                    await telemetryRepository.SaveErrorPacketAsync(
                        rawPacket,
                        sourceEndpoint,
                        reason);

                    isSaved = true;
                }
                catch (DatabaseUnavailableException)
                {
                    await Task.Delay(
                        DatabaseRetryDelayMilliseconds);
                }
            }
        }
    }
}