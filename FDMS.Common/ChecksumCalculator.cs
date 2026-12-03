namespace FDMS.Common
{
    // Class to calculate telemetry packet checksums
    public class ChecksumCalculator : IChecksumCalculator
    {
        // Calculates the checksum using altitude, pitch, and bank values
        public int Calculate(TelemetryRecord record)
        {
            double checksumValue = (record.Altitude + record.Pitch + record.Bank) / 3.0;

            int checksum = (int)checksumValue;

            return checksum;
        }
    }
}