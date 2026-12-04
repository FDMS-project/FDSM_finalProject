using System.Data;
using FDMS.Common;
using FDMS.GroundTerminal.Core;
using Microsoft.Data.SqlClient;

namespace FDMS.GroundTerminal.Data
{
    // Saves and retrieves telemetry data using Azure SQL
    public class SqlTelemetryRepository : ITelemetryRepository
    {
        private readonly string connectionString;
        private const int MaxAttempts = 3;

        // Overrides DateTime.Now for StoredAt — set in tests to produce a predictable timestamp
        internal DateTime? StoredAtOverride { get; set; }

        // Constructor to initialize the repository with a connection string
        public SqlTelemetryRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        // Saves a valid telemetry packet; redirects to error if tail number exceeds 10 characters
        public async Task SaveTelemetryAsync(
            string tailNumber,
            uint sequenceNumber,
            TelemetryRecord record)
        {
            if (tailNumber.Length > 10)
            {
                await SaveErrorPacketAsync(
                    tailNumber,
                    string.Empty,
                    "Tail number exceeds maximum length of 10 characters");
                return;
            }

            DateTime storedAt = StoredAtOverride ?? DateTime.Now;
            DateTime telemetryTime = record.Date.ToDateTime(record.Time);

            int attempt = 0;
            while (true)
            {
                attempt++;
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        await connection.OpenAsync();

                        using (SqlTransaction transaction = connection.BeginTransaction())
                        {
                            // Upsert the aircraft record: update LastSeen if exists, insert if new
                            string mergeSql =
                                "MERGE Aircraft AS target " +
                                "USING (SELECT @TailNumber AS TailNumber) AS source " +
                                "    ON target.TailNumber = source.TailNumber " +
                                "WHEN MATCHED THEN " +
                                "    UPDATE SET LastSeen = @StoredAt " +
                                "WHEN NOT MATCHED THEN " +
                                "    INSERT (TailNumber, FirstSeen, LastSeen) " +
                                "    VALUES (@TailNumber, @StoredAt, @StoredAt);";

                            using (SqlCommand mergeCmd = new SqlCommand(mergeSql, connection, transaction))
                            {
                                mergeCmd.Parameters.Add(
                                    new SqlParameter("@TailNumber", SqlDbType.VarChar, 10) { Value = tailNumber });
                                mergeCmd.Parameters.Add(
                                    new SqlParameter("@StoredAt", SqlDbType.DateTime2) { Value = storedAt });

                                await mergeCmd.ExecuteNonQueryAsync();
                            }

                            // Insert G-Force parameters row
                            string gforceSql =
                                "INSERT INTO GForceParameters " +
                                "    (TailNumber, PacketSequence, TelemetryTime, AccelX, AccelY, AccelZ, Weight, StoredAt) " +
                                "VALUES " +
                                "    (@TailNumber, @PacketSequence, @TelemetryTime, @AccelX, @AccelY, @AccelZ, @Weight, @StoredAt)";

                            using (SqlCommand gforceCmd = new SqlCommand(gforceSql, connection, transaction))
                            {
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@TailNumber", SqlDbType.VarChar, 10) { Value = tailNumber });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@PacketSequence", SqlDbType.BigInt) { Value = (long)sequenceNumber });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@TelemetryTime", SqlDbType.DateTime2) { Value = telemetryTime });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@AccelX", SqlDbType.Float) { Value = record.AccelX });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@AccelY", SqlDbType.Float) { Value = record.AccelY });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@AccelZ", SqlDbType.Float) { Value = record.AccelZ });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@Weight", SqlDbType.Float) { Value = record.Weight });
                                gforceCmd.Parameters.Add(
                                    new SqlParameter("@StoredAt", SqlDbType.DateTime2) { Value = storedAt });

                                await gforceCmd.ExecuteNonQueryAsync();
                            }

                            // Insert Attitude parameters row
                            string attitudeSql =
                                "INSERT INTO AttitudeParameters " +
                                "    (TailNumber, PacketSequence, TelemetryTime, Altitude, Pitch, Bank, StoredAt) " +
                                "VALUES " +
                                "    (@TailNumber, @PacketSequence, @TelemetryTime, @Altitude, @Pitch, @Bank, @StoredAt)";

                            using (SqlCommand attitudeCmd = new SqlCommand(attitudeSql, connection, transaction))
                            {
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@TailNumber", SqlDbType.VarChar, 10) { Value = tailNumber });
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@PacketSequence", SqlDbType.BigInt) { Value = (long)sequenceNumber });
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@TelemetryTime", SqlDbType.DateTime2) { Value = telemetryTime });
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@Altitude", SqlDbType.Float) { Value = record.Altitude });
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@Pitch", SqlDbType.Float) { Value = record.Pitch });
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@Bank", SqlDbType.Float) { Value = record.Bank });
                                attitudeCmd.Parameters.Add(
                                    new SqlParameter("@StoredAt", SqlDbType.DateTime2) { Value = storedAt });

                                await attitudeCmd.ExecuteNonQueryAsync();
                            }

                            transaction.Commit();
                        }
                    }

                    break;
                }
                catch (SqlException ex)
                {
                    if (attempt >= MaxAttempts)
                    {
                        throw new DatabaseUnavailableException(
                            "Database unavailable after " + MaxAttempts + " attempts.",
                            ex);
                    }
                }
            }
        }

        // Saves a packet that failed parsing or validation to the error table
        public async Task SaveErrorPacketAsync(
            string rawPacket,
            string sourceEndpoint,
            string reason)
        {
            int attempt = 0;
            while (true)
            {
                attempt++;
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        await connection.OpenAsync();

                        string sql =
                            "INSERT INTO ErrorPackets (RawPacket, SourceEndpoint, Reason, StoredAt) " +
                            "VALUES (@RawPacket, @SourceEndpoint, @Reason, @StoredAt)";

                        using (SqlCommand cmd = new SqlCommand(sql, connection))
                        {
                            cmd.Parameters.Add(
                                new SqlParameter("@RawPacket", SqlDbType.NVarChar, -1) { Value = rawPacket });
                            cmd.Parameters.Add(
                                new SqlParameter("@SourceEndpoint", SqlDbType.NVarChar, 500) { Value = sourceEndpoint });
                            cmd.Parameters.Add(
                                new SqlParameter("@Reason", SqlDbType.NVarChar, -1) { Value = reason });
                            cmd.Parameters.Add(
                                new SqlParameter("@StoredAt", SqlDbType.DateTime2) { Value = DateTime.Now });

                            await cmd.ExecuteNonQueryAsync();
                        }
                    }

                    break;
                }
                catch (SqlException ex)
                {
                    if (attempt >= MaxAttempts)
                    {
                        throw new DatabaseUnavailableException(
                            "Database unavailable after " + MaxAttempts + " attempts.",
                            ex);
                    }
                }
            }
        }

        // Searches telemetry data by tail number and time range, joining both parameter tables
        public async Task<List<TelemetryRow>> SearchAsync(SearchCriteria criteria)
        {
            List<TelemetryRow> results = new List<TelemetryRow>();

            int attempt = 0;
            while (true)
            {
                attempt++;
                results.Clear();
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        await connection.OpenAsync();

                        string sql =
                            "SELECT g.TailNumber, g.PacketSequence, g.TelemetryTime, " +
                            "       g.AccelX, g.AccelY, g.AccelZ, g.Weight, " +
                            "       a.Altitude, a.Pitch, a.Bank, g.StoredAt " +
                            "FROM GForceParameters g " +
                            "INNER JOIN AttitudeParameters a " +
                            "    ON g.TailNumber = a.TailNumber " +
                            "    AND g.PacketSequence = a.PacketSequence " +
                            "    AND g.StoredAt = a.StoredAt " +
                            "WHERE g.TailNumber = @TailNumber " +
                            "    AND g.TelemetryTime BETWEEN @FromTime AND @ToTime " +
                            "ORDER BY g.TelemetryTime";

                        using (SqlCommand cmd = new SqlCommand(sql, connection))
                        {
                            cmd.Parameters.Add(
                                new SqlParameter("@TailNumber", SqlDbType.VarChar, 10) { Value = criteria.TailNumber });
                            cmd.Parameters.Add(
                                new SqlParameter("@FromTime", SqlDbType.DateTime2) { Value = criteria.FromTime });
                            cmd.Parameters.Add(
                                new SqlParameter("@ToTime", SqlDbType.DateTime2) { Value = criteria.ToTime });

                            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    TelemetryRow row = new TelemetryRow(
                                        (string)reader["TailNumber"],
                                        (uint)(long)reader["PacketSequence"],
                                        (DateTime)reader["TelemetryTime"],
                                        (double)reader["AccelX"],
                                        (double)reader["AccelY"],
                                        (double)reader["AccelZ"],
                                        (double)reader["Weight"],
                                        (double)reader["Altitude"],
                                        (double)reader["Pitch"],
                                        (double)reader["Bank"],
                                        (DateTime)reader["StoredAt"]);

                                    results.Add(row);
                                }
                            }
                        }
                    }

                    break;
                }
                catch (SqlException ex)
                {
                    if (attempt >= MaxAttempts)
                    {
                        throw new DatabaseUnavailableException(
                            "Database unavailable after " + MaxAttempts + " attempts.",
                            ex);
                    }
                }
            }

            return results;
        }

        // Returns all distinct tail numbers stored in the Aircraft table
        public async Task<List<string>> GetTailNumbersAsync()
        {
            List<string> tailNumbers = new List<string>();

            int attempt = 0;
            while (true)
            {
                attempt++;
                tailNumbers.Clear();
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        await connection.OpenAsync();

                        string sql =
                            "SELECT DISTINCT TailNumber FROM Aircraft ORDER BY TailNumber";

                        using (SqlCommand cmd = new SqlCommand(sql, connection))
                        {
                            using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                            {
                                while (await reader.ReadAsync())
                                {
                                    tailNumbers.Add((string)reader["TailNumber"]);
                                }
                            }
                        }
                    }

                    break;
                }
                catch (SqlException ex)
                {
                    if (attempt >= MaxAttempts)
                    {
                        throw new DatabaseUnavailableException(
                            "Database unavailable after " + MaxAttempts + " attempts.",
                            ex);
                    }
                }
            }

            return tailNumbers;
        }
    }
}
