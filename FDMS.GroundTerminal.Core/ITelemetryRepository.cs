using FDMS.Common;

namespace FDMS.GroundTerminal.Core
{
    // Interface for storing and searching telemetry data
    public interface ITelemetryRepository
    {
        Task SaveTelemetryAsync(string tailNumber, uint sequenceNumber, TelemetryRecord record);

        Task SaveErrorPacketAsync(string rawPacket, string sourceEndpoint, string reason);

        Task<List<TelemetryRow>> SearchAsync(SearchCriteria criteria);
    }
}