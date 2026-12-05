namespace FDMS.GroundTerminal.Core
{
    // Class to store criteria used when searching telemetry data
    public class SearchCriteria
    {
        private readonly string tailNumber;
        private readonly DateTime fromTime;
        private readonly DateTime toTime;
        private readonly string dataType;

        // Properties to provide read-only access to search criteria
        public string TailNumber
        {
            get
            {
                return tailNumber;
            }
        }

        public DateTime FromTime
        {
            get
            {
                return fromTime;
            }
        }

        public DateTime ToTime
        {
            get
            {
                return toTime;
            }
        }

        public string DataType
        {
            get
            {
                return dataType;
            }
        }

        // Constructor to initialize telemetry search criteria
        public SearchCriteria(string tailNumber, DateTime fromTime, DateTime toTime, string dataType)
        {
            this.tailNumber = tailNumber;
            this.fromTime = fromTime;
            this.toTime = toTime;
            this.dataType = dataType;
        }
    }
}