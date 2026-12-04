using FDMS.GroundTerminal.Core;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace FDMS.Tests
{
    // Tests for ground terminal session statistics
    [TestClass]
    public class SessionStatisticsTests
    {
        // Tests that packet counters are updated correctly
        [TestMethod]
        public void RecordPackets_UpdatesCounters()
        {
            SessionStatistics statistics = new SessionStatistics();

            statistics.RecordReceivedPacket();
            statistics.RecordReceivedPacket();

            statistics.RecordGoodPacket();

            statistics.RecordBadPacket();

            Assert.AreEqual(2, statistics.ReceivedPackets);
            Assert.AreEqual(1, statistics.GoodPackets);
            Assert.AreEqual(1, statistics.BadPackets);
        }

        // Tests that connected aircraft are added without duplicates
        [TestMethod]
        public void AddConnectedAircraft_DoesNotAddDuplicates()
        {
            SessionStatistics statistics = new SessionStatistics();

            statistics.AddConnectedAircraft("C-CHEW");
            statistics.AddConnectedAircraft("C-CHEW");
            statistics.AddConnectedAircraft("C-FGAX");

            Assert.AreEqual(2, statistics.ConnectedAircraftCount);
        }

        // Tests that an aircraft can be removed from the connected list
        [TestMethod]
        public void RemoveConnectedAircraft_RemovesAircraft()
        {
            SessionStatistics statistics = new SessionStatistics();

            statistics.AddConnectedAircraft("C-CHEW");
            statistics.AddConnectedAircraft("C-FGAX");

            statistics.RemoveConnectedAircraft("C-CHEW");

            List<string> connectedAircraft = statistics.GetConnectedAircraft();

            Assert.AreEqual(1, statistics.ConnectedAircraftCount);

            CollectionAssert.DoesNotContain(connectedAircraft, "C-CHEW");

            CollectionAssert.Contains(connectedAircraft, "C-FGAX");
        }

        // Tests that the latest packet number is stored for each aircraft
        [TestMethod]
        public void UpdateLastPacketNumber_StoresLatestSequenceNumber()
        {
            SessionStatistics statistics = new SessionStatistics();

            statistics.UpdateLastPacketNumber("C-CHEW", 10);

            statistics.UpdateLastPacketNumber("C-CHEW", 11);

            bool found = statistics.TryGetLastPacketNumber("C-CHEW", out uint sequenceNumber);

            Assert.IsTrue(found);
            Assert.AreEqual((uint)11, sequenceNumber);
        }

        // Tests that an unknown aircraft has no stored packet number
        [TestMethod]
        public void TryGetLastPacketNumber_UnknownAircraft_ReturnsFalse()
        {
            SessionStatistics statistics = new SessionStatistics();

            bool found = statistics.TryGetLastPacketNumber("C-GEFC", out uint sequenceNumber);

            Assert.IsFalse(found);
            Assert.AreEqual((uint)0, sequenceNumber);
        }
    }
}