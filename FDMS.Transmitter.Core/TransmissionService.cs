/*
 * FILE          : TransmissionService.cs
 * PROJECT       : Flight Data Management System (FDMS)
 * PROGRAMMER    : Che-Ping Chien
 * FIRST VERSION : 2026-12-04
 * DESCRIPTION   :
 *   The main loop of the Aircraft Transmission System. Once per second it reads
 *   the next line from the telemetry source, builds a packet with a checksum and
 *   sends it to the ground terminal.
 *
 *   Sequence number rule:
 *   A new flight (new file, or Start after the file finished) starts at 1.
 *   Start after Stop or a disconnect continues from where it stopped.
 */
using FDMS.Common;

namespace FDMS.Transmitter.Core
{
    public class TransmissionService
    {
        // Private fields for services
        private readonly IPacketSender sender;
        private readonly int faultInjectionEveryN = 0;
        private readonly ChecksumCalculator checksumCalculator = new ChecksumCalculator();
        private ITelemetrySource? source = null;

        // Private fields for the current flight
        private IEnumerator<string>? lineEnumerator = null;
        private PeriodicTimer? timer = null;
        private string? pendingPacket = null;
        private uint nextSequence = 1;
        private int packetsSent = 0;
        private int errorCount = 0;
        private bool isFlightInProgress = false;
        private bool isRunning = false;
        private string statusText = "Disconnected";

        // Events to tell the screen when packet is sent
        public event Action<string>? PacketSent;

        // All properties provides read only access to the counters and state

        public int PacketsSent
        {
            get { return packetsSent; }
        }
        public int ErrorCount
        {
            get { return errorCount; }
        }

        public bool IsRunning
        {
            get { return isRunning; }
        }
        public string StatusText
        {
            get { return statusText; }
        }

        //
        // FUNCTION    : TransmissionService
        // DESCRIPTION : Stores the packet sender and the fault-injection setting.
        // PARAMETERS  : IPacketSender sender - sends packets to the ground terminal
        //               int faultInjectionEveryN - 0 = off, N = every Nth checksum is wrong 
        // RETURNS     : None
        //
        public TransmissionService(IPacketSender sender, int faultInjectionEveryN)
        {
            this.sender = sender;
            this.faultInjectionEveryN = faultInjectionEveryN;
        }

        //
        // FUNCTION    : LoadSource
        // DESCRIPTION : Sets the telemetry file to send and resets everything for a new flight and should only be called while the service is not running.
        // PARAMETERS  : ITelemetrySource newSource - the telemetry source for the new flight
        // RETURNS     : None
        //
        public void LoadSource(ITelemetrySource newSource)
        {
            source = newSource;
            ResetFlight();
        }

        //
        // FUNCTION    : StartAsync
        // DESCRIPTION : Connects to the ground terminal and sends one packet per second until the file ends, Stop is pressed or the connection is lost.
        // PARAMETERS  : string ipAddress - ground terminal IP address
        //               int port - ground terminal port
        // RETURNS     : Task
        //
        public async Task StartAsync(string ipAddress, int port)
        {
            if (source == null)
            {
                throw new InvalidOperationException("No telemetry file has been loaded.");
            }

            if (IsRunning)
            {
                return;
            }

            isRunning = true;

            try
            {
                await sender.ConnectAsync(ipAddress, port);
            }
            catch (IOException)
            {
                isRunning = false;
                statusText = "Disconnected - could not reach the GT";
                return;
            }
            if (!isFlightInProgress)
            {
                ResetFlight();
                lineEnumerator = source.ReadLines().GetEnumerator();
                isFlightInProgress = true;
            }

            statusText = "Connected - sending 1 packet per second";

            timer = new PeriodicTimer(TimeSpan.FromSeconds(1));

            try
            {
                bool keepSending = true;

                while (keepSending && await timer.WaitForNextTickAsync())
                {
                    keepSending = await SendNextPacketAsync();
                }
            }
            finally
            {
                timer.Dispose();
                timer = null;
                isRunning = false;

                // Closes the connection; ConnectAsync can open a new one on the next Start
                sender.Dispose();
            }
        }

