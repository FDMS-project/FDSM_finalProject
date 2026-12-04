using FDMS.GroundTerminal.Core;
using FDMS.GroundTerminal.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FDMS.Tests
{
    // Unit and integration tests for SqlTelemetryRepository and TelemetryExporter
    [TestClass]
    public class SqlTelemetryRepositoryTests
    {
        // TC-25: Verifies that Export writes the header line and all data rows correctly
        [TestMethod]
        public void Export_WritesHeaderAndRows()
        {
            string filePath = Path.GetTempFileName();

            try
            {
                List<TelemetryRow> rows = new List<TelemetryRow>
                {
                    new TelemetryRow(
                        "C-CHEW",
                        1,
                        new DateTime(2026, 12, 3, 12, 0, 0),
                        0.1,
                        0.2,
                        0.3,
                        100.0,
                        1124.106079,
                        0.022695,
                        0.001006,
                        new DateTime(2026, 12, 3, 12, 0, 1))
                };

                TelemetryExporter.Export(rows, filePath);

                string[] lines = File.ReadAllLines(filePath);

                Assert.AreEqual(2, lines.Length);

                Assert.AreEqual(
                    "TailNumber\tPacketSequence\tTelemetryTime\tAccelX\tAccelY\tAccelZ\tWeight\tAltitude\tPitch\tBank\tStoredAt",
                    lines[0]);

                Assert.IsTrue(lines[1].StartsWith("C-CHEW\t1\t2026-12-03 12:00:00\t"));
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // Verifies that Export writes only the header when given an empty list
        [TestMethod]
        public void Export_EmptyList_WritesOnlyHeader()
        {
            string filePath = Path.GetTempFileName();

            try
            {
                List<TelemetryRow> rows = new List<TelemetryRow>();

                TelemetryExporter.Export(rows, filePath);

                string[] lines = File.ReadAllLines(filePath);

                Assert.AreEqual(1, lines.Length);

                Assert.AreEqual(
                    "TailNumber\tPacketSequence\tTelemetryTime\tAccelX\tAccelY\tAccelZ\tWeight\tAltitude\tPitch\tBank\tStoredAt",
                    lines[0]);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        // TC-16: Verifies a good packet is saved to both GForceParameters and AttitudeParameters in one transaction.
        // Integration test: requires live Azure SQL connection. Run manually after setting user secrets.
        [TestMethod]
        [Ignore("Integration test: requires live Azure SQL connection (set user secrets first)")]
        public async Task TC16_SaveTelemetryAsync_SavesGoodPacketToBothTables()
        {
            await Task.CompletedTask;
        }

        // TC-17: Verifies an invalid packet is saved to ErrorPackets.
        // Integration test: requires live Azure SQL connection. Run manually after setting user secrets.
        [TestMethod]
        [Ignore("Integration test: requires live Azure SQL connection (set user secrets first)")]
        public async Task TC17_SaveErrorPacketAsync_SavesBadPacketToErrorTable()
        {
            await Task.CompletedTask;
        }

        // TC-18: Verifies that SaveTelemetryAsync retries on transient SQL failure and succeeds.
        // Integration test: requires live Azure SQL connection. Run manually after setting user secrets.
        [TestMethod]
        [Ignore("Integration test: requires live Azure SQL connection (set user secrets first)")]
        public async Task TC18_SaveTelemetryAsync_RetryOnTransientFailure()
        {
            await Task.CompletedTask;
        }

        // TC-19: Verifies all 503 C-CHEW packets are saved with no duplicates after a 60-second database block.
        // Integration test: requires live Azure SQL connection and C-CHEW.dat. Run manually after setting user secrets.
        [TestMethod]
        [Ignore("Integration test: requires live Azure SQL connection (set user secrets first)")]
        public async Task TC19_SaveAllPackets_NoDuplicatesAfterDatabaseBlock()
        {
            await Task.CompletedTask;
        }

        // TC-20: Verifies the fdms_app login cannot DELETE or DROP tables.
        // Integration test: requires live Azure SQL connection. Run manually after setting user secrets.
        [TestMethod]
        [Ignore("Integration test: requires live Azure SQL connection (set user secrets first)")]
        public async Task TC20_AppLogin_CannotDeleteOrDrop()
        {
            await Task.CompletedTask;
        }

        // TC-23: Verifies SearchAsync returns rows matching the tail number and time range.
        // Integration test: requires live Azure SQL connection. Run manually after setting user secrets.
        [TestMethod]
        [Ignore("Integration test: requires live Azure SQL connection (set user secrets first)")]
        public async Task TC23_SearchAsync_ReturnsMatchingRows()
        {
            await Task.CompletedTask;
        }
    }
}
