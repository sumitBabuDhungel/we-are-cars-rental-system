
using System;
using System.Windows.Forms;

namespace WeAreCarsRentalSystem
{
     public partial class LoginForm : Form
    {
        private TextBox TextEnterPassword;
        private Button LoginButton;
        private Label LabelUserName;
        private Label LabelEnterPassword;
        private Label label1;
        private GroupBox groupStaffDetails;
        private Button ButtonClear1;
        private Button ButtonExit1;
        private TextBox TextEnterName;

        public LoginForm()
        {
            InitializeComponent();

        }

        private void InitializeComponent()
        {
            this.TextEnterPassword = new System.Windows.Forms.TextBox();
            this.LoginButton = new System.Windows.Forms.Button();
            this.LabelUserName = new System.Windows.Forms.Label();
            this.LabelEnterPassword = new System.Windows.Forms.Label();
            this.TextEnterName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupStaffDetails = new System.Windows.Forms.GroupBox();
            this.ButtonClear1 = new System.Windows.Forms.Button();
            this.ButtonExit1 = new System.Windows.Forms.Button();
            this.groupStaffDetails.SuspendLayout();
            this.SuspendLayout();
            // 
            // TextEnterPassword
            // 
            this.TextEnterPassword.Location = new System.Drawing.Point(155, 118);
            this.TextEnterPassword.Name = "TextEnterPassword";
            this.TextEnterPassword.Size = new System.Drawing.Size(269, 27);
            this.TextEnterPassword.TabIndex = 5;
            this.TextEnterPassword.UseSystemPasswordChar = true;
            // 
            // LoginButton
            // 
            this.LoginButton.BackColor = System.Drawing.Color.White;
            this.LoginButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LoginButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LoginButton.Location = new System.Drawing.Point(455, 349);
            this.LoginButton.Name = "LoginButton";
            this.LoginButton.Size = new System.Drawing.Size(152, 25);
            this.LoginButton.TabIndex = 7;
            this.LoginButton.Text = "Login";
            this.LoginButton.UseVisualStyleBackColor = false;
            this.LoginButton.Click += new System.EventHandler(this.LoginButton_Click);
            // 
            // LabelUserName
            // 
            this.LabelUserName.AutoSize = true;
            this.LabelUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelUserName.ForeColor = System.Drawing.Color.Black;
            this.LabelUserName.Location = new System.Drawing.Point(6, 46);
            this.LabelUserName.Name = "LabelUserName";
            this.LabelUserName.Size = new System.Drawing.Size(103, 20);
            this.LabelUserName.TabIndex = 8;
            this.LabelUserName.Text = "Enter Name:";
            // 
            // LabelEnterPassword
            // 
            this.LabelEnterPassword.AutoSize = true;
            this.LabelEnterPassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelEnterPassword.ForeColor = System.Drawing.Color.Black;
            this.LabelEnterPassword.Location = new System.Drawing.Point(6, 121);
            this.LabelEnterPassword.Name = "LabelEnterPassword";
            this.LabelEnterPassword.Size = new System.Drawing.Size(133, 20);
            this.LabelEnterPassword.TabIndex = 9;
            this.LabelEnterPassword.Text = "Enter Password:";
            // 
            // TextEnterName
            // 
            this.TextEnterName.Location = new System.Drawing.Point(155, 46);
            this.TextEnterName.Name = "TextEnterName";
            this.TextEnterName.Size = new System.Drawing.Size(269, 27);
            this.TextEnterName.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(258, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 38);
            this.label1.TabIndex = 10;
            this.label1.Text = "Staff Login";
            // 
            // groupStaffDetails
            // 
            this.groupStaffDetails.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupStaffDetails.Controls.Add(this.LabelUserName);
            this.groupStaffDetails.Controls.Add(this.TextEnterPassword);
            this.groupStaffDetails.Controls.Add(this.LabelEnterPassword);
            this.groupStaffDetails.Controls.Add(this.TextEnterName);
            this.groupStaffDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupStaffDetails.Location = new System.Drawing.Point(76, 103);
            this.groupStaffDetails.Name = "groupStaffDetails";
            this.groupStaffDetails.Size = new System.Drawing.Size(531, 183);
            this.groupStaffDetails.TabIndex = 11;
            this.groupStaffDetails.TabStop = false;
            this.groupStaffDetails.Text = "Staff Details";
            // 
            // ButtonClear1
            // 
            this.ButtonClear1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonClear1.Location = new System.Drawing.Point(265, 349);
            this.ButtonClear1.Name = "ButtonClear1";
            this.ButtonClear1.Size = new System.Drawing.Size(136, 23);
            this.ButtonClear1.TabIndex = 12;
            this.ButtonClear1.Text = "Clear";
            this.ButtonClear1.UseVisualStyleBackColor = true;
            this.ButtonClear1.Click += new System.EventHandler(this.ButtonClear1_Click);
            // 
            // ButtonExit1
            // 
            this.ButtonExit1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ButtonExit1.Location = new System.Drawing.Point(40, 396);
            this.ButtonExit1.Name = "ButtonExit1";
            this.ButtonExit1.Size = new System.Drawing.Size(120, 23);
            this.ButtonExit1.TabIndex = 13;
            this.ButtonExit1.Text = "Exit";
            this.ButtonExit1.UseVisualStyleBackColor = true;
            this.ButtonExit1.Click += new System.EventHandler(this.ButtonExit1_Click);
            // 
            // LoginForm
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(693, 445);
            this.Controls.Add(this.ButtonExit1);
            this.Controls.Add(this.ButtonClear1);
            this.Controls.Add(this.groupStaffDetails);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LoginButton);
            this.Name = "LoginForm";
            this.groupStaffDetails.ResumeLayout(false);
            this.groupStaffDetails.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            // Check if input fields are empty

            if (string.IsNullOrWhiteSpace(TextEnterName.Text) || 
                string.IsNullOrWhiteSpace(TextEnterPassword.Text))
            {
                MessageBox.Show("Please enter username and password");
                return; 
            }

            //Are the credentials valid?
            
            if (TextEnterName.Text.Trim() == "sta001" &&
                TextEnterPassword.Text.Trim() == "givemethekeys123")
            { 
                MainForm mainForm = new MainForm();
                mainForm.Show();
                this.Hide();
            }


            else
            {
                MessageBox.Show("Incorrect Username or Password");
            }

            //The system also has a fixed staff authentication through credentials as specified.
            //Input validation comprises of trimming to prevent authentication failure as a result of whitespace.
        }

        private void ButtonClear1_Click(object sender, EventArgs e)
        {
            TextEnterName.Clear();
            TextEnterPassword.Clear();
        }

        private void ButtonExit1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}