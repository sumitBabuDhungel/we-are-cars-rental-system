using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeAreCarsRentalSystem
{
    public partial class SummaryForm : Form
    {
        private Booking _booking;

         public SummaryForm(Booking booking)
         {
             InitializeComponent();
             _booking = booking;
             DisplaySummary();
             LoadBookings();
         }

        private void DisplaySummary()
          {
            // Customer
            lblCustomerName.Text = _booking.Customer.Name;
            lblCustomerAddress.Text = _booking.Customer.Address;
            lblAge.Text = _booking.Customer.Age.ToString();
            lblHasLicense.Text = _booking.Customer.HasLicense ? "Yes" : "No";

            // Car
            lblCarId.Text = _booking.Car.CarId;
            lblCarType.Text = _booking.Car.CarType;
            lblFuelType.Text = _booking.Car.FuelType;
            lblMileage.Text = _booking.Car.Mileage.ToString();

            // Booking
            lblDays.Text = _booking.NumberOfDays.ToString();
            lblTotalCost.Text = _booking.TotalCost.ToString("£0.00");
        }

        private void ButtonOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void FormatDataGridView()
        {
            dgvBookings.Columns["BookingId"].Visible = false;

            dgvBookings.Columns["CustomerName"].HeaderText = "Customer Name";
            dgvBookings.Columns["CustomerName"].Width = 150;

            dgvBookings.Columns["CustomerAddress"].HeaderText = "Address";
            dgvBookings.Columns["CustomerAddress"].Width = 200;

            dgvBookings.Columns["Age"].HeaderText = "Age";
            dgvBookings.Columns["Age"].Width = 60;

            dgvBookings.Columns["HasLicense"].HeaderText = "License";
            dgvBookings.Columns["HasLicense"].Width = 70;

            dgvBookings.Columns["CarId"].HeaderText = "Car ID";
            dgvBookings.Columns["CarId"].Width = 80;

            dgvBookings.Columns["CarType"].HeaderText = "Car Type";
            dgvBookings.Columns["CarType"].Width = 100;

            dgvBookings.Columns["Mileage"].HeaderText = "Mileage";
            dgvBookings.Columns["Mileage"].Width = 80;

            dgvBookings.Columns["FuelType"].HeaderText = "Fuel";
            dgvBookings.Columns["FuelType"].Width = 80;

            dgvBookings.Columns["NumberOfDays"].HeaderText = "Days";
            dgvBookings.Columns["NumberOfDays"].Width = 60;

            dgvBookings.Columns["TotalCost"].HeaderText = "Total (£)";
            dgvBookings.Columns["TotalCost"].DefaultCellStyle.Format = "C2";
            dgvBookings.Columns["TotalCost"].Width = 90;

            dgvBookings.Columns["CreatedDate"].HeaderText = "Date";
            dgvBookings.Columns["CreatedDate"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvBookings.Columns["CreatedDate"].Width = 100;
        }

        private void LoadBookings()
        {
            DatabaseHelper db = new DatabaseHelper();
            string query = "SELECT * FROM Bookings ORDER BY CreatedDate DESC";
            DataTable dt = db.ReadAllData(query);
            dgvBookings.DataSource = dt;
        }

    }
}
