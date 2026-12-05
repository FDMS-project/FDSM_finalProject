namespace FDMS.GroundTerminal.Core
{
    // Exception used when the telemetry database is temporarily unavailable
    public class DatabaseUnavailableException : Exception
    {
        public DatabaseUnavailableException()
        {
        }

        public DatabaseUnavailableException(string message)
            : base(message)
        {
        }

        public DatabaseUnavailableException(
            string message,
            Exception innerException)
            : base(message, innerException)
        {
        }
    }
}