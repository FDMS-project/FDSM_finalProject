using FDMS.Common;

namespace FDMS.GroundTerminal.Core
{
    // Interface for storing telemetry data in the database
    public interface ITelemetryRepository
    {
        Task SaveTelemetryAsync(string tailNumber, uint sequenceNumber, TelemetryRecord record);

        Task SaveErrorPacketAsync(string rawPacket, string sourceEndpoint, string reason);
    }
}