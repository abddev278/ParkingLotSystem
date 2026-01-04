using System;

namespace ParkingLotSystem.Models
{
    public class Ticket
    {
        public string TicketNumber { get; set; }
        public string LicensePlate { get; set; }
        public string VehicleType { get; set; }
        public int SlotNumber { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public bool IsPaid { get; set; }
        public bool IsClosed { get; set; }
    }
}
