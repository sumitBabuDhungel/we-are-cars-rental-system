using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using WeAreCarsRentalSystem;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using Microsoft.Data.SqlClient;

namespace WeAreCarsRentalSystem
{
    public partial class MainForm : Form
    {
        private Booking currentBooking;
        public MainForm()
        {
            InitializeComponent();
        }

    private void ButtonCalculate_Click(object sender, EventArgs e)
        {
            // validation of car type

            if (ComboBoxCarType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select car type.");
                return;

            }

        // validation of fuel type
         if (!RadioButtonPetrol.Checked && !RadioButtonDiesel.Checked)
            {
                MessageBox.Show("Please select fuel type.");
                return;
            }

        // Empty field validation 

            if (string.IsNullOrWhiteSpace(TextCustomerName.Text) ||
                string.IsNullOrWhiteSpace(TextCustomerAddress.Text) ||
                string.IsNullOrWhiteSpace(TextCarID.Text)
                )
            {
                MessageBox.Show("Please enter your full information.");
                return;
            }

        // Age validation 

            if (numericUpDownAge.Value < 18)
            {
                MessageBox.Show("Booking cancelled, Because the customer must be at least 18 years old.");
                return;
            }

          // Licen validation

            if (!RadioButtonYes.Checked)
            {
                MessageBox.Show("Booking cancelled, Because the customer must have a valid driving license.");
                return;
            }


          Customer customer = new Customer
            {

                Name = TextCustomerName.Text,
                Address = TextCustomerAddress.Text,
                Age = (int)numericUpDownAge.Value,
                HasLicense = RadioButtonYes.Checked

            };

        // Object Creation 

           Car car = new Car
            {
                CarId = TextCarID.Text,
                CarType = ComboBoxCarType.SelectedItem.ToString(),
                Mileage = (int)numericUpDownMileage.Value,
                HasBreakdown = CheckBoxBreakDown.Checked,
                FuelType = RadioButtonPetrol.Checked ? "Petrol" : "Diesel"

        };



            Booking booking = new Booking
            {
                NumberOfDays =(int)NumericUpDownDays.Value,
                Customer = customer,
                Car = car,
            };

            // The validation of input is done at the user interface level and inputs like Car,Customer,etc are just utilized as the domain classes.

            double dailyRate = 50;

            //Car type pricing 

            if (car.CarType == "SUV")
            {
                dailyRate += 20;
            }

            else if (car.CarType == "Sedan")
            {
                dailyRate += 10;
            }

            //Fuel type pricing 

            if(car.FuelType == "Diesel")
            {
                dailyRate += 5; 
            }

            // Breakdown charge 

            if (car.HasBreakdown) {

                dailyRate += 15;
            }

            // Total cost for renting a car

            booking.TotalCost = dailyRate * booking.NumberOfDays;
            
            TextTotalCost.Text = booking.TotalCost.ToString("£0.00");

            currentBooking = booking;

            DatabaseHelper db = new DatabaseHelper();

            string insertQuery = @"
                INSERT INTO Bookings
                (
                    CustomerName, CustomerAddress, Age, HasLicense,
                    CarId, CarType, Mileage, HasBreakdown, FuelType,
                    NumberOfDays, TotalCost
                )
                VALUES
                (
                    @CustomerName, @CustomerAddress, @Age, @HasLicense,
                    @CarId, @CarType, @Mileage, @HasBreakdown, @FuelType,
                    @NumberOfDays, @TotalCost
                )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@CustomerName", currentBooking.Customer.Name),
                new SqlParameter("@CustomerAddress", currentBooking.Customer.Address),
                new SqlParameter("@Age", currentBooking.Customer.Age),
                new SqlParameter("@HasLicense", currentBooking.Customer.HasLicense),
                new SqlParameter("@CarId", currentBooking.Car.CarId),
                new SqlParameter("@CarType", currentBooking.Car.CarType),
                new SqlParameter("@Mileage", currentBooking.Car.Mileage),
                new SqlParameter("@HasBreakdown", currentBooking.Car.HasBreakdown),
                new SqlParameter("@FuelType", currentBooking.Car.FuelType),
                new SqlParameter("@NumberOfDays", currentBooking.NumberOfDays),
                new SqlParameter("@TotalCost", currentBooking.TotalCost)
            };

            db.ExecuteNonQuery(insertQuery, parameters);

            MessageBox.Show("Booking saved to database successfully");

        }

        private void ButtonClear2_Click(object sender, EventArgs e)
        {
            TextCustomerName.Clear();
            TextCustomerAddress.Clear();
            TextCarID.Clear();
            ComboBoxCarType.SelectedIndex = -1;

            numericUpDownAge.Value = 10;
            numericUpDownMileage.Value = 0;
            NumericUpDownDays.Value = 1;

            RadioButtonYes.Checked = false;
            RadioButtonNo.Checked = false;
            RadioButtonPetrol.Checked = false;
            RadioButtonDiesel.Checked = false;

            CheckBoxBreakDown.Checked = false;
            TextTotalCost.Clear();

            currentBooking = null;
        }

        private void ButtonExit2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ButtonBookingDetails_Click(object sender, EventArgs e)
        {
            if (currentBooking == null)
            {
                MessageBox.Show("Please calculate booking first.");
                return;
            }

            SummaryForm summaryForm = new SummaryForm(currentBooking);
            summaryForm.ShowDialog();
        }
    }
}
