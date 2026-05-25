using Microsoft.Data.SqlClient;
using System.Data;

namespace TOMAKKAHSYSTEM
{
    public partial class Form1 : Form
    {
        int selectedClientID = 0;
        int selectedBookingID = 0;

        string connectionString = "Server=DESKTOP-VVOCVSQ\\SQLEXPRESS04;Database=TOMAKKAH;Trusted_Connection=True;TrustServerCertificate=True;";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetClient();
            SetBookings();
            SetClientComboBox();

            cbTriptype.Items.Add("Hajj");
            cbTriptype.Items.Add("Umra");
            cbTriptype.SelectedIndex = 0;

            cbStatus.Items.Add("Pending");
            cbStatus.Items.Add("Confirmed");
            cbStatus.Items.Add("Cancelled");
            cbStatus.SelectedIndex = 0;

            cbStatus.Enabled = false;
            btnUpdate1.Enabled = false;
        }

        private void SetClient()
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Clients", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvClient.DataSource = ds.Tables[0];
        }

        private bool ValidateClientForm()
        {
            if (txtFullName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the full name.");
                return false;
            }

            if (txtFullName.Text.Trim().Length < 3)
            {
                MessageBox.Show("Full name must be at least 3 characters.");
                return false;
            }

            if (txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a phone number.");
                return false;
            }

            if (!txtPhone.Text.Trim().All(char.IsDigit))
            {
                MessageBox.Show("Phone number must contain digits only.");
                return false;
            }

            if (txtPhone.Text.Trim().Length < 7 || txtPhone.Text.Trim().Length > 15)
            {
                MessageBox.Show("Phone number must be between 7 and 15 digits.");
                return false;
            }

            if (txtNationality.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a nationality.");
                return false;
            }

            if (txtPassport.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a passport number.");
                return false;
            }

            if (txtPassport.Text.Trim().Length < 5)
            {
                MessageBox.Show("Passport number must be at least 5 characters.");
                return false;
            }

            if (BirthDate.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("Birth date cannot be today or a future date.");
                return false;
            }

            int age = DateTime.Today.Year - BirthDate.Value.Year;
            if (BirthDate.Value.Date > DateTime.Today.AddYears(-age)) age--;
            if (age < 18)
            {
                MessageBox.Show("Client must be at least 18 years old.");
                return false;
            }

            if (age > 100)
            {
                MessageBox.Show("Please enter a valid birth date.");
                return false;
            }

            return true;
        }

        private bool ValidateBookingForm()
        {
            if (cbClient.SelectedItem == null)
            {
                MessageBox.Show("Please select a client.");
                return false;
            }

            if (cbTriptype.SelectedItem == null)
            {
                MessageBox.Show("Please select a trip type.");
                return false;
            }

            if (dtpTraveldate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Travel date cannot be in the past.");
                return false;
            }

            if (dtpReturndate.Value.Date <= dtpTraveldate.Value.Date)
            {
                MessageBox.Show("Return date must be after the travel date.");
                return false;
            }

            int tripDays = (dtpReturndate.Value.Date - dtpTraveldate.Value.Date).Days;
            if (tripDays > 90)
            {
                MessageBox.Show("Trip duration cannot exceed 90 days.");
                return false;
            }

            if (txtNotes.Text.Length > 500)
            {
                MessageBox.Show("Notes cannot exceed 500 characters.");
                return false;
            }

            return true;
        }

        private bool PassportExists(string passport, int excludeClientID = 0)
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Clients WHERE PassportNumber = @Passport AND ClientID != @ExcludeID", con);
            cmd.Parameters.AddWithValue("@Passport", passport.Trim());
            cmd.Parameters.AddWithValue("@ExcludeID", excludeClientID);
            int count = (int)cmd.ExecuteScalar();
            con.Close();
            return count > 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateClientForm()) return;

            if (PassportExists(txtPassport.Text.Trim()))
            {
                MessageBox.Show("A client with this passport number already exists.");
                return;
            }

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Clients (FullName, PhoneNumber, Nationality, PassportNumber, BirthDate) " +
                "VALUES (@FullName, @Phone, @Nationality, @Passport, @BirthDate)", con);

            cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text.Trim());
            cmd.Parameters.AddWithValue("@Passport", txtPassport.Text.Trim());
            cmd.Parameters.AddWithValue("@BirthDate", BirthDate.Value);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Client added successfully.");
            SetClient();
            SetClientComboBox();
            ClearClientForm();
        }

        private void ClearClientForm()
        {
            txtFullName.Text = "";
            txtPhone.Text = "";
            txtNationality.Text = "";
            txtPassport.Text = "";
            BirthDate.Value = DateTime.Today.AddYears(-18);
            selectedClientID = 0;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearClientForm();
        }

        private void dgvClient_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvClient.Rows[e.RowIndex];

            if (row.Cells["ClientID"].Value == null) return;

            selectedClientID = Convert.ToInt32(row.Cells["ClientID"].Value);
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["PhoneNumber"].Value.ToString();
            txtNationality.Text = row.Cells["Nationality"].Value.ToString();
            txtPassport.Text = row.Cells["PassportNumber"].Value.ToString();
            BirthDate.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedClientID == 0)
            {
                MessageBox.Show("Please select a client from the table first.");
                return;
            }

            if (!ValidateClientForm()) return;

            if (PassportExists(txtPassport.Text.Trim(), selectedClientID))
            {
                MessageBox.Show("Another client with this passport number already exists.");
                return;
            }

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Clients SET FullName = @FullName, PhoneNumber = @Phone, " +
                "Nationality = @Nationality, PassportNumber = @Passport, BirthDate = @BirthDate " +
                "WHERE ClientID = @ID", con);

            cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
            cmd.Parameters.AddWithValue("@Nationality", txtNationality.Text.Trim());
            cmd.Parameters.AddWithValue("@Passport", txtPassport.Text.Trim());
            cmd.Parameters.AddWithValue("@BirthDate", BirthDate.Value);
            cmd.Parameters.AddWithValue("@ID", selectedClientID);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Client updated successfully.");
            SetClient();
            SetClientComboBox();
            ClearClientForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedClientID == 0)
            {
                MessageBox.Show("Please select a client from the table first.");
                return;
            }

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand checkCmd = new SqlCommand(
                "SELECT COUNT(*) FROM Bookings WHERE ClientID = @ID", con);
            checkCmd.Parameters.AddWithValue("@ID", selectedClientID);
            int bookingCount = (int)checkCmd.ExecuteScalar();
            con.Close();

            if (bookingCount > 0)
            {
                MessageBox.Show($"Cannot delete this client. They have {bookingCount} booking(s) linked to them.\nDelete their bookings first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this client?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.No) return;

            con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Clients WHERE ClientID = @ID", con);

            cmd.Parameters.AddWithValue("@ID", selectedClientID);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Client deleted successfully.");
            SetClient();
            SetClientComboBox();
            ClearClientForm();
        }

        private void SetClientComboBox()
        {
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand("SELECT ClientID, FullName FROM Clients", con);
            SqlDataReader reader = cmd.ExecuteReader();

            cbClient.Items.Clear();
            while (reader.Read())
            {
                cbClient.Items.Add(new { ID = reader["ClientID"], Name = reader["FullName"].ToString() });
            }

            cbClient.DisplayMember = "Name";
            cbClient.ValueMember = "ID";

            con.Close();
        }

        private void SetBookings()
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Bookings", con);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvBookings.DataSource = ds.Tables[0];
        }

        private void btnAdd1_Click(object sender, EventArgs e)
        {
            if (!ValidateBookingForm()) return;

            dynamic selected = cbClient.SelectedItem;
            int clientID = (int)selected.ID;

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Bookings (ClientID, TripType, TravelDate, ReturnDate, Status, Notes) " +
                "VALUES (@ClientID, @TripType, @TravelDate, @ReturnDate, @Status, @Notes)", con);

            cmd.Parameters.AddWithValue("@ClientID", clientID);
            cmd.Parameters.AddWithValue("@TripType", cbTriptype.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@TravelDate", dtpTraveldate.Value);
            cmd.Parameters.AddWithValue("@ReturnDate", dtpReturndate.Value);
            cmd.Parameters.AddWithValue("@Status", cbStatus.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim());

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Booking added successfully.");
            SetBookings();
            ClearBookingForm();
        }

        private void ClearBookingForm()
        {
            cbClient.SelectedIndex = -1;
            cbTriptype.SelectedIndex = 0;
            dtpTraveldate.Value = DateTime.Today;
            dtpReturndate.Value = DateTime.Today;
            cbStatus.SelectedIndex = 0;
            txtNotes.Text = "";
            txtAdminpassword.Text = "";
            cbStatus.Enabled = false;
            btnUpdate1.Enabled = false;
            selectedBookingID = 0;
        }

        private void btnClear1_Click(object sender, EventArgs e)
        {
            ClearBookingForm();
        }

        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvBookings.Rows[e.RowIndex];

            if (row.Cells["BookingID"].Value == null) return;

            selectedBookingID = Convert.ToInt32(row.Cells["BookingID"].Value);
            cbTriptype.SelectedItem = row.Cells["TripType"].Value.ToString();
            dtpTraveldate.Value = Convert.ToDateTime(row.Cells["TravelDate"].Value);
            dtpReturndate.Value = Convert.ToDateTime(row.Cells["ReturnDate"].Value);
            cbStatus.SelectedItem = row.Cells["Status"].Value.ToString();

            if (row.Cells["Notes"].Value != DBNull.Value)
                txtNotes.Text = row.Cells["Notes"].Value.ToString();
            else
                txtNotes.Text = "";
        }

        private void btnUnlock_Click(object sender, EventArgs e)
        {
            if (txtAdminpassword.Text == "admin123")
            {
                cbStatus.Enabled = true;
                btnUpdate1.Enabled = true;
                MessageBox.Show("Access granted.");
            }
            else
            {
                MessageBox.Show("Wrong password.");
            }
        }

        private void btnUpdate1_Click(object sender, EventArgs e)
        {
            if (selectedBookingID == 0)
            {
                MessageBox.Show("Please select a booking from the table first.");
                return;
            }

            if (dtpReturndate.Value.Date <= dtpTraveldate.Value.Date)
            {
                MessageBox.Show("Return date must be after the travel date.");
                return;
            }

            int tripDays = (dtpReturndate.Value.Date - dtpTraveldate.Value.Date).Days;
            if (tripDays > 90)
            {
                MessageBox.Show("Trip duration cannot exceed 90 days.");
                return;
            }

            if (txtNotes.Text.Length > 500)
            {
                MessageBox.Show("Notes cannot exceed 500 characters.");
                return;
            }

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "UPDATE Bookings SET TripType = @TripType, TravelDate = @TravelDate, " +
                "ReturnDate = @ReturnDate, Status = @Status, Notes = @Notes " +
                "WHERE BookingID = @ID", con);

            cmd.Parameters.AddWithValue("@TripType", cbTriptype.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@TravelDate", dtpTraveldate.Value);
            cmd.Parameters.AddWithValue("@ReturnDate", dtpReturndate.Value);
            cmd.Parameters.AddWithValue("@Status", cbStatus.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Notes", txtNotes.Text.Trim());
            cmd.Parameters.AddWithValue("@ID", selectedBookingID);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Booking updated successfully.");
            SetBookings();
            ClearBookingForm();
        }

        private void btnDelete1_Click(object sender, EventArgs e)
        {
            if (selectedBookingID == 0)
            {
                MessageBox.Show("Please select a booking from the table first.");
                return;
            }

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            SqlCommand checkCmd = new SqlCommand(
                "SELECT Status FROM Bookings WHERE BookingID = @ID", con);
            checkCmd.Parameters.AddWithValue("@ID", selectedBookingID);
            string status = checkCmd.ExecuteScalar().ToString();
            con.Close();

            if (status == "Confirmed")
            {
                MessageBox.Show("Cannot delete a confirmed booking. Change the status first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this booking?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.No) return;

            con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Bookings WHERE BookingID = @ID", con);

            cmd.Parameters.AddWithValue("@ID", selectedBookingID);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Booking deleted successfully.");
            SetBookings();
            ClearBookingForm();
        }
    }
}