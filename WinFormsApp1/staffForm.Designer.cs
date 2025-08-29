using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class staffForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(staffForm));
            tabcontrol1 = new TabControl();
            tabPage1 = new TabPage();
            cnicBoxStaff = new TextBox();
            jobBoxStaff = new TextBox();
            salaryLbl = new Label();
            addressBoxStaff = new TextBox();
            label3 = new Label();
            label6 = new Label();
            ContactBoxStaff = new TextBox();
            label7 = new Label();
            usernameBoxStaff = new TextBox();
            label8 = new Label();
            NameBoxStaff = new TextBox();
            name = new Label();
            salaryDetailsTab = new TabPage();
            salaryDetailsGrid = new DataGridView();
            manageTasks = new TabPage();
            manageTasksGrid = new DataGridView();
            updateBtnEdit = new Button();
            signPatient = new TabPage();
            attendanceTab = new TabPage();
            rollNoLblAttendance = new Label();
            dateTimePicker1 = new DateTimePicker();
            attendanceGrid = new DataGridView();
            updateAttendanceBtn = new Button();
            rollNoBoxAttendance = new TextBox();
            enterAttendanceBTn = new Button();
            logOutImage = new PictureBox();
            logoutLBl = new Label();
            emailBoxPatient = new TextBox();
            label14 = new Label();
            cnicBoxPatient = new TextBox();
            label1 = new Label();
            addBtnStaff = new Button();
            addressLblTch = new Label();
            label2 = new Label();
            addressBoxPatient = new TextBox();
            contactBoxPatient = new TextBox();
            nameBoxPatient = new TextBox();
            fNameLblTch = new Label();
            tabcontrol1.SuspendLayout();
            tabPage1.SuspendLayout();
            salaryDetailsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)salaryDetailsGrid).BeginInit();
            manageTasks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)manageTasksGrid).BeginInit();
            signPatient.SuspendLayout();
            attendanceTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)attendanceGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)logOutImage).BeginInit();
            SuspendLayout();
            // 
            // tabcontrol1
            // 
            tabcontrol1.Controls.Add(tabPage1);
            tabcontrol1.Controls.Add(salaryDetailsTab);
            tabcontrol1.Controls.Add(manageTasks);
            tabcontrol1.Controls.Add(signPatient);
            tabcontrol1.Controls.Add(attendanceTab);
            tabcontrol1.Location = new Point(12, 95);
            tabcontrol1.Name = "tabcontrol1";
            tabcontrol1.SelectedIndex = 0;
            tabcontrol1.Size = new Size(771, 483);
            tabcontrol1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.DimGray;
            tabPage1.Controls.Add(cnicBoxStaff);
            tabPage1.Controls.Add(jobBoxStaff);
            tabPage1.Controls.Add(salaryLbl);
            tabPage1.Controls.Add(addressBoxStaff);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(ContactBoxStaff);
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(usernameBoxStaff);
            tabPage1.Controls.Add(label8);
            tabPage1.Controls.Add(NameBoxStaff);
            tabPage1.Controls.Add(name);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(763, 455);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Home";
            // 
            // cnicBoxStaff
            // 
            cnicBoxStaff.BackColor = Color.DimGray;
            cnicBoxStaff.BorderStyle = BorderStyle.None;
            cnicBoxStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cnicBoxStaff.Location = new Point(498, 205);
            cnicBoxStaff.Name = "cnicBoxStaff";
            cnicBoxStaff.ReadOnly = true;
            cnicBoxStaff.Size = new Size(132, 18);
            cnicBoxStaff.TabIndex = 108;
            // 
            // jobBoxStaff
            // 
            jobBoxStaff.BackColor = Color.DimGray;
            jobBoxStaff.BorderStyle = BorderStyle.None;
            jobBoxStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            jobBoxStaff.Location = new Point(498, 244);
            jobBoxStaff.Name = "jobBoxStaff";
            jobBoxStaff.ReadOnly = true;
            jobBoxStaff.Size = new Size(132, 18);
            jobBoxStaff.TabIndex = 107;
            // 
            // salaryLbl
            // 
            salaryLbl.AutoSize = true;
            salaryLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            salaryLbl.Location = new Point(394, 244);
            salaryLbl.Name = "salaryLbl";
            salaryLbl.Size = new Size(32, 17);
            salaryLbl.TabIndex = 106;
            salaryLbl.Text = "job:";
            // 
            // addressBoxStaff
            // 
            addressBoxStaff.BackColor = Color.DimGray;
            addressBoxStaff.BorderStyle = BorderStyle.None;
            addressBoxStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            addressBoxStaff.Location = new Point(226, 245);
            addressBoxStaff.Multiline = true;
            addressBoxStaff.Name = "addressBoxStaff";
            addressBoxStaff.ReadOnly = true;
            addressBoxStaff.Size = new Size(132, 44);
            addressBoxStaff.TabIndex = 105;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(132, 245);
            label3.Name = "label3";
            label3.Size = new Size(61, 17);
            label3.TabIndex = 104;
            label3.Text = "Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(394, 205);
            label6.Name = "label6";
            label6.Size = new Size(42, 17);
            label6.TabIndex = 103;
            label6.Text = "CNIC:";
            // 
            // ContactBoxStaff
            // 
            ContactBoxStaff.BackColor = Color.DimGray;
            ContactBoxStaff.BorderStyle = BorderStyle.None;
            ContactBoxStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            ContactBoxStaff.Location = new Point(226, 207);
            ContactBoxStaff.Name = "ContactBoxStaff";
            ContactBoxStaff.ReadOnly = true;
            ContactBoxStaff.Size = new Size(132, 18);
            ContactBoxStaff.TabIndex = 102;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(132, 205);
            label7.Name = "label7";
            label7.Size = new Size(81, 17);
            label7.TabIndex = 101;
            label7.Text = "Contact No:";
            // 
            // usernameBoxStaff
            // 
            usernameBoxStaff.BackColor = Color.DimGray;
            usernameBoxStaff.BorderStyle = BorderStyle.None;
            usernameBoxStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            usernameBoxStaff.Location = new Point(498, 167);
            usernameBoxStaff.Name = "usernameBoxStaff";
            usernameBoxStaff.ReadOnly = true;
            usernameBoxStaff.Size = new Size(132, 18);
            usernameBoxStaff.TabIndex = 100;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(394, 167);
            label8.Name = "label8";
            label8.Size = new Size(73, 17);
            label8.TabIndex = 99;
            label8.Text = "Username:";
            // 
            // NameBoxStaff
            // 
            NameBoxStaff.BackColor = Color.DimGray;
            NameBoxStaff.BorderStyle = BorderStyle.None;
            NameBoxStaff.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            NameBoxStaff.Location = new Point(226, 167);
            NameBoxStaff.Name = "NameBoxStaff";
            NameBoxStaff.ReadOnly = true;
            NameBoxStaff.Size = new Size(132, 18);
            NameBoxStaff.TabIndex = 98;
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            name.Location = new Point(132, 165);
            name.Name = "name";
            name.Size = new Size(48, 17);
            name.TabIndex = 97;
            name.Text = "Name:";
            // 
            // salaryDetailsTab
            // 
            salaryDetailsTab.BackColor = Color.DimGray;
            salaryDetailsTab.Controls.Add(salaryDetailsGrid);
            salaryDetailsTab.Location = new Point(4, 24);
            salaryDetailsTab.Name = "salaryDetailsTab";
            salaryDetailsTab.Padding = new Padding(3);
            salaryDetailsTab.Size = new Size(763, 455);
            salaryDetailsTab.TabIndex = 0;
            salaryDetailsTab.Text = "Salary Details";
            salaryDetailsTab.Enter += salaryDetailsTab_Enter;
            // 
            // salaryDetailsGrid
            // 
            salaryDetailsGrid.AllowUserToAddRows = false;
            salaryDetailsGrid.AllowUserToDeleteRows = false;
            salaryDetailsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            salaryDetailsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            salaryDetailsGrid.Location = new Point(17, 63);
            salaryDetailsGrid.Name = "salaryDetailsGrid";
            salaryDetailsGrid.ReadOnly = true;
            salaryDetailsGrid.RowTemplate.Height = 25;
            salaryDetailsGrid.Size = new Size(719, 306);
            salaryDetailsGrid.TabIndex = 0;
            // 
            // manageTasks
            // 
            manageTasks.BackColor = Color.DimGray;
            manageTasks.Controls.Add(manageTasksGrid);
            manageTasks.Controls.Add(updateBtnEdit);
            manageTasks.Location = new Point(4, 24);
            manageTasks.Name = "manageTasks";
            manageTasks.Padding = new Padding(3);
            manageTasks.Size = new Size(763, 455);
            manageTasks.TabIndex = 1;
            manageTasks.Text = "Manage Tasks";
            manageTasks.Enter += manageTasks_Enter;
            // 
            // manageTasksGrid
            // 
            manageTasksGrid.AllowUserToAddRows = false;
            manageTasksGrid.AllowUserToDeleteRows = false;
            manageTasksGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            manageTasksGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            manageTasksGrid.Location = new Point(46, 135);
            manageTasksGrid.Name = "manageTasksGrid";
            manageTasksGrid.RowTemplate.Height = 25;
            manageTasksGrid.Size = new Size(670, 185);
            manageTasksGrid.TabIndex = 30;
            manageTasksGrid.CellContentClick += manageTasksGrid_CellContentClick;
            // 
            // updateBtnEdit
            // 
            updateBtnEdit.Location = new Point(275, 352);
            updateBtnEdit.Name = "updateBtnEdit";
            updateBtnEdit.Size = new Size(203, 45);
            updateBtnEdit.TabIndex = 29;
            updateBtnEdit.Text = "Update";
            updateBtnEdit.UseVisualStyleBackColor = true;
            updateBtnEdit.Click += updateBtnEdit_Click;
            // 
            // signPatient
            // 
            signPatient.BackColor = Color.DimGray;
            signPatient.Controls.Add(emailBoxPatient);
            signPatient.Controls.Add(label14);
            signPatient.Controls.Add(cnicBoxPatient);
            signPatient.Controls.Add(label1);
            signPatient.Controls.Add(addBtnStaff);
            signPatient.Controls.Add(addressLblTch);
            signPatient.Controls.Add(label2);
            signPatient.Controls.Add(addressBoxPatient);
            signPatient.Controls.Add(contactBoxPatient);
            signPatient.Controls.Add(nameBoxPatient);
            signPatient.Controls.Add(fNameLblTch);
            signPatient.Location = new Point(4, 24);
            signPatient.Name = "signPatient";
            signPatient.Size = new Size(763, 455);
            signPatient.TabIndex = 2;
            signPatient.Text = "Signup Patient";
            // 
            // attendanceTab
            // 
            attendanceTab.BackColor = Color.DimGray;
            attendanceTab.Controls.Add(rollNoLblAttendance);
            attendanceTab.Controls.Add(dateTimePicker1);
            attendanceTab.Controls.Add(attendanceGrid);
            attendanceTab.Controls.Add(updateAttendanceBtn);
            attendanceTab.Controls.Add(rollNoBoxAttendance);
            attendanceTab.Controls.Add(enterAttendanceBTn);
            attendanceTab.Location = new Point(4, 24);
            attendanceTab.Name = "attendanceTab";
            attendanceTab.Size = new Size(763, 455);
            attendanceTab.TabIndex = 3;
            attendanceTab.Text = "Mark Attendance";
            // 
            // rollNoLblAttendance
            // 
            rollNoLblAttendance.AutoSize = true;
            rollNoLblAttendance.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            rollNoLblAttendance.Location = new Point(263, 84);
            rollNoLblAttendance.Name = "rollNoLblAttendance";
            rollNoLblAttendance.Size = new Size(58, 17);
            rollNoLblAttendance.TabIndex = 49;
            rollNoLblAttendance.Text = "Roll No:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(300, 177);
            dateTimePicker1.MinDate = new DateTime(2023, 5, 1, 0, 0, 0, 0);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(205, 23);
            dateTimePicker1.TabIndex = 48;
            // 
            // attendanceGrid
            // 
            attendanceGrid.AllowUserToAddRows = false;
            attendanceGrid.AllowUserToDeleteRows = false;
            attendanceGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            attendanceGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            attendanceGrid.Location = new Point(48, 206);
            attendanceGrid.Name = "attendanceGrid";
            attendanceGrid.RowTemplate.Height = 25;
            attendanceGrid.Size = new Size(670, 185);
            attendanceGrid.TabIndex = 47;
            // 
            // updateAttendanceBtn
            // 
            updateAttendanceBtn.Location = new Point(302, 397);
            updateAttendanceBtn.Name = "updateAttendanceBtn";
            updateAttendanceBtn.Size = new Size(203, 45);
            updateAttendanceBtn.TabIndex = 46;
            updateAttendanceBtn.Text = "Update";
            updateAttendanceBtn.UseVisualStyleBackColor = true;
            // 
            // rollNoBoxAttendance
            // 
            rollNoBoxAttendance.Location = new Point(327, 74);
            rollNoBoxAttendance.Multiline = true;
            rollNoBoxAttendance.Name = "rollNoBoxAttendance";
            rollNoBoxAttendance.Size = new Size(150, 27);
            rollNoBoxAttendance.TabIndex = 40;
            // 
            // enterAttendanceBTn
            // 
            enterAttendanceBTn.Location = new Point(337, 120);
            enterAttendanceBTn.Name = "enterAttendanceBTn";
            enterAttendanceBTn.Size = new Size(121, 28);
            enterAttendanceBTn.TabIndex = 41;
            enterAttendanceBTn.Text = "Enter";
            enterAttendanceBTn.UseVisualStyleBackColor = true;
            // 
            // logOutImage
            // 
            logOutImage.BackColor = Color.Transparent;
            logOutImage.Cursor = Cursors.Hand;
            logOutImage.Image = (Image)resources.GetObject("logOutImage.Image");
            logOutImage.Location = new Point(712, 12);
            logOutImage.Name = "logOutImage";
            logOutImage.Size = new Size(54, 48);
            logOutImage.TabIndex = 1;
            logOutImage.TabStop = false;
            logOutImage.Click += logOutImage_Click;
            // 
            // logoutLBl
            // 
            logoutLBl.AutoSize = true;
            logoutLBl.Cursor = Cursors.Hand;
            logoutLBl.ForeColor = Color.FromArgb(0, 192, 192);
            logoutLBl.Location = new Point(721, 63);
            logoutLBl.Name = "logoutLBl";
            logoutLBl.Size = new Size(45, 15);
            logoutLBl.TabIndex = 2;
            logoutLBl.Text = "Logout";
            logoutLBl.Click += logoutLBl_Click;
            // 
            // emailBoxPatient
            // 
            emailBoxPatient.Location = new Point(486, 114);
            emailBoxPatient.Name = "emailBoxPatient";
            emailBoxPatient.Size = new Size(117, 23);
            emailBoxPatient.TabIndex = 34;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.White;
            label14.Location = new Point(405, 117);
            label14.Name = "label14";
            label14.Size = new Size(39, 15);
            label14.TabIndex = 33;
            label14.Text = "Email:";
            // 
            // cnicBoxPatient
            // 
            cnicBoxPatient.Location = new Point(217, 145);
            cnicBoxPatient.Name = "cnicBoxPatient";
            cnicBoxPatient.Size = new Size(117, 23);
            cnicBoxPatient.TabIndex = 32;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(144, 148);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 31;
            label1.Text = "Cnic:";
            // 
            // addBtnStaff
            // 
            addBtnStaff.ForeColor = Color.Black;
            addBtnStaff.Location = new Point(313, 307);
            addBtnStaff.Name = "addBtnStaff";
            addBtnStaff.Size = new Size(189, 42);
            addBtnStaff.TabIndex = 30;
            addBtnStaff.Text = "Add";
            addBtnStaff.UseVisualStyleBackColor = true;
            addBtnStaff.Click += addBtnStaff_Click;
            // 
            // addressLblTch
            // 
            addressLblTch.AutoSize = true;
            addressLblTch.ForeColor = Color.White;
            addressLblTch.Location = new Point(405, 155);
            addressLblTch.Name = "addressLblTch";
            addressLblTch.Size = new Size(52, 15);
            addressLblTch.TabIndex = 27;
            addressLblTch.Text = "Address:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(144, 186);
            label2.Name = "label2";
            label2.Size = new Size(71, 15);
            label2.TabIndex = 26;
            label2.Text = "Contact No:";
            // 
            // addressBoxPatient
            // 
            addressBoxPatient.Location = new Point(486, 150);
            addressBoxPatient.Multiline = true;
            addressBoxPatient.Name = "addressBoxPatient";
            addressBoxPatient.Size = new Size(117, 56);
            addressBoxPatient.TabIndex = 25;
            // 
            // contactBoxPatient
            // 
            contactBoxPatient.Location = new Point(217, 183);
            contactBoxPatient.Name = "contactBoxPatient";
            contactBoxPatient.Size = new Size(117, 23);
            contactBoxPatient.TabIndex = 24;
            // 
            // nameBoxPatient
            // 
            nameBoxPatient.Location = new Point(217, 106);
            nameBoxPatient.Name = "nameBoxPatient";
            nameBoxPatient.Size = new Size(117, 23);
            nameBoxPatient.TabIndex = 23;
            // 
            // fNameLblTch
            // 
            fNameLblTch.AutoSize = true;
            fNameLblTch.ForeColor = Color.White;
            fNameLblTch.Location = new Point(144, 109);
            fNameLblTch.Name = "fNameLblTch";
            fNameLblTch.Size = new Size(42, 15);
            fNameLblTch.TabIndex = 22;
            fNameLblTch.Text = "Name:";
            // 
            // staffForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 32);
            ClientSize = new Size(804, 641);
            Controls.Add(logoutLBl);
            Controls.Add(logOutImage);
            Controls.Add(tabcontrol1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "staffForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HM Medical Complex | Staff Form";
            Load += staffForm_Load;
            tabcontrol1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            salaryDetailsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)salaryDetailsGrid).EndInit();
            manageTasks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)manageTasksGrid).EndInit();
            signPatient.ResumeLayout(false);
            signPatient.PerformLayout();
            attendanceTab.ResumeLayout(false);
            attendanceTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)attendanceGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)logOutImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabcontrol1;
        private TabPage salaryDetailsTab;
        private TabPage manageTasks;
        private Button updateBtnEdit;
        private DataGridView manageTasksGrid;
        private TabPage signPatient;
        private DataGridView salaryDetailsGrid;
        private TabPage tabPage1;
        private TabPage attendanceTab;
        private DataGridView attendanceGrid;
        private Button updateAttendanceBtn;
        private TextBox rollNoBoxAttendance;
        private Button enterAttendanceBTn;
        private DateTimePicker dateTimePicker1;
        private Label rollNoLblAttendance;
        private PictureBox logOutImage;
        private Label logoutLBl;
        private TextBox cnicBoxStaff;
        private TextBox jobBoxStaff;
        private Label salaryLbl;
        private TextBox addressBoxStaff;
        private Label label3;
        private Label label6;
        private TextBox ContactBoxStaff;
        private Label label7;
        private TextBox usernameBoxStaff;
        private Label label8;
        private TextBox NameBoxStaff;
        private Label name;
        private TextBox emailBoxPatient;
        private Label label14;
        private TextBox cnicBoxPatient;
        private Label label1;
        private Button addBtnStaff;
        private Label addressLblTch;
        private Label label2;
        private TextBox addressBoxPatient;
        private TextBox contactBoxPatient;
        private TextBox nameBoxPatient;
        private Label fNameLblTch;
    }
}