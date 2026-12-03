using System.Globalization;

namespace FDMS.Common
{
    // Class to represent one line of telemetry data as a TelemetryRecord object
    public class TelemetryRecord
    {
        // Private fields to store the values from one line of telemetry data
        private readonly DateOnly date = default;
        private readonly TimeOnly time = default;
        private readonly double accelX = 0.0;
        private readonly double accelY = 0.0;
        private readonly double accelZ = 0.0;
        private readonly double weight = 0.0;
        private readonly double altitude = 0.0;
        private readonly double pitch = 0.0;
        private readonly double bank = 0.0;

        // Properties to provide read-only access to the telemetry fields
        public DateOnly Date
        {
            get
            {
                return date;
            }
        }

        public TimeOnly Time
        {
            get
            {
                return time;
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

        // Constructor to initialize one telemetry record with values from a data line
        public TelemetryRecord(DateOnly date, TimeOnly time, double accelX, double accelY, double accelZ, double weight, double altitude, double pitch, double bank)
        {
            this.date = date;
            this.time = time;
            this.accelX = accelX;
            this.accelY = accelY;
            this.accelZ = accelZ;
            this.weight = weight;
            this.altitude = altitude;
            this.pitch = pitch;
            this.bank = bank;
        }

        // Converts telemetry data into a TelemetryRecord object
        public static bool TryParse(string data, out TelemetryRecord? record)
        {
            bool isValid = false;
            record = null;

            string[] dataFields = data.Split(',', StringSplitOptions.TrimEntries);

            if (dataFields.Length == 10 && dataFields[9] == string.Empty)
            {
                Array.Resize(ref dataFields, 9);
            }

            if (dataFields.Length == 9)
            {
                bool isDateValid = DateOnly.TryParse(dataFields[0], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);

                bool isTimeValid = TimeOnly.TryParseExact(dataFields[1], "H:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly time);

                bool isAccelXValid = double.TryParse(dataFields[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double accelX);

                bool isAccelYValid = double.TryParse(dataFields[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double accelY);

                bool isAccelZValid = double.TryParse(dataFields[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double accelZ);

                bool isWeightValid = double.TryParse(dataFields[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double weight);

                bool isAltitudeValid = double.TryParse(dataFields[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double altitude);

                bool isPitchValid = double.TryParse(dataFields[7], NumberStyles.Float, CultureInfo.InvariantCulture, out double pitch);

                bool isBankValid = double.TryParse(dataFields[8], NumberStyles.Float, CultureInfo.InvariantCulture, out double bank);

                if (isDateValid && isTimeValid && isAccelXValid && isAccelYValid && isAccelZValid && isWeightValid && isAltitudeValid && isPitchValid && isBankValid)
                {
                    record = new TelemetryRecord(date, time, accelX, accelY, accelZ, weight, altitude, pitch, bank);

                    isValid = true;
                }
            }

            return isValid;
        }
    }
}