        //
        // FUNCTION    : Stop
        // DESCRIPTION : Stops sending. The position in the file and the sequence number are kept, so the next Start continues the same flight.
        // PARAMETERS  : None
        // RETURNS     : None
        //
        public void Stop()
        {
            if (timer != null)
            {
                timer.Dispose();
                statusText = "Stopped";
            }
        }

        //
        // FUNCTION    : SendNextPacketAsync
        // DESCRIPTION : Builds the next packet unless one is waiting to be resent, and sends it.
        // PARAMETERS  : None
        // RETURNS     : Task<bool>, true to keep sending, false to stop the loop
        //
        private async Task<bool> SendNextPacketAsync()
        {
            bool keepSending = true;

            if(pendingPacket == null)
            {
                try
                {
                    pendingPacket = BuildNextPacket();
                }
                catch (IOException)
                {
                    statusText = "File error - could not read the telemetry file.";
                    return false;
                }

                // End of the file: the flight is finished, the next Start begins a new flight
                if (pendingPacket == null)
                {
                    EndFlight();
                    statusText = $"Done - {packetsSent} packets sent";
                    return false;
                }
            }

            try
            {
                await sender.SendAsync(pendingPacket);
            }
            catch (IOException)
            {
                statusText = "Disconnected - ground terminal connection lost";
                return false;
            }

            packetsSent++;

            if (PacketSent != null)
            {
                PacketSent(pendingPacket);
            }

            pendingPacket = null;
            nextSequence++;

            return keepSending;
        }

        //
        // FUNCTION    : BuildNextPacket
        // DESCRIPTION : Reads lines until it finds a valid one, then builds the packet and invalid lines are skipped and counted, not sent.
        // PARAMETERS  : None
        // RETURNS     : string? - the packet text, or null at the end of the file
        //
        private string? BuildNextPacket()
        {
            string? packet = null;
            bool isPacketBuilt = false;

            while (!isPacketBuilt && lineEnumerator != null && lineEnumerator.MoveNext())
            {
                string data = CleanLine(lineEnumerator.Current);

                if (TelemetryRecord.TryParse(data, out TelemetryRecord? record) && record != null)
                {
                    int checksum = checksumCalculator.Calculate(record);

                    // Fault injection for testing: make every Nth checksum wrong 
                    if (faultInjectionEveryN > 0 && nextSequence % (uint)faultInjectionEveryN == 0)
                    {
                        checksum++;
                    }

                    TelemetryPacket telemetryPacket = new TelemetryPacket(source!.TailNumber, nextSequence, data, checksum);
                    packet = PacketSerializer.Build(telemetryPacket);
                    isPacketBuilt = true;
                }
                else
                {
                    errorCount++;
                }
            }

            return packet;
        }


        //
        // FUNCTION    : CleanLine
        // DESCRIPTION : Removes the spaces and the trailing comma from a file line.
        // PARAMETERS  : string line - one raw line from the .dat file
        // RETURNS     : string, the cleaned line
        //
        private static string CleanLine(string line)
        {
            // clean up the comma and remove the space and remove the empty string
            string[] fields = line.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
            return string.Join(",", fields);
        }
        //
        // FUNCTION    : ResetFlight
        // DESCRIPTION : Clears the settings of file position, sequence number and counters for a new flight.
        // PARAMETERS  : None
        // RETURNS     : None
        //
        private void ResetFlight()
        {
            EndFlight();
            nextSequence = 1;
            packetsSent = 0;
            errorCount = 0;
        }

        //
        // FUNCTION    : EndFlight
        // DESCRIPTION : Closes the file and marks when the flight finished.
        // PARAMETERS  : None
        // RETURNS     : None
        //
        private void EndFlight()
        {
            if (lineEnumerator != null)
            {
                lineEnumerator.Dispose();
                lineEnumerator = null;
            }

            pendingPacket = null;
            isFlightInProgress = false;
        }
    }
}
