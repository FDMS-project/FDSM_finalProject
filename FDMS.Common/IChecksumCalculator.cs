namespace FDMS.Common
{
    // Interface for telemetry checksum calculation
    public interface IChecksumCalculator
    {
        int Calculate(TelemetryRecord record);
    }
}