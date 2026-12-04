using System;
using System.Collections.Generic;
using System.Text;

namespace FDMS.Transmitter.Core
{
    public interface ITelemetrySource
    {
        // Identify the flight by Tail number 
        string TailNumber { get; }

        //Returns the telementry lines one at a time, in file order, skipping blank lines
        IEnumerable<string> ReadLines();
    }
}
