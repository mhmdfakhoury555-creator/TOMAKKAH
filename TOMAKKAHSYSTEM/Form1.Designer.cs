namespace TOMAKKAHSYSTEM
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabclient = new TabPage();
            dgvClient = new DataGridView();
            btnClear = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            BirthDate = new DateTimePicker();
            txtPassport = new TextBox();
            txtNationality = new TextBox();
            txtPhone = new TextBox();
            txtFullName = new TextBox();
            labelbirthdate = new Label();
            labelpassportnumber = new Label();
            labelnationality = new Label();
            labelphonenumber = new Label();
            labelFullName = new Label();
            tabbookings = new TabPage();
            dgvBookings = new DataGridView();
            btnClear1 = new Button();
            btnDelete1 = new Button();
            btnUpdate1 = new Button();
            btnAdd1 = new Button();
            btnUnlock = new Button();
            txtAdminpassword = new TextBox();
            labelAdminpassword = new Label();
            txtNotes = new TextBox();
            labelNotes = new Label();
            cbStatus = new ComboBox();
            labelStatus = new Label();
            dtpReturndate = new DateTimePicker();
            labelReturndate = new Label();
            dtpTraveldate = new DateTimePicker();
            labelTraveldate = new Label();
            cbTriptype = new ComboBox();
            labelTriptype = new Label();
            cbClient = new ComboBox();
            labelClient = new Label();
            tabControl1.SuspendLayout();
            tabclient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClient).BeginInit();
            tabbookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabclient);
            tabControl1.Controls.Add(tabbookings);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(719, 513);
            tabControl1.TabIndex = 0;
            // 
            // tabclient
            // 
            tabclient.Controls.Add(dgvClient);
            tabclient.Controls.Add(btnClear);
            tabclient.Controls.Add(btnDelete);
            tabclient.Controls.Add(btnUpdate);
            tabclient.Controls.Add(btnAdd);
            tabclient.Controls.Add(BirthDate);
            tabclient.Controls.Add(txtPassport);
            tabclient.Controls.Add(txtNationality);
            tabclient.Controls.Add(txtPhone);
            tabclient.Controls.Add(txtFullName);
            tabclient.Controls.Add(labelbirthdate);
            tabclient.Controls.Add(labelpassportnumber);
            tabclient.Controls.Add(labelnationality);
            tabclient.Controls.Add(labelphonenumber);
            tabclient.Controls.Add(labelFullName);
            tabclient.Location = new Point(4, 29);
            tabclient.Name = "tabclient";
            tabclient.Padding = new Padding(3);
            tabclient.Size = new Size(711, 480);
            tabclient.TabIndex = 0;
            tabclient.Text = "Client";
            tabclient.UseVisualStyleBackColor = true;
            // 
            // dgvClient
            // 
            dgvClient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClient.Location = new Point(304, 247);
            dgvClient.Name = "dgvClient";
            dgvClient.RowHeadersWidth = 51;
            dgvClient.Size = new Size(401, 227);
            dgvClient.TabIndex = 14;
            dgvClient.CellContentClick += dgvClient_CellContentClick;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.Location = new Point(46, 298);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 13;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.Location = new Point(175, 298);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.Location = new Point(175, 247);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 11;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.Location = new Point(46, 247);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // BirthDate
            // 
            BirthDate.Location = new Point(184, 197);
            BirthDate.Name = "BirthDate";
            BirthDate.Size = new Size(250, 27);
            BirthDate.TabIndex = 9;
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(184, 148);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(250, 27);
            txtPassport.TabIndex = 8;
            // 
            // txtNationality
            // 
            txtNationality.Location = new Point(184, 105);
            txtNationality.Name = "txtNationality";
            txtNationality.Size = new Size(250, 27);
            txtNationality.TabIndex = 7;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(184, 63);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(250, 27);
            txtPhone.TabIndex = 6;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(184, 21);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(250, 27);
            txtFullName.TabIndex = 5;
            // 
            // labelbirthdate
            // 
            labelbirthdate.AutoSize = true;
            labelbirthdate.Location = new Point(32, 197);
            labelbirthdate.Name = "labelbirthdate";
            labelbirthdate.Size = new Size(76, 20);
            labelbirthdate.TabIndex = 4;
            labelbirthdate.Text = "Birth Date";
            // 
            // labelpassportnumber
            // 
            labelpassportnumber.AutoSize = true;
            labelpassportnumber.Location = new Point(32, 151);
            labelpassportnumber.Name = "labelpassportnumber";
            labelpassportnumber.Size = new Size(122, 20);
            labelpassportnumber.TabIndex = 3;
            labelpassportnumber.Text = "Passport Number";
            // 
            // labelnationality
            // 
            labelnationality.AutoSize = true;
            labelnationality.Location = new Point(32, 105);
            labelnationality.Name = "labelnationality";
            labelnationality.Size = new Size(82, 20);
            labelnationality.TabIndex = 2;
            labelnationality.Text = "Nationality";
            // 
            // labelphonenumber
            // 
            labelphonenumber.AutoSize = true;
            labelphonenumber.Location = new Point(32, 66);
            labelphonenumber.Name = "labelphonenumber";
            labelphonenumber.Size = new Size(108, 20);
            labelphonenumber.TabIndex = 1;
            labelphonenumber.Text = "Phone Number";
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Location = new Point(32, 21);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(76, 20);
            labelFullName.TabIndex = 0;
            labelFullName.Text = "Full Name";
            // 
            // tabbookings
            // 
            tabbookings.Controls.Add(dgvBookings);
            tabbookings.Controls.Add(btnClear1);
            tabbookings.Controls.Add(btnDelete1);
            tabbookings.Controls.Add(btnUpdate1);
            tabbookings.Controls.Add(btnAdd1);
            tabbookings.Controls.Add(btnUnlock);
            tabbookings.Controls.Add(txtAdminpassword);
            tabbookings.Controls.Add(labelAdminpassword);
            tabbookings.Controls.Add(txtNotes);
            tabbookings.Controls.Add(labelNotes);
            tabbookings.Controls.Add(cbStatus);
            tabbookings.Controls.Add(labelStatus);
            tabbookings.Controls.Add(dtpReturndate);
            tabbookings.Controls.Add(labelReturndate);
            tabbookings.Controls.Add(dtpTraveldate);
            tabbookings.Controls.Add(labelTraveldate);
            tabbookings.Controls.Add(cbTriptype);
            tabbookings.Controls.Add(labelTriptype);
            tabbookings.Controls.Add(cbClient);
            tabbookings.Controls.Add(labelClient);
            tabbookings.Location = new Point(4, 29);
            tabbookings.Name = "tabbookings";
            tabbookings.Padding = new Padding(3);
            tabbookings.Size = new Size(711, 480);
            tabbookings.TabIndex = 1;
            tabbookings.Text = "bookings";
            tabbookings.UseVisualStyleBackColor = true;
            // 
            // dgvBookings
            // 
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBookings.Location = new Point(302, 236);
            dgvBookings.Name = "dgvBookings";
            dgvBookings.RowHeadersWidth = 51;
            dgvBookings.Size = new Size(403, 238);
            dgvBookings.TabIndex = 19;
            dgvBookings.CellContentClick += dgvBookings_CellContentClick;
            // 
            // btnClear1
            // 
            btnClear1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear1.Location = new Point(24, 291);
            btnClear1.Name = "btnClear1";
            btnClear1.Size = new Size(94, 29);
            btnClear1.TabIndex = 18;
            btnClear1.Text = "CLEAR";
            btnClear1.UseVisualStyleBackColor = true;
            btnClear1.Click += btnClear1_Click;
            // 
            // btnDelete1
            // 
            btnDelete1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete1.Location = new Point(24, 341);
            btnDelete1.Name = "btnDelete1";
            btnDelete1.Size = new Size(94, 29);
            btnDelete1.TabIndex = 17;
            btnDelete1.Text = "DELETE";
            btnDelete1.UseVisualStyleBackColor = true;
            btnDelete1.Click += btnDelete1_Click;
            // 
            // btnUpdate1
            // 
            btnUpdate1.Enabled = false;
            btnUpdate1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate1.Location = new Point(150, 291);
            btnUpdate1.Name = "btnUpdate1";
            btnUpdate1.Size = new Size(94, 29);
            btnUpdate1.TabIndex = 16;
            btnUpdate1.Text = "UPDATE";
            btnUpdate1.UseVisualStyleBackColor = true;
            btnUpdate1.Click += btnUpdate1_Click;
            // 
            // btnAdd1
            // 
            btnAdd1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd1.Location = new Point(150, 236);
            btnAdd1.Name = "btnAdd1";
            btnAdd1.Size = new Size(94, 29);
            btnAdd1.TabIndex = 15;
            btnAdd1.Text = "ADD";
            btnAdd1.UseVisualStyleBackColor = true;
            btnAdd1.Click += btnAdd1_Click;
            // 
            // btnUnlock
            // 
            btnUnlock.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUnlock.Location = new Point(24, 236);
            btnUnlock.Name = "btnUnlock";
            btnUnlock.Size = new Size(94, 29);
            btnUnlock.TabIndex = 14;
            btnUnlock.Text = "Unlock";
            btnUnlock.UseVisualStyleBackColor = true;
            btnUnlock.Click += btnUnlock_Click;
            // 
            // txtAdminpassword
            // 
            txtAdminpassword.Location = new Point(409, 107);
            txtAdminpassword.Name = "txtAdminpassword";
            txtAdminpassword.PasswordChar = '*';
            txtAdminpassword.Size = new Size(204, 27);
            txtAdminpassword.TabIndex = 13;
            // 
            // labelAdminpassword
            // 
            labelAdminpassword.AutoSize = true;
            labelAdminpassword.Location = new Point(269, 116);
            labelAdminpassword.Name = "labelAdminpassword";
            labelAdminpassword.Size = new Size(118, 20);
            labelAdminpassword.TabIndex = 12;
            labelAdminpassword.Text = "Admin Password";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(93, 156);
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(151, 27);
            txtNotes.TabIndex = 11;
            // 
            // labelNotes
            // 
            labelNotes.AutoSize = true;
            labelNotes.Location = new Point(7, 161);
            labelNotes.Name = "labelNotes";
            labelNotes.Size = new Size(48, 20);
            labelNotes.TabIndex = 10;
            labelNotes.Text = "Notes";
            // 
            // cbStatus
            // 
            cbStatus.Enabled = false;
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(93, 108);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(151, 28);
            cbStatus.TabIndex = 9;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Location = new Point(6, 114);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(49, 20);
            labelStatus.TabIndex = 8;
            labelStatus.Text = "Status";
            // 
            // dtpReturndate
            // 
            dtpReturndate.Location = new Point(363, 62);
            dtpReturndate.Name = "dtpReturndate";
            dtpReturndate.Size = new Size(250, 27);
            dtpReturndate.TabIndex = 7;
            // 
            // labelReturndate
            // 
            labelReturndate.AutoSize = true;
            labelReturndate.Location = new Point(269, 69);
            labelReturndate.Name = "labelReturndate";
            labelReturndate.Size = new Size(88, 20);
            labelReturndate.TabIndex = 6;
            labelReturndate.Text = "Return Date";
            // 
            // dtpTraveldate
            // 
            dtpTraveldate.Location = new Point(365, 15);
            dtpTraveldate.Name = "dtpTraveldate";
            dtpTraveldate.Size = new Size(250, 27);
            dtpTraveldate.TabIndex = 5;
            // 
            // labelTraveldate
            // 
            labelTraveldate.AutoSize = true;
            labelTraveldate.Location = new Point(269, 20);
            labelTraveldate.Name = "labelTraveldate";
            labelTraveldate.Size = new Size(84, 20);
            labelTraveldate.TabIndex = 4;
            labelTraveldate.Text = "Travel Date";
            // 
            // cbTriptype
            // 
            cbTriptype.FormattingEnabled = true;
            cbTriptype.Location = new Point(93, 60);
            cbTriptype.Name = "cbTriptype";
            cbTriptype.Size = new Size(151, 28);
            cbTriptype.TabIndex = 3;
            // 
            // labelTriptype
            // 
            labelTriptype.AutoSize = true;
            labelTriptype.Location = new Point(6, 67);
            labelTriptype.Name = "labelTriptype";
            labelTriptype.Size = new Size(69, 20);
            labelTriptype.TabIndex = 2;
            labelTriptype.Text = "Trip Type";
            // 
            // cbClient
            // 
            cbClient.FormattingEnabled = true;
            cbClient.Location = new Point(93, 12);
            cbClient.Name = "cbClient";
            cbClient.Size = new Size(151, 28);
            cbClient.TabIndex = 1;
            // 
            // labelClient
            // 
            labelClient.AutoSize = true;
            labelClient.Location = new Point(8, 20);
            labelClient.Name = "labelClient";
            labelClient.Size = new Size(47, 20);
            labelClient.TabIndex = 0;
            labelClient.Text = "Client";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(743, 537);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "TOMAKKAH Managment System";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabclient.ResumeLayout(false);
            tabclient.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClient).EndInit();
            tabbookings.ResumeLayout(false);
            tabbookings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabclient;
        private Label labelnationality;
        private Label labelphonenumber;
        private Label labelFullName;
        private DateTimePicker BirthDate;
        private TextBox txtPassport;
        private TextBox txtNationality;
        private TextBox txtPhone;
        private TextBox txtFullName;
        private Label labelbirthdate;
        private Label labelpassportnumber;
        private Button btnClear;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dgvClient;
        private TabPage tabbookings;
        private TextBox txtAdminpassword;
        private Label labelAdminpassword;
        private TextBox txtNotes;
        private Label labelNotes;
        private ComboBox cbStatus;
        private Label labelStatus;
        private DateTimePicker dtpReturndate;
        private Label labelReturndate;
        private DateTimePicker dtpTraveldate;
        private Label labelTraveldate;
        private ComboBox cbTriptype;
        private Label labelTriptype;
        private ComboBox cbClient;
        private Label labelClient;
        private Button btnClear1;
        private Button btnDelete1;
        private Button btnUpdate1;
        private Button btnAdd1;
        private Button btnUnlock;
        private DataGridView dgvBookings;
    }
}
