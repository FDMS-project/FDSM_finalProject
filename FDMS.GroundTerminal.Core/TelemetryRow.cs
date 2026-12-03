namespace FDMS.GroundTerminal.Core
{
    // Class to represent one row of telemetry search results
    public class TelemetryRow
    {
        private readonly string tailNumber;
        private readonly uint packetSequence;
        private readonly DateTime telemetryTime;
        private readonly double accelX;
        private readonly double accelY;
        private readonly double accelZ;
        private readonly double weight;
        private readonly double altitude;
        private readonly double pitch;
        private readonly double bank;
        private readonly DateTime storedAt;

        // Properties to provide read-only access to telemetry search result values
        public string TailNumber
        {
            get
            {
                return tailNumber;
            }
        }

        public uint PacketSequence
        {
            get
            {
                return packetSequence;
            }
        }

        public DateTime TelemetryTime
        {
            get
            {
                return telemetryTime;
            }
        }

        public double AccelX
        {
            get
            {
                return accelX;
            }
        }

        public double AccelY
        {
            get
            {
                return accelY;
            }
        }

        public double AccelZ
        {
            get
            {
                return accelZ;
            }
        }

        public double Weight
        {
            get
            {
                return weight;
            }
        }

        public double Altitude
        {
            get
            {
                return altitude;
            }
        }

        public double Pitch
        {
            get
            {
                return pitch;
            }
        }

        public double Bank
        {
            get
            {
                return bank;
            }
        }

        public DateTime StoredAt
        {
            get
            {
                return storedAt;
            }
        }

        // Constructor to initialize one telemetry search result row
        public TelemetryRow(string tailNumber, uint packetSequence, DateTime telemetryTime, double accelX, double accelY, double accelZ, double weight, double altitude, double pitch, double bank, DateTime storedAt)
        {
            this.tailNumber = tailNumber;
            this.packetSequence = packetSequence;
            this.telemetryTime = telemetryTime;
            this.accelX = accelX;
            this.accelY = accelY;
            this.accelZ = accelZ;
            this.weight = weight;
            this.altitude = altitude;
            this.pitch = pitch;
            this.bank = bank;
            this.storedAt = storedAt;
        }
    }
}