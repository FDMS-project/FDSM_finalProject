using FDMS.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FDMS.Tests
{
    // Tests for the telemetry checksum calculator
    [TestClass]
    public class ChecksumCalculatorTests
    {
        // Tests the checksum using the specification example
        [TestMethod]
        public void Calculate_SpecificationExample_Returns374()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            TelemetryRecord record = new TelemetryRecord(new DateOnly(2026, 1, 1), new TimeOnly(0, 0, 0), 0.0, 0.0, 0.0, 0.0, 1124.106079, 0.022695, 0.001006);

            int checksum = calculator.Calculate(record);

            Assert.AreEqual(374, checksum);
        }

        // Tests the checksum using the first C-CHEW telemetry line
        [TestMethod]
        public void Calculate_ChewFirstLine_Returns1329()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            TelemetryRecord record = new TelemetryRecord(new DateOnly(2026, 9, 5), new TimeOnly(9, 40, 57), 0.0, 0.0, 0.0, 0.0, 3987.080566, -0.072016, -0.006201);

            int checksum = calculator.Calculate(record);

            Assert.AreEqual(1329, checksum);
        }

        // Tests that a negative checksum is truncated toward zero
        [TestMethod]
        public void Calculate_NegativeValue_TruncatesTowardZero()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            TelemetryRecord record = new TelemetryRecord(new DateOnly(2026, 1, 1), new TimeOnly(0, 0, 0), 0.0, 0.0, 0.0, 0.0, 1.0, -5.0, -0.5);

            int checksum = calculator.Calculate(record);

            Assert.AreEqual(-1, checksum);
        }
    }
}