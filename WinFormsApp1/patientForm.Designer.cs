namespace WinFormsApp1
{
    partial class patientForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(patientForm));
            studentMainTab = new TabControl();
            homePageStd = new TabPage();
            cnicBoxPatient = new TextBox();
            statusBoxPatient = new TextBox();
            salaryLbl = new Label();
            addressBoxPatient = new TextBox();
            label3 = new Label();
            label6 = new Label();
            ContactBoxPatient = new TextBox();
            label7 = new Label();
            usernameBoxPatient = new TextBox();
            label8 = new Label();
            NameBoxPatient = new TextBox();
            name = new Label();
            bookAppointment = new TabPage();
            doctorsBox = new ComboBox();
            label2 = new Label();
            bookBtn = new Button();
            label4 = new Label();
            dateBoxBook = new DateTimePicker();
            viewPastAppointments = new TabPage();
            pastAppointmentGrid = new DataGridView();
            customerSupport = new TabPage();
            label5 = new Label();
            queryBox = new TextBox();
            submitBtn = new Button();
            trackAppointment = new TabPage();
            trackAppointmentGrid = new DataGridView();
            logoutLBl = new Label();
            logOutImage = new PictureBox();
            studentMainTab.SuspendLayout();
            homePageStd.SuspendLayout();
            bookAppointment.SuspendLayout();
            viewPastAppointments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pastAppointmentGrid).BeginInit();
            customerSupport.SuspendLayout();
            trackAppointment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackAppointmentGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logOutImage).BeginInit();
            SuspendLayout();
            // 
            // studentMainTab
            // 
            studentMainTab.Controls.Add(homePageStd);
            studentMainTab.Controls.Add(bookAppointment);
            studentMainTab.Controls.Add(viewPastAppointments);
            studentMainTab.Controls.Add(customerSupport);
            studentMainTab.Controls.Add(trackAppointment);
            studentMainTab.Location = new Point(50, 148);
            studentMainTab.Name = "studentMainTab";
            studentMainTab.SelectedIndex = 0;
            studentMainTab.Size = new Size(704, 357);
            studentMainTab.TabIndex = 1;
            // 
            // homePageStd
            // 
            homePageStd.BackColor = Color.DimGray;
            homePageStd.Controls.Add(cnicBoxPatient);
            homePageStd.Controls.Add(statusBoxPatient);
            homePageStd.Controls.Add(salaryLbl);
            homePageStd.Controls.Add(addressBoxPatient);
            homePageStd.Controls.Add(label3);
            homePageStd.Controls.Add(label6);
            homePageStd.Controls.Add(ContactBoxPatient);
            homePageStd.Controls.Add(label7);
            homePageStd.Controls.Add(usernameBoxPatient);
            homePageStd.Controls.Add(label8);
            homePageStd.Controls.Add(NameBoxPatient);
            homePageStd.Controls.Add(name);
            homePageStd.Location = new Point(4, 24);
            homePageStd.Name = "homePageStd";
            homePageStd.Size = new Size(696, 329);
            homePageStd.TabIndex = 5;
            homePageStd.Text = "Home Page";
            // 
            // cnicBoxPatient
            // 
            cnicBoxPatient.BackColor = SystemColors.Window;
            cnicBoxPatient.BorderStyle = BorderStyle.None;
            cnicBoxPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cnicBoxPatient.Location = new Point(471, 99);
            cnicBoxPatient.Name = "cnicBoxPatient";
            cnicBoxPatient.ReadOnly = true;
            cnicBoxPatient.Size = new Size(132, 18);
            cnicBoxPatient.TabIndex = 96;
            // 
            // statusBoxPatient
            // 
            statusBoxPatient.BackColor = SystemColors.Window;
            statusBoxPatient.BorderStyle = BorderStyle.None;
            statusBoxPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            statusBoxPatient.Location = new Point(471, 138);
            statusBoxPatient.Name = "statusBoxPatient";
            statusBoxPatient.ReadOnly = true;
            statusBoxPatient.Size = new Size(132, 18);
            statusBoxPatient.TabIndex = 95;
            // 
            // salaryLbl
            // 
            salaryLbl.AutoSize = true;
            salaryLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            salaryLbl.Location = new Point(367, 138);
            salaryLbl.Name = "salaryLbl";
            salaryLbl.Size = new Size(98, 17);
            salaryLbl.TabIndex = 94;
            salaryLbl.Text = "Patient Status:";
            // 
            // addressBoxPatient
            // 
            addressBoxPatient.BackColor = SystemColors.Window;
            addressBoxPatient.BorderStyle = BorderStyle.None;
            addressBoxPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            addressBoxPatient.Location = new Point(199, 139);
            addressBoxPatient.Multiline = true;
            addressBoxPatient.Name = "addressBoxPatient";
            addressBoxPatient.ReadOnly = true;
            addressBoxPatient.Size = new Size(132, 44);
            addressBoxPatient.TabIndex = 93;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(105, 139);
            label3.Name = "label3";
            label3.Size = new Size(61, 17);
            label3.TabIndex = 92;
            label3.Text = "Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(367, 99);
            label6.Name = "label6";
            label6.Size = new Size(42, 17);
            label6.TabIndex = 88;
            label6.Text = "CNIC:";
            // 
            // ContactBoxPatient
            // 
            ContactBoxPatient.BackColor = SystemColors.Window;
            ContactBoxPatient.BorderStyle = BorderStyle.None;
            ContactBoxPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            ContactBoxPatient.Location = new Point(199, 101);
            ContactBoxPatient.Name = "ContactBoxPatient";
            ContactBoxPatient.ReadOnly = true;
            ContactBoxPatient.Size = new Size(132, 18);
            ContactBoxPatient.TabIndex = 87;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(105, 99);
            label7.Name = "label7";
            label7.Size = new Size(81, 17);
            label7.TabIndex = 86;
            label7.Text = "Contact No:";
            // 
            // usernameBoxPatient
            // 
            usernameBoxPatient.BackColor = SystemColors.Window;
            usernameBoxPatient.BorderStyle = BorderStyle.None;
            usernameBoxPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            usernameBoxPatient.Location = new Point(471, 61);
            usernameBoxPatient.Name = "usernameBoxPatient";
            usernameBoxPatient.ReadOnly = true;
            usernameBoxPatient.Size = new Size(132, 18);
            usernameBoxPatient.TabIndex = 85;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(367, 61);
            label8.Name = "label8";
            label8.Size = new Size(73, 17);
            label8.TabIndex = 84;
            label8.Text = "Username:";
            // 
            // NameBoxPatient
            // 
            NameBoxPatient.BackColor = SystemColors.Window;
            NameBoxPatient.BorderStyle = BorderStyle.None;
            NameBoxPatient.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            NameBoxPatient.Location = new Point(199, 61);
            NameBoxPatient.Name = "NameBoxPatient";
            NameBoxPatient.ReadOnly = true;
            NameBoxPatient.Size = new Size(132, 18);
            NameBoxPatient.TabIndex = 83;
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            name.Location = new Point(105, 59);
            name.Name = "name";
            name.Size = new Size(48, 17);
            name.TabIndex = 82;
            name.Text = "Name:";
            // 
            // bookAppointment
            // 
            bookAppointment.BackColor = Color.DimGray;
            bookAppointment.Controls.Add(doctorsBox);
            bookAppointment.Controls.Add(label2);
            bookAppointment.Controls.Add(bookBtn);
            bookAppointment.Controls.Add(label4);
            bookAppointment.Controls.Add(dateBoxBook);
            bookAppointment.Location = new Point(4, 24);
            bookAppointment.Name = "bookAppointment";
            bookAppointment.Size = new Size(696, 329);
            bookAppointment.TabIndex = 4;
            bookAppointment.Text = "Book Appointment";
            bookAppointment.Enter += bookAppointment_Enter;
            // 
            // doctorsBox
            // 
            doctorsBox.FormattingEnabled = true;
            doctorsBox.Location = new Point(281, 74);
            doctorsBox.Name = "doctorsBox";
            doctorsBox.Size = new Size(143, 23);
            doctorsBox.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(229, 77);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 8;
            label2.Text = "Doctor:";
            // 
            // bookBtn
            // 
            bookBtn.ForeColor = Color.Black;
            bookBtn.Location = new Point(251, 199);
            bookBtn.Name = "bookBtn";
            bookBtn.Size = new Size(231, 57);
            bookBtn.TabIndex = 7;
            bookBtn.Text = "Book";
            bookBtn.UseVisualStyleBackColor = true;
            bookBtn.Click += bookBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(206, 133);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 6;
            label4.Text = "Date:";
            // 
            // dateBoxBook
            // 
            dateBoxBook.Location = new Point(260, 127);
            dateBoxBook.Name = "dateBoxBook";
            dateBoxBook.Size = new Size(207, 23);
            dateBoxBook.TabIndex = 5;
            // 
            // viewPastAppointments
            // 
            viewPastAppointments.BackColor = Color.DimGray;
            viewPastAppointments.Controls.Add(pastAppointmentGrid);
            viewPastAppointments.ForeColor = Color.DimGray;
            viewPastAppointments.Location = new Point(4, 24);
            viewPastAppointments.Name = "viewPastAppointments";
            viewPastAppointments.Padding = new Padding(10);
            viewPastAppointments.Size = new Size(696, 329);
            viewPastAppointments.TabIndex = 2;
            viewPastAppointments.Text = "Past Appointments";
            viewPastAppointments.Enter += viewPastAppointments_Enter;
            // 
            // pastAppointmentGrid
            // 
            pastAppointmentGrid.AllowUserToAddRows = false;
            pastAppointmentGrid.AllowUserToDeleteRows = false;
            pastAppointmentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            pastAppointmentGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            pastAppointmentGrid.Location = new Point(47, 78);
            pastAppointmentGrid.Name = "pastAppointmentGrid";
            pastAppointmentGrid.ReadOnly = true;
            pastAppointmentGrid.RowTemplate.Height = 25;
            pastAppointmentGrid.Size = new Size(607, 192);
            pastAppointmentGrid.TabIndex = 8;
            // 
            // customerSupport
            // 
            customerSupport.BackColor = Color.DimGray;
            customerSupport.Controls.Add(label5);
            customerSupport.Controls.Add(queryBox);
            customerSupport.Controls.Add(submitBtn);
            customerSupport.Location = new Point(4, 24);
            customerSupport.Name = "customerSupport";
            customerSupport.Padding = new Padding(10);
            customerSupport.Size = new Size(696, 329);
            customerSupport.TabIndex = 0;
            customerSupport.Text = "Customer Support";
            customerSupport.Click += viewAttendance_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(160, 94);
            label5.Name = "label5";
            label5.Size = new Size(50, 17);
            label5.TabIndex = 95;
            label5.Text = "Query:";
            // 
            // queryBox
            // 
            queryBox.BackColor = SystemColors.Window;
            queryBox.BorderStyle = BorderStyle.None;
            queryBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            queryBox.Location = new Point(225, 94);
            queryBox.Multiline = true;
            queryBox.Name = "queryBox";
            queryBox.Size = new Size(224, 116);
            queryBox.TabIndex = 94;
            // 
            // submitBtn
            // 
            submitBtn.ForeColor = Color.Black;
            submitBtn.Location = new Point(225, 227);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(118, 41);
            submitBtn.TabIndex = 12;
            submitBtn.Text = "Submit";
            submitBtn.UseVisualStyleBackColor = true;
            submitBtn.Click += submitBtn_Click;
            // 
            // trackAppointment
            // 
            trackAppointment.BackColor = Color.DimGray;
            trackAppointment.Controls.Add(trackAppointmentGrid);
            trackAppointment.Location = new Point(4, 24);
            trackAppointment.Name = "trackAppointment";
            trackAppointment.Padding = new Padding(10);
            trackAppointment.Size = new Size(696, 329);
            trackAppointment.TabIndex = 1;
            trackAppointment.Text = "Track Appointments";
            trackAppointment.Enter += trackAppointment_Enter;
            // 
            // trackAppointmentGrid
            // 
            trackAppointmentGrid.AllowUserToAddRows = false;
            trackAppointmentGrid.AllowUserToDeleteRows = false;
            trackAppointmentGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            trackAppointmentGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            trackAppointmentGrid.Location = new Point(22, 115);
            trackAppointmentGrid.Name = "trackAppointmentGrid";
            trackAppointmentGrid.ReadOnly = true;
            trackAppointmentGrid.RowTemplate.Height = 25;
            trackAppointmentGrid.Size = new Size(651, 177);
            trackAppointmentGrid.TabIndex = 5;
            // 
            // logoutLBl
            // 
            logoutLBl.AutoSize = true;
            logoutLBl.Cursor = Cursors.Hand;
            logoutLBl.ForeColor = Color.FromArgb(0, 192, 192);
            logoutLBl.Location = new Point(709, 72);
            logoutLBl.Name = "logoutLBl";
            logoutLBl.Size = new Size(45, 15);
            logoutLBl.TabIndex = 4;
            logoutLBl.Text = "Logout";
            logoutLBl.Click += logoutLBl_Click;
            // 
            // logOutImage
            // 
            logOutImage.BackColor = Color.Transparent;
            logOutImage.Cursor = Cursors.Hand;
            logOutImage.Image = (Image)resources.GetObject("logOutImage.Image");
            logOutImage.Location = new Point(700, 21);
            logOutImage.Name = "logOutImage";
            logOutImage.Size = new Size(54, 48);
            logOutImage.TabIndex = 3;
            logOutImage.TabStop = false;
            logOutImage.Click += logOutImage_Click;
            // 
            // patientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(800, 637);
            Controls.Add(logoutLBl);
            Controls.Add(logOutImage);
            Controls.Add(studentMainTab);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "patientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HM Medical Complex | Patient Form";
            Load += patientForm_Load;
            studentMainTab.ResumeLayout(false);
            homePageStd.ResumeLayout(false);
            homePageStd.PerformLayout();
            bookAppointment.ResumeLayout(false);
            bookAppointment.PerformLayout();
            viewPastAppointments.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pastAppointmentGrid).EndInit();
            customerSupport.ResumeLayout(false);
            customerSupport.PerformLayout();
            trackAppointment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)trackAppointmentGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)logOutImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TabControl studentMainTab;
        private TabPage customerSupport;
        private TabPage trackAppointment;
        private TabPage viewPastAppointments;
        private string userName;
        private TabPage bookAppointment;
        private Label logoutLBl;
        private PictureBox logOutImage;
        private TabPage homePageStd;
        private TextBox cnicBoxPatient;
        private TextBox statusBoxPatient;
        private Label salaryLbl;
        private TextBox addressBoxPatient;
        private Label label3;
        private Label label6;
        private TextBox ContactBoxPatient;
        private Label label7;
        private TextBox usernameBoxPatient;
        private Label label8;
        private TextBox NameBoxPatient;
        private Label name;
        private DataGridView trackAppointmentGrid;
        private DataGridView dataGridView1;
        private DataGridView pastAppointmentGrid;
        private Button bookBtn;
        private Label label4;
        private DateTimePicker dateBoxBook;
        private ComboBox doctorsBox;
        private Label label2;
        private Label label5;
        private TextBox queryBox;
        private Button submitBtn;
    }
}