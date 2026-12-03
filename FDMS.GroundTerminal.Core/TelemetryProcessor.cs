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

        // Event to notify subscribers when valid telemetry has been processed
        public event Action<TelemetryPacket, TelemetryRecord>? TelemetryProcessed;

        // Constructor to initialize the telemetry processor
        public TelemetryProcessor(ITelemetryRepository telemetryRepository, SessionStatistics sessionStatistics, Channel<ReceivedTelemetry> packetChannel)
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
                ReceivedTelemetry receivedTelemetry = await packetChannel.Reader.ReadAsync();

                sessionStatistics.RecordReceivedPacket();

                if (receivedTelemetry.Packet != null)
                {
                    bool isDataValid = TelemetryRecord.TryParse(receivedTelemetry.Packet.Data, out TelemetryRecord? record);

                    if (isDataValid && record != null)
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
                        await telemetryRepository.SaveErrorPacketAsync(receivedTelemetry.RawPacket, receivedTelemetry.SourceEndpoint, "Telemetry data could not be read");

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
    }
}