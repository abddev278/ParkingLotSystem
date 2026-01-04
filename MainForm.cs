using System;
using System.Linq;
using System.Windows.Forms;
using ParkingLotSystem.Services;
using ParkingLotSystem.Models;

namespace ParkingLotSystem
{
    public partial class MainForm : Form
    {
        ParkingService service = new ParkingService();

        public MainForm()
        {
            InitializeComponent();
            RefreshSlots();
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlate.Text))
                return;

            string vehicleType = cmbVehicle.Text;

            var ticket = service.EnterCar(txtPlate.Text, vehicleType);
            if (ticket == null)
            {
                lblEntryStatus.Text = "Parking Full!";
                return;
            }

            lblEntryStatus.Text =
                "Slot: " + ticket.SlotNumber +
                " | Ticket: " + ticket.TicketNumber +
                " | Vehicle: " + ticket.VehicleType;

            RefreshSlots();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            var ticket = service.GetTicket(txtTicket.Text);
            if (ticket == null || ticket.IsClosed)
            {
                lblPayment.Text = "Invalid Ticket";
                return;
            }

            double fee = service.CalculateFee(ticket);
            ticket.IsPaid = true;

            lblPayment.Text =
                "Vehicle: " + ticket.VehicleType +
                "\nEntry: " + ticket.EntryTime +
                "\nFee: $" + fee.ToString("0.00");

            lblPaymentStatus.Text = "Payment Successful";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var ticket = service.GetTicket(txtTicket.Text);
            if (ticket == null || !ticket.IsPaid || ticket.IsClosed)
            {
                lblExitInfo.Text = "Exit not allowed";
                return;
            }

            double fee = service.CalculateFee(ticket);
            service.ExitCar(ticket, fee);

            lblExitInfo.Text = "Exited | Fee: $" + fee.ToString("0.00");
            RefreshSlots();
        }

        private void RefreshSlots()
        {
            listSlots.Items.Clear();
            foreach (var s in service.Slots)
            {
                var item = new ListViewItem("Slot " + s.SlotNumber);
                item.SubItems.Add(s.IsOccupied ? "Occupied" : "Available");
                listSlots.Items.Add(item);
            }
        }
    }
}
