namespace WeAreCarsRentalSystem
{
    partial class MainForm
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
            this.tittleMainBookingForm = new System.Windows.Forms.Label();
            this.GroupCustomerDetails = new System.Windows.Forms.GroupBox();
            this.TextCustomerAddress = new System.Windows.Forms.TextBox();
            this.TextCustomerName = new System.Windows.Forms.TextBox();
            this.RadioButtonNo = new System.Windows.Forms.RadioButton();
            this.RadioButtonYes = new System.Windows.Forms.RadioButton();
            this.LabelHasLicense = new System.Windows.Forms.Label();
            this.numericUpDownAge = new System.Windows.Forms.NumericUpDown();
            this.LabelAge = new System.Windows.Forms.Label();
            this.LabelName = new System.Windows.Forms.Label();
            this.LabelAddress = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.LabelCarID = new System.Windows.Forms.Label();
            this.LabelCarType = new System.Windows.Forms.Label();
            this.LabelMileage = new System.Windows.Forms.Label();
            this.numericUpDownMileage = new System.Windows.Forms.NumericUpDown();
            this.LabelKm = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.GroupCarDetails = new System.Windows.Forms.GroupBox();
            this.TextCarID = new System.Windows.Forms.TextBox();
            this.GroupFuelType = new System.Windows.Forms.GroupBox();
            this.RadioButtonPetrol = new System.Windows.Forms.RadioButton();
            this.RadioButtonDiesel = new System.Windows.Forms.RadioButton();
            this.GroupBreakDown = new System.Windows.Forms.GroupBox();
            this.CheckBoxBreakDown = new System.Windows.Forms.CheckBox();
            this.ComboBoxCarType = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.NumericUpDownDays = new System.Windows.Forms.NumericUpDown();
            this.LabelDays = new System.Windows.Forms.Label();
            this.LabelTotalCost = new System.Windows.Forms.Label();
            this.TextTotalCost = new System.Windows.Forms.TextBox();
            this.ButtonClear2 = new System.Windows.Forms.Button();
            this.ButtonCalculate = new System.Windows.Forms.Button();
            this.ButtonExit2 = new System.Windows.Forms.Button();
            this.ButtonBookingDetails = new System.Windows.Forms.Button();
            this.GroupCustomerDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMileage)).BeginInit();
            this.GroupCarDetails.SuspendLayout();
            this.GroupFuelType.SuspendLayout();
            this.GroupBreakDown.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownDays)).BeginInit();
            this.SuspendLayout();
            // 
            // tittleMainBookingForm
            // 
            this.tittleMainBookingForm.AutoSize = true;
            this.tittleMainBookingForm.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tittleMainBookingForm.ForeColor = System.Drawing.Color.Black;
            this.tittleMainBookingForm.Location = new System.Drawing.Point(264, 9);
            this.tittleMainBookingForm.Name = "tittleMainBookingForm";
            this.tittleMainBookingForm.Size = new System.Drawing.Size(537, 38);
            this.tittleMainBookingForm.TabIndex = 4;
            this.tittleMainBookingForm.Text = "WeAreCars - Main Booking Form ";
            this.tittleMainBookingForm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // GroupCustomerDetails
            // 
            this.GroupCustomerDetails.BackColor = System.Drawing.Color.WhiteSmoke;
            this.GroupCustomerDetails.Controls.Add(this.TextCustomerAddress);
            this.GroupCustomerDetails.Controls.Add(this.TextCustomerName);
            this.GroupCustomerDetails.Controls.Add(this.RadioButtonNo);
            this.GroupCustomerDetails.Controls.Add(this.RadioButtonYes);
            this.GroupCustomerDetails.Controls.Add(this.LabelHasLicense);
            this.GroupCustomerDetails.Controls.Add(this.numericUpDownAge);
            this.GroupCustomerDetails.Controls.Add(this.LabelAge);
            this.GroupCustomerDetails.Controls.Add(this.LabelName);
            this.GroupCustomerDetails.Controls.Add(this.LabelAddress);
            this.GroupCustomerDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupCustomerDetails.ForeColor = System.Drawing.Color.Black;
            this.GroupCustomerDetails.Location = new System.Drawing.Point(26, 50);
            this.GroupCustomerDetails.Name = "GroupCustomerDetails";
            this.GroupCustomerDetails.Size = new System.Drawing.Size(451, 249);
            this.GroupCustomerDetails.TabIndex = 12;
            this.GroupCustomerDetails.TabStop = false;
            this.GroupCustomerDetails.Text = "Customer Details";
            // 
            // TextCustomerAddress
            // 
            this.TextCustomerAddress.Location = new System.Drawing.Point(129, 104);
            this.TextCustomerAddress.Multiline = true;
            this.TextCustomerAddress.Name = "TextCustomerAddress";
            this.TextCustomerAddress.Size = new System.Drawing.Size(253, 52);
            this.TextCustomerAddress.TabIndex = 16;
            // 
            // TextCustomerName
            // 
            this.TextCustomerName.Location = new System.Drawing.Point(129, 43);
            this.TextCustomerName.Name = "TextCustomerName";
            this.TextCustomerName.Size = new System.Drawing.Size(253, 27);
            this.TextCustomerName.TabIndex = 15;
            // 
            // RadioButtonNo
            // 
            this.RadioButtonNo.AutoSize = true;
            this.RadioButtonNo.Location = new System.Drawing.Point(260, 219);
            this.RadioButtonNo.Name = "RadioButtonNo";
            this.RadioButtonNo.Size = new System.Drawing.Size(53, 24);
            this.RadioButtonNo.TabIndex = 14;
            this.RadioButtonNo.TabStop = true;
            this.RadioButtonNo.Text = "No";
            this.RadioButtonNo.UseVisualStyleBackColor = true;
            // 
            // RadioButtonYes
            // 
            this.RadioButtonYes.AutoSize = true;
            this.RadioButtonYes.Location = new System.Drawing.Point(138, 221);
            this.RadioButtonYes.Name = "RadioButtonYes";
            this.RadioButtonYes.Size = new System.Drawing.Size(61, 24);
            this.RadioButtonYes.TabIndex = 13;
            this.RadioButtonYes.TabStop = true;
            this.RadioButtonYes.Text = "Yes";
            this.RadioButtonYes.UseVisualStyleBackColor = true;
            // 
            // LabelHasLicense
            // 
            this.LabelHasLicense.AutoSize = true;
            this.LabelHasLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelHasLicense.ForeColor = System.Drawing.Color.Black;
            this.LabelHasLicense.Location = new System.Drawing.Point(6, 223);
            this.LabelHasLicense.Name = "LabelHasLicense";
            this.LabelHasLicense.Size = new System.Drawing.Size(109, 20);
            this.LabelHasLicense.TabIndex = 12;
            this.LabelHasLicense.Text = "Has License:";
            // 
            // numericUpDownAge
            // 
            this.numericUpDownAge.Location = new System.Drawing.Point(129, 179);
            this.numericUpDownAge.Name = "numericUpDownAge";
            this.numericUpDownAge.Size = new System.Drawing.Size(50, 27);
            this.numericUpDownAge.TabIndex = 11;
            this.numericUpDownAge.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownAge.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            // 
            // LabelAge
            // 
            this.LabelAge.AutoSize = true;
            this.LabelAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelAge.ForeColor = System.Drawing.Color.Black;
            this.LabelAge.Location = new System.Drawing.Point(6, 179);
            this.LabelAge.Name = "LabelAge";
            this.LabelAge.Size = new System.Drawing.Size(43, 20);
            this.LabelAge.TabIndex = 10;
            this.LabelAge.Text = "Age:";
            // 
            // LabelName
            // 
            this.LabelName.AutoSize = true;
            this.LabelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelName.ForeColor = System.Drawing.Color.Black;
            this.LabelName.Location = new System.Drawing.Point(6, 46);
            this.LabelName.Name = "LabelName";
            this.LabelName.Size = new System.Drawing.Size(58, 20);
            this.LabelName.TabIndex = 8;
            this.LabelName.Text = "Name:";
            // 
            // LabelAddress
            // 
            this.LabelAddress.AutoSize = true;
            this.LabelAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelAddress.ForeColor = System.Drawing.Color.Black;
            this.LabelAddress.Location = new System.Drawing.Point(6, 104);
            this.LabelAddress.Name = "LabelAddress";
            this.LabelAddress.Size = new System.Drawing.Size(76, 20);
            this.LabelAddress.TabIndex = 9;
            this.LabelAddress.Text = "Address:";
            // 
            // LabelCarID
            // 
            this.LabelCarID.AutoSize = true;
            this.LabelCarID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelCarID.ForeColor = System.Drawing.Color.Black;
            this.LabelCarID.Location = new System.Drawing.Point(6, 39);
            this.LabelCarID.Name = "LabelCarID";
            this.LabelCarID.Size = new System.Drawing.Size(63, 20);
            this.LabelCarID.TabIndex = 9;
            this.LabelCarID.Text = "Car ID:";
            // 
            // LabelCarType
            // 
            this.LabelCarType.AutoSize = true;
            this.LabelCarType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelCarType.ForeColor = System.Drawing.Color.Black;
            this.LabelCarType.Location = new System.Drawing.Point(6, 82);
            this.LabelCarType.Name = "LabelCarType";
            this.LabelCarType.Size = new System.Drawing.Size(82, 20);
            this.LabelCarType.TabIndex = 11;
            this.LabelCarType.Text = "Car Type:";
            // 
            // LabelMileage
            // 
            this.LabelMileage.AutoSize = true;
            this.LabelMileage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelMileage.ForeColor = System.Drawing.Color.Black;
            this.LabelMileage.Location = new System.Drawing.Point(6, 137);
            this.LabelMileage.Name = "LabelMileage";
            this.LabelMileage.Size = new System.Drawing.Size(72, 20);
            this.LabelMileage.TabIndex = 13;
            this.LabelMileage.Text = "Mileage:";
            // 
            // numericUpDownMileage
            // 
            this.numericUpDownMileage.Location = new System.Drawing.Point(125, 135);
            this.numericUpDownMileage.Maximum = new decimal(new int[] {
            500000,
            0,
            0,
            0});
            this.numericUpDownMileage.Name = "numericUpDownMileage";
            this.numericUpDownMileage.Size = new System.Drawing.Size(120, 27);
            this.numericUpDownMileage.TabIndex = 14;
            // 
            // LabelKm
            // 
            this.LabelKm.AutoSize = true;
            this.LabelKm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelKm.ForeColor = System.Drawing.Color.Black;
            this.LabelKm.Location = new System.Drawing.Point(268, 137);
            this.LabelKm.Name = "LabelKm";
            this.LabelKm.Size = new System.Drawing.Size(34, 20);
            this.LabelKm.TabIndex = 15;
            this.LabelKm.Text = "Km";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(6, 195);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 16;
            // 
            // GroupCarDetails
            // 
            this.GroupCarDetails.BackColor = System.Drawing.Color.WhiteSmoke;
            this.GroupCarDetails.Controls.Add(this.TextCarID);
            this.GroupCarDetails.Controls.Add(this.GroupFuelType);
            this.GroupCarDetails.Controls.Add(this.label1);
            this.GroupCarDetails.Controls.Add(this.GroupBreakDown);
            this.GroupCarDetails.Controls.Add(this.LabelKm);
            this.GroupCarDetails.Controls.Add(this.numericUpDownMileage);
            this.GroupCarDetails.Controls.Add(this.LabelMileage);
            this.GroupCarDetails.Controls.Add(this.ComboBoxCarType);
            this.GroupCarDetails.Controls.Add(this.LabelCarType);
            this.GroupCarDetails.Controls.Add(this.LabelCarID);
            this.GroupCarDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupCarDetails.ForeColor = System.Drawing.Color.Black;
            this.GroupCarDetails.Location = new System.Drawing.Point(523, 59);
            this.GroupCarDetails.Name = "GroupCarDetails";
            this.GroupCarDetails.Size = new System.Drawing.Size(519, 318);
            this.GroupCarDetails.TabIndex = 13;
            this.GroupCarDetails.TabStop = false;
            this.GroupCarDetails.Text = "Car Details";
            // 
            // TextCarID
            // 
            this.TextCarID.Location = new System.Drawing.Point(125, 39);
            this.TextCarID.Name = "TextCarID";
            this.TextCarID.Size = new System.Drawing.Size(256, 27);
            this.TextCarID.TabIndex = 17;
            // 
            // GroupFuelType
            // 
            this.GroupFuelType.BackColor = System.Drawing.Color.WhiteSmoke;
            this.GroupFuelType.Controls.Add(this.RadioButtonPetrol);
            this.GroupFuelType.Controls.Add(this.RadioButtonDiesel);
            this.GroupFuelType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupFuelType.ForeColor = System.Drawing.Color.Black;
            this.GroupFuelType.Location = new System.Drawing.Point(12, 252);
            this.GroupFuelType.Name = "GroupFuelType";
            this.GroupFuelType.Size = new System.Drawing.Size(440, 59);
            this.GroupFuelType.TabIndex = 16;
            this.GroupFuelType.TabStop = false;
            this.GroupFuelType.Text = "Fuel Type";
            // 
            // RadioButtonPetrol
            // 
            this.RadioButtonPetrol.AutoSize = true;
            this.RadioButtonPetrol.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadioButtonPetrol.ForeColor = System.Drawing.Color.Black;
            this.RadioButtonPetrol.Location = new System.Drawing.Point(35, 26);
            this.RadioButtonPetrol.Name = "RadioButtonPetrol";
            this.RadioButtonPetrol.Size = new System.Drawing.Size(74, 24);
            this.RadioButtonPetrol.TabIndex = 20;
            this.RadioButtonPetrol.TabStop = true;
            this.RadioButtonPetrol.Text = "Petrol";
            this.RadioButtonPetrol.UseVisualStyleBackColor = true;
            // 
            // RadioButtonDiesel
            // 
            this.RadioButtonDiesel.AutoSize = true;
            this.RadioButtonDiesel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RadioButtonDiesel.Location = new System.Drawing.Point(167, 27);
            this.RadioButtonDiesel.Name = "RadioButtonDiesel";
            this.RadioButtonDiesel.Size = new System.Drawing.Size(78, 24);
            this.RadioButtonDiesel.TabIndex = 15;
            this.RadioButtonDiesel.TabStop = true;
            this.RadioButtonDiesel.Text = "Diesel";
            this.RadioButtonDiesel.UseVisualStyleBackColor = true;
            // 
            // GroupBreakDown
            // 
            this.GroupBreakDown.BackColor = System.Drawing.Color.WhiteSmoke;
            this.GroupBreakDown.Controls.Add(this.CheckBoxBreakDown);
            this.GroupBreakDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBreakDown.ForeColor = System.Drawing.Color.Black;
            this.GroupBreakDown.Location = new System.Drawing.Point(12, 176);
            this.GroupBreakDown.Name = "GroupBreakDown";
            this.GroupBreakDown.Size = new System.Drawing.Size(440, 59);
            this.GroupBreakDown.TabIndex = 14;
            this.GroupBreakDown.TabStop = false;
            this.GroupBreakDown.Text = "Breakdown";
            // 
            // CheckBoxBreakDown
            // 
            this.CheckBoxBreakDown.AutoSize = true;
            this.CheckBoxBreakDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CheckBoxBreakDown.Location = new System.Drawing.Point(17, 26);
            this.CheckBoxBreakDown.Name = "CheckBoxBreakDown";
            this.CheckBoxBreakDown.Size = new System.Drawing.Size(318, 24);
            this.CheckBoxBreakDown.TabIndex = 0;
            this.CheckBoxBreakDown.Text = "15% extra charge for breakdown cover";
            this.CheckBoxBreakDown.UseVisualStyleBackColor = true;
            // 
            // ComboBoxCarType
            // 
            this.ComboBoxCarType.FormattingEnabled = true;
            this.ComboBoxCarType.Items.AddRange(new object[] {
            "Sedan",
            "SUV",
            "hatchback"});
            this.ComboBoxCarType.Location = new System.Drawing.Point(125, 82);
            this.ComboBoxCarType.Name = "ComboBoxCarType";
            this.ComboBoxCarType.Size = new System.Drawing.Size(256, 28);
            this.ComboBoxCarType.TabIndex = 12;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.NumericUpDownDays);
            this.groupBox1.Controls.Add(this.LabelDays);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(26, 305);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(451, 72);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Booking Details";
            // 
            // NumericUpDownDays
            // 
            this.NumericUpDownDays.Location = new System.Drawing.Point(154, 34);
            this.NumericUpDownDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.NumericUpDownDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumericUpDownDays.Name = "NumericUpDownDays";
            this.NumericUpDownDays.Size = new System.Drawing.Size(120, 27);
            this.NumericUpDownDays.TabIndex = 15;
            this.NumericUpDownDays.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // LabelDays
            // 
            this.LabelDays.AutoSize = true;
            this.LabelDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelDays.ForeColor = System.Drawing.Color.Black;
            this.LabelDays.Location = new System.Drawing.Point(6, 36);
            this.LabelDays.Name = "LabelDays";
            this.LabelDays.Size = new System.Drawing.Size(136, 20);
            this.LabelDays.TabIndex = 14;
            this.LabelDays.Text = "Number of Days:";
            // 
            // LabelTotalCost
            // 
            this.LabelTotalCost.AutoSize = true;
            this.LabelTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelTotalCost.ForeColor = System.Drawing.Color.Black;
            this.LabelTotalCost.Location = new System.Drawing.Point(22, 415);
            this.LabelTotalCost.Name = "LabelTotalCost";
            this.LabelTotalCost.Size = new System.Drawing.Size(119, 25);
            this.LabelTotalCost.TabIndex = 16;
            this.LabelTotalCost.Text = "Total Cost:";
            // 
            // TextTotalCost
            // 
            this.TextTotalCost.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TextTotalCost.Location = new System.Drawing.Point(155, 408);
            this.TextTotalCost.Multiline = true;
            this.TextTotalCost.Name = "TextTotalCost";
            this.TextTotalCost.Size = new System.Drawing.Size(130, 32);
            this.TextTotalCost.TabIndex = 17;
            this.TextTotalCost.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // ButtonClear2
            // 
            this.ButtonClear2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonClear2.ForeColor = System.Drawing.Color.Black;
            this.ButtonClear2.Location = new System.Drawing.Point(203, 481);
            this.ButtonClear2.Name = "ButtonClear2";
            this.ButtonClear2.Size = new System.Drawing.Size(136, 33);
            this.ButtonClear2.TabIndex = 18;
            this.ButtonClear2.Text = "Clear";
            this.ButtonClear2.UseVisualStyleBackColor = true;
            this.ButtonClear2.Click += new System.EventHandler(this.ButtonClear2_Click);
            // 
            // ButtonCalculate
            // 
            this.ButtonCalculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonCalculate.ForeColor = System.Drawing.Color.Black;
            this.ButtonCalculate.Location = new System.Drawing.Point(715, 481);
            this.ButtonCalculate.Name = "ButtonCalculate";
            this.ButtonCalculate.Size = new System.Drawing.Size(136, 33);
            this.ButtonCalculate.TabIndex = 18;
            this.ButtonCalculate.Text = "Calculate";
            this.ButtonCalculate.UseVisualStyleBackColor = true;
            this.ButtonCalculate.Click += new System.EventHandler(this.ButtonCalculate_Click);
            // 
            // ButtonExit2
            // 
            this.ButtonExit2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonExit2.ForeColor = System.Drawing.Color.Black;
            this.ButtonExit2.Location = new System.Drawing.Point(21, 481);
            this.ButtonExit2.Name = "ButtonExit2";
            this.ButtonExit2.Size = new System.Drawing.Size(120, 33);
            this.ButtonExit2.TabIndex = 19;
            this.ButtonExit2.Text = "Exit";
            this.ButtonExit2.UseVisualStyleBackColor = true;
            this.ButtonExit2.Click += new System.EventHandler(this.ButtonExit2_Click);
            // 
            // ButtonBookingDetails
            // 
            this.ButtonBookingDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonBookingDetails.ForeColor = System.Drawing.Color.Black;
            this.ButtonBookingDetails.Location = new System.Drawing.Point(903, 481);
            this.ButtonBookingDetails.Name = "ButtonBookingDetails";
            this.ButtonBookingDetails.Size = new System.Drawing.Size(127, 33);
            this.ButtonBookingDetails.TabIndex = 20;
            this.ButtonBookingDetails.Text = "Booking details";
            this.ButtonBookingDetails.UseVisualStyleBackColor = true;
            this.ButtonBookingDetails.Click += new System.EventHandler(this.ButtonBookingDetails_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1067, 533);
            this.Controls.Add(this.ButtonBookingDetails);
            this.Controls.Add(this.ButtonExit2);
            this.Controls.Add(this.ButtonCalculate);
            this.Controls.Add(this.ButtonClear2);
            this.Controls.Add(this.TextTotalCost);
            this.Controls.Add(this.LabelTotalCost);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.GroupCarDetails);
            this.Controls.Add(this.GroupCustomerDetails);
            this.Controls.Add(this.tittleMainBookingForm);
            this.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ForeColor = System.Drawing.Color.ForestGreen;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.GroupCustomerDetails.ResumeLayout(false);
            this.GroupCustomerDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMileage)).EndInit();
            this.GroupCarDetails.ResumeLayout(false);
            this.GroupCarDetails.PerformLayout();
            this.GroupFuelType.ResumeLayout(false);
            this.GroupFuelType.PerformLayout();
            this.GroupBreakDown.ResumeLayout(false);
            this.GroupBreakDown.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumericUpDownDays)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label tittleMainBookingForm;
        private System.Windows.Forms.GroupBox GroupCustomerDetails;
        private System.Windows.Forms.Label LabelName;
        private System.Windows.Forms.Label LabelAddress;
        private System.Windows.Forms.Label LabelAge;
        private System.Windows.Forms.RadioButton RadioButtonNo;
        private System.Windows.Forms.RadioButton RadioButtonYes;
        private System.Windows.Forms.Label LabelHasLicense;
        private System.Windows.Forms.NumericUpDown numericUpDownAge;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Label LabelCarID;
        private System.Windows.Forms.Label LabelCarType;
        private System.Windows.Forms.Label LabelMileage;
        private System.Windows.Forms.NumericUpDown numericUpDownMileage;
        private System.Windows.Forms.Label LabelKm;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GroupCarDetails;
        private System.Windows.Forms.GroupBox GroupBreakDown;
        private System.Windows.Forms.CheckBox CheckBoxBreakDown;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox GroupFuelType;
        private System.Windows.Forms.RadioButton RadioButtonDiesel;
        private System.Windows.Forms.NumericUpDown NumericUpDownDays;
        private System.Windows.Forms.Label LabelDays;
        private System.Windows.Forms.Label LabelTotalCost;
        private System.Windows.Forms.TextBox TextTotalCost;
        private System.Windows.Forms.Button ButtonClear2;
        private System.Windows.Forms.Button ButtonCalculate;
        private System.Windows.Forms.Button ButtonExit2;
        private System.Windows.Forms.TextBox TextCustomerAddress;
        private System.Windows.Forms.TextBox TextCustomerName;
        private System.Windows.Forms.TextBox TextCarID;
        private System.Windows.Forms.ComboBox ComboBoxCarType;
        private System.Windows.Forms.RadioButton RadioButtonPetrol;
        private System.Windows.Forms.Button ButtonBookingDetails;
    }
}