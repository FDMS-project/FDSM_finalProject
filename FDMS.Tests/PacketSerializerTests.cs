using FDMS.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FDMS.Tests
{
    // Tests for building and parsing telemetry packets
    [TestClass]
    public class PacketSerializerTests
    {
        // Tests the packet format using the first C-CHEW telemetry line
        [TestMethod]
        public void Build_ChewFirstLine_ReturnsExpectedPacket()
        {
            string data = "2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201";

            TelemetryPacket packet = new TelemetryPacket("C-CHEW", 1, data, 1329);

            string result = PacketSerializer.Build(packet);

            string expected = "C-CHEW;1;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201;1329";

            Assert.AreEqual(expected, result);
        }

        // Tests that a valid packet is accepted
        [TestMethod]
        public void TryParse_ValidPacket_ReturnsTrue()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW;1;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201;1329";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsTrue(result);
            Assert.IsNotNull(packet);
            Assert.AreEqual(string.Empty, reason);
        }

        // Tests that a packet with the wrong checksum is rejected
        [TestMethod]
        public void TryParse_WrongChecksum_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW;1;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201;1330";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);
            Assert.IsFalse(string.IsNullOrEmpty(reason));
        }

        // Tests that a packet with only three fields is rejected
        [TestMethod]
        public void TryParse_ThreeFields_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW;1;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);
            Assert.IsFalse(string.IsNullOrEmpty(reason));
        }

        // Tests that a non-numeric sequence number is rejected
        [TestMethod]
        public void TryParse_InvalidSequence_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW;two;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201;1329";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);
            Assert.IsFalse(string.IsNullOrEmpty(reason));
        }

        // Tests that telemetry data with only eight values is rejected
        [TestMethod]
        public void TryParse_EightTelemetryValues_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW;3;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016;1329";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);
            Assert.IsFalse(string.IsNullOrEmpty(reason));
        }

        // Tests that garbage text is rejected without throwing an exception
        [TestMethod]
        public void TryParse_GarbageText_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "hello world";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);
            Assert.IsFalse(string.IsNullOrEmpty(reason));
        }

        // Tests that a packet with a tail number longer than 10 characters is rejected
        [TestMethod]
        public void TryParse_LongTailNumber_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-TOO-LONG-TAIL;1;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201;1329";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);
            Assert.AreEqual("Aircraft tail number is invalid", reason);
        }

        // Tests that a packet with five fields is rejected
        [TestMethod]
        public void TryParse_FiveFields_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW;1;2026-09-05,9:40:57,-0.022142,0.058109,0.345075,2252.778320,3987.080566,-0.072016,-0.006201;1329;EXTRA";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);

            Assert.AreEqual("Packet does not contain exactly four fields", reason);
        }

        // Tests that a packet containing only spaces is rejected
        [TestMethod]
        public void TryParse_SpacesOnly_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "     ";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);

            Assert.AreEqual("Packet does not contain exactly four fields", reason);
        }

        // Tests that SQL-like text is rejected safely
        [TestMethod]
        public void TryParse_SqlLikeText_ReturnsFalse()
        {
            ChecksumCalculator calculator = new ChecksumCalculator();

            string packetData = "C-CHEW';DROP TABLE Aircraft;--";

            bool result = PacketSerializer.TryParse(packetData, calculator, out TelemetryPacket? packet, out string reason);

            Assert.IsFalse(result);
            Assert.IsNull(packet);

            Assert.AreEqual("Packet does not contain exactly four fields", reason);
        }
    }
}