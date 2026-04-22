namespace WeAreCarsRentalSystem
{
    partial class SummaryForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LabelBookingSummary = new System.Windows.Forms.Label();
            this.GroupBookingSummary = new System.Windows.Forms.GroupBox();
            this.lblHasLicense = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.NumericUpDown();
            this.labelCustomerHasLicense = new System.Windows.Forms.Label();
            this.labelCustomerAge = new System.Windows.Forms.Label();
            this.lblTotalCost = new System.Windows.Forms.Label();
            this.lblCustomerAddress = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblSeparator = new System.Windows.Forms.Label();
            this.labelTotalCost = new System.Windows.Forms.Label();
            this.labelDays = new System.Windows.Forms.Label();
            this.labelCustomerAddress = new System.Windows.Forms.Label();
            this.labelCustomerName = new System.Windows.Forms.Label();
            this.ButtonOK = new System.Windows.Forms.Button();
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.groupBoxCarDetails = new System.Windows.Forms.GroupBox();
            this.lblMileage = new System.Windows.Forms.Label();
            this.labelCustomerMileage = new System.Windows.Forms.Label();
            this.lblCarId = new System.Windows.Forms.Label();
            this.lblDays = new System.Windows.Forms.NumericUpDown();
            this.labelCustomerCarID = new System.Windows.Forms.Label();
            this.lblFuelType = new System.Windows.Forms.Label();
            this.lblCarType = new System.Windows.Forms.Label();
            this.lblSeparator2 = new System.Windows.Forms.Label();
            this.lblCustomerNumberOfDays = new System.Windows.Forms.Label();
            this.labelCustomerFuelType = new System.Windows.Forms.Label();
            this.labelCustomerCarType = new System.Windows.Forms.Label();
            this.GroupBookingSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).BeginInit();
            this.groupBoxCarDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDays)).BeginInit();
            this.SuspendLayout();
            // 
            // LabelBookingSummary
            // 
            this.LabelBookingSummary.AutoSize = true;
            this.LabelBookingSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelBookingSummary.Location = new System.Drawing.Point(544, 9);
            this.LabelBookingSummary.Name = "LabelBookingSummary";
            this.LabelBookingSummary.Size = new System.Drawing.Size(299, 38);
            this.LabelBookingSummary.TabIndex = 0;
            this.LabelBookingSummary.Text = "Booking Summary";
            // 
            // GroupBookingSummary
            // 
            this.GroupBookingSummary.BackColor = System.Drawing.Color.WhiteSmoke;
            this.GroupBookingSummary.Controls.Add(this.lblHasLicense);
            this.GroupBookingSummary.Controls.Add(this.lblAge);
            this.GroupBookingSummary.Controls.Add(this.labelCustomerHasLicense);
            this.GroupBookingSummary.Controls.Add(this.labelCustomerAge);
            this.GroupBookingSummary.Controls.Add(this.lblTotalCost);
            this.GroupBookingSummary.Controls.Add(this.lblCustomerAddress);
            this.GroupBookingSummary.Controls.Add(this.lblCustomerName);
            this.GroupBookingSummary.Controls.Add(this.lblSeparator);
            this.GroupBookingSummary.Controls.Add(this.labelTotalCost);
            this.GroupBookingSummary.Controls.Add(this.labelDays);
            this.GroupBookingSummary.Controls.Add(this.labelCustomerAddress);
            this.GroupBookingSummary.Controls.Add(this.labelCustomerName);
            this.GroupBookingSummary.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBookingSummary.Location = new System.Drawing.Point(42, 63);
            this.GroupBookingSummary.Name = "GroupBookingSummary";
            this.GroupBookingSummary.Size = new System.Drawing.Size(625, 315);
            this.GroupBookingSummary.TabIndex = 1;
            this.GroupBookingSummary.TabStop = false;
            this.GroupBookingSummary.Text = "Current Booking";
            // 
            // lblHasLicense
            // 
            this.lblHasLicense.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lblHasLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblHasLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHasLicense.Location = new System.Drawing.Point(211, 209);
            this.lblHasLicense.Name = "lblHasLicense";
            this.lblHasLicense.Size = new System.Drawing.Size(82, 30);
            this.lblHasLicense.TabIndex = 15;
            // 
            // lblAge
            // 
            this.lblAge.Location = new System.Drawing.Point(211, 162);
            this.lblAge.Name = "lblAge";
            this.lblAge.ReadOnly = true;
            this.lblAge.Size = new System.Drawing.Size(82, 27);
            this.lblAge.TabIndex = 14;
            // 
            // labelCustomerHasLicense
            // 
            this.labelCustomerHasLicense.AutoSize = true;
            this.labelCustomerHasLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerHasLicense.Location = new System.Drawing.Point(19, 218);
            this.labelCustomerHasLicense.Name = "labelCustomerHasLicense";
            this.labelCustomerHasLicense.Size = new System.Drawing.Size(115, 20);
            this.labelCustomerHasLicense.TabIndex = 13;
            this.labelCustomerHasLicense.Text = "HasLicense:";
            this.labelCustomerHasLicense.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCustomerAge
            // 
            this.labelCustomerAge.AutoSize = true;
            this.labelCustomerAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerAge.Location = new System.Drawing.Point(21, 169);
            this.labelCustomerAge.Name = "labelCustomerAge";
            this.labelCustomerAge.Size = new System.Drawing.Size(47, 20);
            this.labelCustomerAge.TabIndex = 12;
            this.labelCustomerAge.Text = "Age:";
            this.labelCustomerAge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalCost
            // 
            this.lblTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCost.Location = new System.Drawing.Point(428, 268);
            this.lblTotalCost.Name = "lblTotalCost";
            this.lblTotalCost.Size = new System.Drawing.Size(125, 20);
            this.lblTotalCost.TabIndex = 11;
            // 
            // lblCustomerAddress
            // 
            this.lblCustomerAddress.BackColor = System.Drawing.Color.White;
            this.lblCustomerAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCustomerAddress.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblCustomerAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerAddress.Location = new System.Drawing.Point(211, 96);
            this.lblCustomerAddress.Name = "lblCustomerAddress";
            this.lblCustomerAddress.Size = new System.Drawing.Size(293, 33);
            this.lblCustomerAddress.TabIndex = 7;
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.BackColor = System.Drawing.Color.White;
            this.lblCustomerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerName.Location = new System.Drawing.Point(211, 28);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(293, 30);
            this.lblCustomerName.TabIndex = 0;
            // 
            // lblSeparator
            // 
            this.lblSeparator.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeparator.Location = new System.Drawing.Point(20, 239);
            this.lblSeparator.Name = "lblSeparator";
            this.lblSeparator.Size = new System.Drawing.Size(590, 16);
            this.lblSeparator.TabIndex = 6;
            this.lblSeparator.Text = "_________________________________________________________________________________" +
    "_______________________________";
            // 
            // labelTotalCost
            // 
            this.labelTotalCost.AutoSize = true;
            this.labelTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTotalCost.Location = new System.Drawing.Point(19, 268);
            this.labelTotalCost.Name = "labelTotalCost";
            this.labelTotalCost.Size = new System.Drawing.Size(102, 20);
            this.labelTotalCost.TabIndex = 5;
            this.labelTotalCost.Text = "Total Cost:";
            this.labelTotalCost.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDays
            // 
            this.labelDays.AutoSize = true;
            this.labelDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDays.Location = new System.Drawing.Point(20, 209);
            this.labelDays.Name = "labelDays";
            this.labelDays.Size = new System.Drawing.Size(0, 20);
            this.labelDays.TabIndex = 4;
            this.labelDays.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCustomerAddress
            // 
            this.labelCustomerAddress.AutoSize = true;
            this.labelCustomerAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerAddress.Location = new System.Drawing.Point(19, 101);
            this.labelCustomerAddress.Name = "labelCustomerAddress";
            this.labelCustomerAddress.Size = new System.Drawing.Size(84, 20);
            this.labelCustomerAddress.TabIndex = 1;
            this.labelCustomerAddress.Text = "Address:";
            this.labelCustomerAddress.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCustomerName
            // 
            this.labelCustomerName.AutoSize = true;
            this.labelCustomerName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerName.Location = new System.Drawing.Point(21, 38);
            this.labelCustomerName.Name = "labelCustomerName";
            this.labelCustomerName.Size = new System.Drawing.Size(63, 20);
            this.labelCustomerName.TabIndex = 0;
            this.labelCustomerName.Text = "Name:";
            this.labelCustomerName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ButtonOK
            // 
            this.ButtonOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonOK.Location = new System.Drawing.Point(644, 397);
            this.ButtonOK.Name = "ButtonOK";
            this.ButtonOK.Size = new System.Drawing.Size(99, 29);
            this.ButtonOK.TabIndex = 2;
            this.ButtonOK.Text = "OK";
            this.ButtonOK.UseVisualStyleBackColor = true;
            this.ButtonOK.Click += new System.EventHandler(this.ButtonOK_Click);
            // 
            // dgvBookings
            // 
            this.dgvBookings.AllowUserToAddRows = false;
            this.dgvBookings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBookings.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvBookings.Location = new System.Drawing.Point(0, 442);
            this.dgvBookings.Name = "dgvBookings";
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.RowHeadersWidth = 51;
            this.dgvBookings.RowTemplate.Height = 24;
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.Size = new System.Drawing.Size(1362, 218);
            this.dgvBookings.TabIndex = 3;
            // 
            // groupBoxCarDetails
            // 
            this.groupBoxCarDetails.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBoxCarDetails.Controls.Add(this.lblMileage);
            this.groupBoxCarDetails.Controls.Add(this.labelCustomerMileage);
            this.groupBoxCarDetails.Controls.Add(this.lblCarId);
            this.groupBoxCarDetails.Controls.Add(this.lblDays);
            this.groupBoxCarDetails.Controls.Add(this.labelCustomerCarID);
            this.groupBoxCarDetails.Controls.Add(this.lblFuelType);
            this.groupBoxCarDetails.Controls.Add(this.lblCarType);
            this.groupBoxCarDetails.Controls.Add(this.lblSeparator2);
            this.groupBoxCarDetails.Controls.Add(this.lblCustomerNumberOfDays);
            this.groupBoxCarDetails.Controls.Add(this.labelCustomerFuelType);
            this.groupBoxCarDetails.Controls.Add(this.labelCustomerCarType);
            this.groupBoxCarDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxCarDetails.Location = new System.Drawing.Point(732, 63);
            this.groupBoxCarDetails.Name = "groupBoxCarDetails";
            this.groupBoxCarDetails.Size = new System.Drawing.Size(618, 315);
            this.groupBoxCarDetails.TabIndex = 4;
            this.groupBoxCarDetails.TabStop = false;
            this.groupBoxCarDetails.Text = "Car Details";
            // 
            // lblMileage
            // 
            this.lblMileage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMileage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMileage.Location = new System.Drawing.Point(217, 150);
            this.lblMileage.Name = "lblMileage";
            this.lblMileage.Size = new System.Drawing.Size(287, 32);
            this.lblMileage.TabIndex = 14;
            // 
            // labelCustomerMileage
            // 
            this.labelCustomerMileage.AutoSize = true;
            this.labelCustomerMileage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerMileage.Location = new System.Drawing.Point(19, 162);
            this.labelCustomerMileage.Name = "labelCustomerMileage";
            this.labelCustomerMileage.Size = new System.Drawing.Size(80, 20);
            this.labelCustomerMileage.TabIndex = 13;
            this.labelCustomerMileage.Text = "Mileage:";
            this.labelCustomerMileage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCarId
            // 
            this.lblCarId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCarId.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCarId.Location = new System.Drawing.Point(217, 38);
            this.lblCarId.Name = "lblCarId";
            this.lblCarId.Size = new System.Drawing.Size(287, 32);
            this.lblCarId.TabIndex = 12;
            // 
            // lblDays
            // 
            this.lblDays.Location = new System.Drawing.Point(227, 269);
            this.lblDays.Name = "lblDays";
            this.lblDays.ReadOnly = true;
            this.lblDays.Size = new System.Drawing.Size(82, 27);
            this.lblDays.TabIndex = 5;
            // 
            // labelCustomerCarID
            // 
            this.labelCustomerCarID.AutoSize = true;
            this.labelCustomerCarID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerCarID.Location = new System.Drawing.Point(20, 38);
            this.labelCustomerCarID.Name = "labelCustomerCarID";
            this.labelCustomerCarID.Size = new System.Drawing.Size(70, 20);
            this.labelCustomerCarID.TabIndex = 11;
            this.labelCustomerCarID.Text = "Car ID:";
            this.labelCustomerCarID.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFuelType
            // 
            this.lblFuelType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFuelType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFuelType.Location = new System.Drawing.Point(217, 208);
            this.lblFuelType.Name = "lblFuelType";
            this.lblFuelType.Size = new System.Drawing.Size(287, 29);
            this.lblFuelType.TabIndex = 9;
            // 
            // lblCarType
            // 
            this.lblCarType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCarType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCarType.Location = new System.Drawing.Point(217, 96);
            this.lblCarType.Name = "lblCarType";
            this.lblCarType.Size = new System.Drawing.Size(287, 33);
            this.lblCarType.TabIndex = 8;
            // 
            // lblSeparator2
            // 
            this.lblSeparator2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSeparator2.Location = new System.Drawing.Point(16, 239);
            this.lblSeparator2.Name = "lblSeparator2";
            this.lblSeparator2.Size = new System.Drawing.Size(590, 16);
            this.lblSeparator2.TabIndex = 6;
            this.lblSeparator2.Text = "_________________________________________________________________________________" +
    "_______________________________";
            // 
            // lblCustomerNumberOfDays
            // 
            this.lblCustomerNumberOfDays.AutoSize = true;
            this.lblCustomerNumberOfDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerNumberOfDays.Location = new System.Drawing.Point(19, 268);
            this.lblCustomerNumberOfDays.Name = "lblCustomerNumberOfDays";
            this.lblCustomerNumberOfDays.Size = new System.Drawing.Size(151, 20);
            this.lblCustomerNumberOfDays.TabIndex = 4;
            this.lblCustomerNumberOfDays.Text = "Number of Days:";
            this.lblCustomerNumberOfDays.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCustomerFuelType
            // 
            this.labelCustomerFuelType.AutoSize = true;
            this.labelCustomerFuelType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerFuelType.Location = new System.Drawing.Point(20, 218);
            this.labelCustomerFuelType.Name = "labelCustomerFuelType";
            this.labelCustomerFuelType.Size = new System.Drawing.Size(97, 20);
            this.labelCustomerFuelType.TabIndex = 3;
            this.labelCustomerFuelType.Text = "Fuel Type:";
            this.labelCustomerFuelType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelCustomerCarType
            // 
            this.labelCustomerCarType.AutoSize = true;
            this.labelCustomerCarType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCustomerCarType.Location = new System.Drawing.Point(20, 101);
            this.labelCustomerCarType.Name = "labelCustomerCarType";
            this.labelCustomerCarType.Size = new System.Drawing.Size(91, 20);
            this.labelCustomerCarType.TabIndex = 2;
            this.labelCustomerCarType.Text = "Car Type:";
            this.labelCustomerCarType.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1362, 660);
            this.Controls.Add(this.groupBoxCarDetails);
            this.Controls.Add(this.dgvBookings);
            this.Controls.Add(this.ButtonOK);
            this.Controls.Add(this.GroupBookingSummary);
            this.Controls.Add(this.LabelBookingSummary);
            this.Name = "SummaryForm";
            this.Text = "SummaryForm";
            this.GroupBookingSummary.ResumeLayout(false);
            this.GroupBookingSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBookings)).EndInit();
            this.groupBoxCarDetails.ResumeLayout(false);
            this.groupBoxCarDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lblDays)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LabelBookingSummary;
        private System.Windows.Forms.GroupBox GroupBookingSummary;
        private System.Windows.Forms.Label labelCustomerName;
        private System.Windows.Forms.Label labelCustomerAddress;
        private System.Windows.Forms.Label labelDays;
        private System.Windows.Forms.Label labelTotalCost;
        private System.Windows.Forms.Label lblSeparator;
        private System.Windows.Forms.Button ButtonOK;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblTotalCost;
        private System.Windows.Forms.Label lblCustomerAddress;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.GroupBox groupBoxCarDetails;
        private System.Windows.Forms.Label lblFuelType;
        private System.Windows.Forms.Label lblCarType;
        private System.Windows.Forms.Label lblSeparator2;
        private System.Windows.Forms.Label lblCustomerNumberOfDays;
        private System.Windows.Forms.Label labelCustomerFuelType;
        private System.Windows.Forms.Label labelCustomerCarType;
        private System.Windows.Forms.Label labelCustomerHasLicense;
        private System.Windows.Forms.Label labelCustomerAge;
        private System.Windows.Forms.Label labelCustomerCarID;
        private System.Windows.Forms.NumericUpDown lblDays;
        private System.Windows.Forms.NumericUpDown lblAge;
        private System.Windows.Forms.Label lblHasLicense;
        private System.Windows.Forms.Label lblCarId;
        private System.Windows.Forms.Label labelCustomerMileage;
        private System.Windows.Forms.Label lblMileage;
    }
}