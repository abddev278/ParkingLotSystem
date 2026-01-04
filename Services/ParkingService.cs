using System;
using System.Collections.Generic;
using System.Linq;
using ParkingLotSystem.Models;

namespace ParkingLotSystem.Services
{
    public class ParkingService
    {
        public List<ParkingSlot> Slots = new List<ParkingSlot>();
        public List<Ticket> Tickets = new List<Ticket>();
        public List<Transaction> Transactions = new List<Transaction>();

        public ParkingService()
        {
            for (int i = 1; i <= 10; i++)
            {
                Slots.Add(new ParkingSlot { SlotNumber = i });
            }
        }

      
        public Ticket EnterCar(string plate, string vehicleType)
        {
            ParkingSlot slot = Slots.FirstOrDefault(s => !s.IsOccupied);
            if (slot == null)
                return null;

            slot.IsOccupied = true;

            Ticket ticket = new Ticket
            {
                TicketNumber = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                LicensePlate = plate,
                VehicleType = vehicleType,
                SlotNumber = slot.SlotNumber,
                EntryTime = DateTime.Now,
                IsPaid = false,
                IsClosed = false
            };

            Tickets.Add(ticket);
            return ticket;
        }

        public Ticket GetTicket(string number)
        {
            return Tickets.FirstOrDefault(t => t.TicketNumber == number);
        }


        public double CalculateFee(Ticket ticket)
        {
            int hours = (int)Math.Ceiling(
                (DateTime.Now - ticket.EntryTime).TotalHours);

            double baseFee;
            if (hours <= 1)
                baseFee = 5;
            else
                baseFee = 5 + (hours - 1) * 3;

            if (baseFee > 20)
                baseFee = 20;

            double multiplier = 1;
            if (ticket.VehicleType == "SUV")
                multiplier = 1.5;
            else if (ticket.VehicleType == "Truck")
                multiplier = 2;

            return baseFee * multiplier;
        }

   
        public void ExitCar(Ticket ticket, double fee)
        {
            ParkingSlot slot =
                Slots.First(s => s.SlotNumber == ticket.SlotNumber);

            slot.IsOccupied = false;

            ticket.ExitTime = DateTime.Now;
            ticket.IsClosed = true;

            Transactions.Add(new Transaction
            {
                TicketNumber = ticket.TicketNumber,
                VehicleType = ticket.VehicleType,
                EntryTime = ticket.EntryTime,
                ExitTime = ticket.ExitTime.Value,
                Fee = fee
            });
        }
    }
}
