using FDMS.Common;

namespace FDMS.GroundTerminal.Core
{
    // Interface for telemetry database operations
    public interface ITelemetryRepository
    {
        Task SaveTelemetryAsync(
            string tailNumber,
            uint sequenceNumber,
            TelemetryRecord record);

        Task SaveErrorPacketAsync(
            string rawPacket,
            string sourceEndpoint,
            string reason);

        Task<List<TelemetryRow>> SearchAsync(
            SearchCriteria criteria);

        Task<List<string>> GetTailNumbersAsync();
    }
}