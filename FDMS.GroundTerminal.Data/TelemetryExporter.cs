using FDMS.GroundTerminal.Core;

namespace FDMS.GroundTerminal.Data
{
    // Static utility class for exporting telemetry search results to a text file
    public static class TelemetryExporter
    {
        // Writes telemetry rows to a tab-separated text file with a header line
        public static void Export(List<TelemetryRow> rows, string filePath)
        {
            if (rows == null)
            {
                throw new ArgumentException("Rows cannot be null.", nameof(rows));
            }

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(
                    "TailNumber\tPacketSequence\tTelemetryTime\tAccelX\tAccelY\tAccelZ\tWeight\tAltitude\tPitch\tBank\tStoredAt");

                foreach (TelemetryRow row in rows)
                {
                    writer.WriteLine(
                        row.TailNumber + "\t" +
                        row.PacketSequence + "\t" +
                        row.TelemetryTime.ToString("yyyy-MM-dd HH:mm:ss") + "\t" +
                        row.AccelX + "\t" +
                        row.AccelY + "\t" +
                        row.AccelZ + "\t" +
                        row.Weight + "\t" +
                        row.Altitude + "\t" +
                        row.Pitch + "\t" +
                        row.Bank + "\t" +
                        row.StoredAt.ToString("yyyy-MM-dd HH:mm:ss"));
                }
            }
        }
    }
}
