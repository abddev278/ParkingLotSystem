using System;
using System.Drawing;
using System.Windows.Forms;

namespace ParkingLotSystem
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        TextBox txtPlate;
        TextBox txtTicket;

        Label lblEntryStatus;
        Label lblPayment;
        Label lblPaymentStatus;
        Label lblExitInfo;

        ListView listSlots;

        ComboBox cmbVehicle; // NEW

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            // =========================
            // Main Form
            // =========================
            this.Text = "Parking Lot Management System";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(242, 242, 242);

            // =========================
            // TOP BUTTONS
            // =========================
            Button btnEntryTop = new Button();
            btnEntryTop.Text = "Car Entry Gate";
            btnEntryTop.BackColor = Color.FromArgb(58, 124, 165);
            btnEntryTop.ForeColor = Color.White;
            btnEntryTop.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnEntryTop.SetBounds(20, 20, 240, 50);
            btnEntryTop.Click += btnEnter_Click;
            Controls.Add(btnEntryTop);

            Button btnExitTop = new Button();
            btnExitTop.Text = "Car Exit Gate";
            btnExitTop.BackColor = Color.FromArgb(192, 57, 43);
            btnExitTop.ForeColor = Color.White;
            btnExitTop.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnExitTop.SetBounds(280, 20, 240, 50);
            Controls.Add(btnExitTop);

            Button btnPaymentTop = new Button();
            btnPaymentTop.Text = "Payment Kiosk";
            btnPaymentTop.BackColor = Color.FromArgb(46, 134, 193);
            btnPaymentTop.ForeColor = Color.White;
            btnPaymentTop.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnPaymentTop.SetBounds(540, 20, 240, 50);
            Controls.Add(btnPaymentTop);

            Button btnSlotsTop = new Button();
            btnSlotsTop.Text = "View Parking Slots";
            btnSlotsTop.BackColor = Color.FromArgb(22, 160, 133);
            btnSlotsTop.ForeColor = Color.White;
            btnSlotsTop.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSlotsTop.SetBounds(800, 20, 240, 50);
            Controls.Add(btnSlotsTop);

            // =========================
            // ENTRY PANEL
            // =========================
            GroupBox gbEntry = new GroupBox();
            gbEntry.Text = "Car Entry Gate";
            gbEntry.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbEntry.SetBounds(20, 90, 500, 220);
            Controls.Add(gbEntry);

            Label lblPlate = new Label();
            lblPlate.Text = "Enter License Plate:";
            lblPlate.SetBounds(20, 40, 200, 25);
            gbEntry.Controls.Add(lblPlate);

            txtPlate = new TextBox();
            txtPlate.SetBounds(20, 70, 300, 30);
            gbEntry.Controls.Add(txtPlate);

            // ===== Vehicle Type (NEW – minimal change) =====
            Label lblVehicle = new Label();
            lblVehicle.Text = "Vehicle Type:";
            lblVehicle.SetBounds(340, 40, 120, 25);
            gbEntry.Controls.Add(lblVehicle);

            cmbVehicle = new ComboBox();
            cmbVehicle.Name = "cmbVehicle";
            cmbVehicle.Items.AddRange(new string[] { "Car", "SUV", "Truck" });
            cmbVehicle.SelectedIndex = 0;
            cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicle.SetBounds(340, 70, 120, 30);
            gbEntry.Controls.Add(cmbVehicle);
            // =============================================

            Button btnEnter = new Button();
            btnEnter.Text = "Enter";
            btnEnter.SetBounds(20, 120, 120, 40);
            btnEnter.Click += btnEnter_Click;
            gbEntry.Controls.Add(btnEnter);

            lblEntryStatus = new Label();
            lblEntryStatus.SetBounds(20, 170, 450, 35);
            gbEntry.Controls.Add(lblEntryStatus);

            // =========================
            // PAYMENT PANEL
            // =========================
            GroupBox gbPayment = new GroupBox();
            gbPayment.Text = "Payment Kiosk";
            gbPayment.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbPayment.SetBounds(20, 330, 500, 250);
            Controls.Add(gbPayment);

            lblPayment = new Label();
            lblPayment.SetBounds(20, 40, 450, 120);
            gbPayment.Controls.Add(lblPayment);

            Button btnPay = new Button();
            btnPay.Text = "Pay Now";
            btnPay.SetBounds(20, 170, 150, 45);
            btnPay.Click += btnPay_Click;
            gbPayment.Controls.Add(btnPay);

            lblPaymentStatus = new Label();
            lblPaymentStatus.SetBounds(190, 180, 280, 30);
            gbPayment.Controls.Add(lblPaymentStatus);

            // =========================
            // EXIT PANEL
            // =========================
            GroupBox gbExit = new GroupBox();
            gbExit.Text = "Car Exit Gate";
            gbExit.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbExit.SetBounds(540, 330, 500, 250);
            Controls.Add(gbExit);

            Label lblTicket = new Label();
            lblTicket.Text = "Enter Ticket Number:";
            lblTicket.SetBounds(20, 40, 200, 25);
            gbExit.Controls.Add(lblTicket);

            txtTicket = new TextBox();
            txtTicket.SetBounds(20, 70, 300, 30);
            gbExit.Controls.Add(txtTicket);

            Button btnExit = new Button();
            btnExit.Text = "Exit";
            btnExit.SetBounds(20, 120, 120, 40);
            btnExit.Click += btnExit_Click;
            gbExit.Controls.Add(btnExit);

            lblExitInfo = new Label();
            lblExitInfo.SetBounds(170, 120, 300, 60);
            gbExit.Controls.Add(lblExitInfo);

            // =========================
            // PARKING SLOTS PANEL
            // =========================
            GroupBox gbSlots = new GroupBox();
            gbSlots.Text = "Parking Slots Status";
            gbSlots.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            gbSlots.SetBounds(540, 90, 500, 220);
            Controls.Add(gbSlots);

            listSlots = new ListView();
            listSlots.View = View.Details;
            listSlots.FullRowSelect = true;
            listSlots.Columns.Add("Slot", 150);
            listSlots.Columns.Add("Status", 300);
            listSlots.SetBounds(20, 40, 450, 160);
            gbSlots.Controls.Add(listSlots);

            this.ResumeLayout(false);
        }
    }
}
