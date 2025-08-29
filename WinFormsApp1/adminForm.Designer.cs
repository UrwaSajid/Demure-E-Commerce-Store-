//using static adminFile.admin;
namespace WinFormsApp1
{
    partial class adminForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminForm));
            adminTAB = new TabControl();
            viewProfAdminTab = new TabPage();
            textBox1 = new TextBox();
            cnicBoxProf = new TextBox();
            salaryLbl = new Label();
            AdressStdBox = new TextBox();
            label2 = new Label();
            QualificationStdBox = new TextBox();
            label6 = new Label();
            label7 = new Label();
            ContactStdBox = new TextBox();
            label9 = new Label();
            LNameStdBox = new TextBox();
            label10 = new Label();
            FNameStdBox = new TextBox();
            label11 = new Label();
            addEmp = new TabPage();
            emailBoxStaff = new TextBox();
            label14 = new Label();
            cnicBoxStaff = new TextBox();
            label8 = new Label();
            addBtnStaff = new Button();
            JobTitleLblAdmin = new Label();
            jobBoxStaff = new ComboBox();
            addressLblTch = new Label();
            label3 = new Label();
            addressBoxStaff = new TextBox();
            contactBoxStaff = new TextBox();
            nameBoxStaff = new TextBox();
            fNameLblTch = new Label();
            viewStaff = new TabPage();
            showBtn = new Button();
            viewByIdPnl = new Panel();
            idBoxView = new TextBox();
            rollNoLblInView = new Label();
            label1 = new Label();
            viewByDept = new Panel();
            deptInViewBox = new ComboBox();
            viewStaffBox = new ComboBox();
            viewStaffGrid = new DataGridView();
            editEmpTab = new TabPage();
            updateBtnEdit = new Button();
            addressLblInEdit = new Label();
            contactLblInEdit = new Label();
            addressBoxEditStaff = new TextBox();
            contactBoxEditStaff = new TextBox();
            passBoxEditStaff = new TextBox();
            lastNameEditLbl = new Label();
            nameBoxEditStaff = new TextBox();
            fNameLblEdit = new Label();
            enterBtnEdit = new Button();
            idBoxEditStaff = new TextBox();
            rollNoLblInEdit = new Label();
            assTaskAdmin = new TabPage();
            taskNameBox = new TextBox();
            dateBoxAssign = new DateTimePicker();
            QualificationLblTchEdit = new Label();
            assignBtnAdmin = new Button();
            idBoxAssign = new TextBox();
            tIdLbl = new Label();
            salaryLblEdit = new Label();
            reportTab = new TabPage();
            genRepBtn = new Button();
            label5 = new Label();
            label4 = new Label();
            dateBoxToRep = new DateTimePicker();
            dateBoxFromRep = new DateTimePicker();
            salTab = new TabPage();
            paySalBtn = new Button();
            label13 = new Label();
            amountBoxSal = new TextBox();
            idBoxSal = new TextBox();
            label12 = new Label();
            logoutLBl = new Label();
            logOutImage = new PictureBox();
            errorProviderContactTch = new ErrorProvider(components);
            notifyIcon1 = new NotifyIcon(components);
            toolTip1 = new ToolTip(components);
            adminTAB.SuspendLayout();
            viewProfAdminTab.SuspendLayout();
            addEmp.SuspendLayout();
            viewStaff.SuspendLayout();
            viewByIdPnl.SuspendLayout();
            viewByDept.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)viewStaffGrid).BeginInit();
            editEmpTab.SuspendLayout();
            assTaskAdmin.SuspendLayout();
            reportTab.SuspendLayout();
            salTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logOutImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderContactTch).BeginInit();
            SuspendLayout();
            // 
            // adminTAB
            // 
            adminTAB.Controls.Add(viewProfAdminTab);
            adminTAB.Controls.Add(addEmp);
            adminTAB.Controls.Add(viewStaff);
            adminTAB.Controls.Add(editEmpTab);
            adminTAB.Controls.Add(assTaskAdmin);
            adminTAB.Controls.Add(reportTab);
            adminTAB.Controls.Add(salTab);
            adminTAB.Location = new Point(50, 148);
            adminTAB.Name = "adminTAB";
            adminTAB.SelectedIndex = 0;
            adminTAB.Size = new Size(704, 406);
            adminTAB.TabIndex = 2;
            // 
            // viewProfAdminTab
            // 
            viewProfAdminTab.BackColor = Color.FromArgb(30, 30, 30);
            viewProfAdminTab.Controls.Add(textBox1);
            viewProfAdminTab.Controls.Add(cnicBoxProf);
            viewProfAdminTab.Controls.Add(salaryLbl);
            viewProfAdminTab.Controls.Add(AdressStdBox);
            viewProfAdminTab.Controls.Add(label2);
            viewProfAdminTab.Controls.Add(QualificationStdBox);
            viewProfAdminTab.Controls.Add(label6);
            viewProfAdminTab.Controls.Add(label7);
            viewProfAdminTab.Controls.Add(ContactStdBox);
            viewProfAdminTab.Controls.Add(label9);
            viewProfAdminTab.Controls.Add(LNameStdBox);
            viewProfAdminTab.Controls.Add(label10);
            viewProfAdminTab.Controls.Add(FNameStdBox);
            viewProfAdminTab.Controls.Add(label11);
            viewProfAdminTab.ForeColor = Color.WhiteSmoke;
            viewProfAdminTab.Location = new Point(4, 24);
            viewProfAdminTab.Name = "viewProfAdminTab";
            viewProfAdminTab.Padding = new Padding(3);
            viewProfAdminTab.Size = new Size(696, 378);
            viewProfAdminTab.TabIndex = 6;
            viewProfAdminTab.Text = "View Profile";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Window;
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            textBox1.Location = new Point(459, 192);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(132, 18);
            textBox1.TabIndex = 113;
            // 
            // cnicBoxProf
            // 
            cnicBoxProf.BackColor = SystemColors.Window;
            cnicBoxProf.BorderStyle = BorderStyle.None;
            cnicBoxProf.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cnicBoxProf.Location = new Point(459, 148);
            cnicBoxProf.Name = "cnicBoxProf";
            cnicBoxProf.ReadOnly = true;
            cnicBoxProf.Size = new Size(132, 18);
            cnicBoxProf.TabIndex = 111;
            cnicBoxProf.TextChanged += bloodBoxStd_TextChanged;
            // 
            // salaryLbl
            // 
            salaryLbl.AutoSize = true;
            salaryLbl.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            salaryLbl.Location = new Point(367, 144);
            salaryLbl.Name = "salaryLbl";
            salaryLbl.Size = new Size(38, 17);
            salaryLbl.TabIndex = 110;
            salaryLbl.Text = "Cnic:";
            // 
            // AdressStdBox
            // 
            AdressStdBox.BackColor = SystemColors.Window;
            AdressStdBox.BorderStyle = BorderStyle.None;
            AdressStdBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            AdressStdBox.Location = new Point(199, 230);
            AdressStdBox.Multiline = true;
            AdressStdBox.Name = "AdressStdBox";
            AdressStdBox.ReadOnly = true;
            AdressStdBox.Size = new Size(132, 44);
            AdressStdBox.TabIndex = 109;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(105, 230);
            label2.Name = "label2";
            label2.Size = new Size(61, 17);
            label2.TabIndex = 108;
            label2.Text = "Address:";
            // 
            // QualificationStdBox
            // 
            QualificationStdBox.BackColor = SystemColors.Window;
            QualificationStdBox.BorderStyle = BorderStyle.None;
            QualificationStdBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            QualificationStdBox.Location = new Point(199, 190);
            QualificationStdBox.Name = "QualificationStdBox";
            QualificationStdBox.ReadOnly = true;
            QualificationStdBox.Size = new Size(132, 18);
            QualificationStdBox.TabIndex = 107;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(105, 184);
            label6.Name = "label6";
            label6.Size = new Size(92, 17);
            label6.TabIndex = 106;
            label6.Text = "Qualification:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(367, 191);
            label7.Name = "label7";
            label7.Size = new Size(57, 17);
            label7.TabIndex = 105;
            label7.Text = "Gender:";
            // 
            // ContactStdBox
            // 
            ContactStdBox.BackColor = SystemColors.Window;
            ContactStdBox.BorderStyle = BorderStyle.None;
            ContactStdBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            ContactStdBox.Location = new Point(199, 147);
            ContactStdBox.Name = "ContactStdBox";
            ContactStdBox.ReadOnly = true;
            ContactStdBox.Size = new Size(132, 18);
            ContactStdBox.TabIndex = 103;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label9.Location = new Point(105, 145);
            label9.Name = "label9";
            label9.Size = new Size(81, 17);
            label9.TabIndex = 102;
            label9.Text = "Contact No:";
            // 
            // LNameStdBox
            // 
            LNameStdBox.BackColor = SystemColors.Window;
            LNameStdBox.BorderStyle = BorderStyle.None;
            LNameStdBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            LNameStdBox.Location = new Point(459, 109);
            LNameStdBox.Name = "LNameStdBox";
            LNameStdBox.ReadOnly = true;
            LNameStdBox.Size = new Size(132, 18);
            LNameStdBox.TabIndex = 101;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label10.Location = new Point(367, 107);
            label10.Name = "label10";
            label10.Size = new Size(77, 17);
            label10.TabIndex = 100;
            label10.Text = "Last Name:";
            // 
            // FNameStdBox
            // 
            FNameStdBox.BackColor = SystemColors.Window;
            FNameStdBox.BorderStyle = BorderStyle.None;
            FNameStdBox.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            FNameStdBox.Location = new Point(199, 107);
            FNameStdBox.Name = "FNameStdBox";
            FNameStdBox.ReadOnly = true;
            FNameStdBox.Size = new Size(132, 18);
            FNameStdBox.TabIndex = 99;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label11.Location = new Point(105, 105);
            label11.Name = "label11";
            label11.Size = new Size(79, 17);
            label11.TabIndex = 98;
            label11.Text = "First Name:";
            // 
            // addEmp
            // 
            addEmp.BackColor = Color.FromArgb(30, 30, 30);
            addEmp.Controls.Add(emailBoxStaff);
            addEmp.Controls.Add(label14);
            addEmp.Controls.Add(cnicBoxStaff);
            addEmp.Controls.Add(label8);
            addEmp.Controls.Add(addBtnStaff);
            addEmp.Controls.Add(JobTitleLblAdmin);
            addEmp.Controls.Add(jobBoxStaff);
            addEmp.Controls.Add(addressLblTch);
            addEmp.Controls.Add(label3);
            addEmp.Controls.Add(addressBoxStaff);
            addEmp.Controls.Add(contactBoxStaff);
            addEmp.Controls.Add(nameBoxStaff);
            addEmp.Controls.Add(fNameLblTch);
            addEmp.ForeColor = Color.White;
            addEmp.Location = new Point(4, 24);
            addEmp.Name = "addEmp";
            addEmp.Padding = new Padding(10);
            addEmp.Size = new Size(696, 378);
            addEmp.TabIndex = 1;
            addEmp.Text = "Add Staff";
            addEmp.Click += addEmp_Click;
            // 
            // emailBoxStaff
            // 
            emailBoxStaff.Location = new Point(454, 107);
            emailBoxStaff.Name = "emailBoxStaff";
            emailBoxStaff.Size = new Size(117, 23);
            emailBoxStaff.TabIndex = 21;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.White;
            label14.Location = new Point(373, 110);
            label14.Name = "label14";
            label14.Size = new Size(39, 15);
            label14.TabIndex = 20;
            label14.Text = "Email:";
            // 
            // cnicBoxStaff
            // 
            cnicBoxStaff.Location = new Point(174, 102);
            cnicBoxStaff.Name = "cnicBoxStaff";
            cnicBoxStaff.Size = new Size(117, 23);
            cnicBoxStaff.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(101, 105);
            label8.Name = "label8";
            label8.Size = new Size(34, 15);
            label8.TabIndex = 17;
            label8.Text = "Cnic:";
            // 
            // addBtnStaff
            // 
            addBtnStaff.ForeColor = Color.Black;
            addBtnStaff.Location = new Point(270, 264);
            addBtnStaff.Name = "addBtnStaff";
            addBtnStaff.Size = new Size(189, 42);
            addBtnStaff.TabIndex = 16;
            addBtnStaff.Text = "Add";
            addBtnStaff.UseVisualStyleBackColor = true;
            addBtnStaff.Click += addBtnStaff_Click;
            // 
            // JobTitleLblAdmin
            // 
            JobTitleLblAdmin.AutoSize = true;
            JobTitleLblAdmin.ForeColor = Color.White;
            JobTitleLblAdmin.Location = new Point(373, 71);
            JobTitleLblAdmin.Name = "JobTitleLblAdmin";
            JobTitleLblAdmin.Size = new Size(50, 15);
            JobTitleLblAdmin.TabIndex = 13;
            JobTitleLblAdmin.Text = "Job Title";
            // 
            // jobBoxStaff
            // 
            jobBoxStaff.DropDownStyle = ComboBoxStyle.DropDownList;
            jobBoxStaff.FormattingEnabled = true;
            jobBoxStaff.Items.AddRange(new object[] { "Medical Officer", "Receptionist", "Customer Support" });
            jobBoxStaff.Location = new Point(454, 66);
            jobBoxStaff.Name = "jobBoxStaff";
            jobBoxStaff.Size = new Size(121, 23);
            jobBoxStaff.TabIndex = 11;
            // 
            // addressLblTch
            // 
            addressLblTch.AutoSize = true;
            addressLblTch.ForeColor = Color.White;
            addressLblTch.Location = new Point(373, 148);
            addressLblTch.Name = "addressLblTch";
            addressLblTch.Size = new Size(52, 15);
            addressLblTch.TabIndex = 7;
            addressLblTch.Text = "Address:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(101, 143);
            label3.Name = "label3";
            label3.Size = new Size(71, 15);
            label3.TabIndex = 6;
            label3.Text = "Contact No:";
            // 
            // addressBoxStaff
            // 
            addressBoxStaff.Location = new Point(454, 143);
            addressBoxStaff.Multiline = true;
            addressBoxStaff.Name = "addressBoxStaff";
            addressBoxStaff.Size = new Size(117, 56);
            addressBoxStaff.TabIndex = 4;
            // 
            // contactBoxStaff
            // 
            contactBoxStaff.Location = new Point(174, 140);
            contactBoxStaff.Name = "contactBoxStaff";
            contactBoxStaff.Size = new Size(117, 23);
            contactBoxStaff.TabIndex = 3;
            // 
            // nameBoxStaff
            // 
            nameBoxStaff.Location = new Point(174, 63);
            nameBoxStaff.Name = "nameBoxStaff";
            nameBoxStaff.Size = new Size(117, 23);
            nameBoxStaff.TabIndex = 1;
            // 
            // fNameLblTch
            // 
            fNameLblTch.AutoSize = true;
            fNameLblTch.ForeColor = Color.White;
            fNameLblTch.Location = new Point(101, 66);
            fNameLblTch.Name = "fNameLblTch";
            fNameLblTch.Size = new Size(42, 15);
            fNameLblTch.TabIndex = 0;
            fNameLblTch.Text = "Name:";
            // 
            // viewStaff
            // 
            viewStaff.BackColor = Color.FromArgb(30, 30, 30);
            viewStaff.Controls.Add(showBtn);
            viewStaff.Controls.Add(viewByIdPnl);
            viewStaff.Controls.Add(viewByDept);
            viewStaff.Controls.Add(viewStaffBox);
            viewStaff.Controls.Add(viewStaffGrid);
            viewStaff.ForeColor = Color.DimGray;
            viewStaff.Location = new Point(4, 24);
            viewStaff.Name = "viewStaff";
            viewStaff.Padding = new Padding(10);
            viewStaff.Size = new Size(696, 378);
            viewStaff.TabIndex = 2;
            viewStaff.Text = "View Staff";
            // 
            // showBtn
            // 
            showBtn.Location = new Point(292, 54);
            showBtn.Name = "showBtn";
            showBtn.Size = new Size(75, 23);
            showBtn.TabIndex = 4;
            showBtn.Text = "Show";
            showBtn.UseVisualStyleBackColor = true;
            showBtn.Click += showBtn_Click;
            // 
            // viewByIdPnl
            // 
            viewByIdPnl.Controls.Add(idBoxView);
            viewByIdPnl.Controls.Add(rollNoLblInView);
            viewByIdPnl.Controls.Add(label1);
            viewByIdPnl.Location = new Point(177, 42);
            viewByIdPnl.Name = "viewByIdPnl";
            viewByIdPnl.Size = new Size(233, 40);
            viewByIdPnl.TabIndex = 3;
            viewByIdPnl.Visible = false;
            // 
            // idBoxView
            // 
            idBoxView.Location = new Point(105, 8);
            idBoxView.Name = "idBoxView";
            idBoxView.Size = new Size(100, 23);
            idBoxView.TabIndex = 2;
            // 
            // rollNoLblInView
            // 
            rollNoLblInView.AutoSize = true;
            rollNoLblInView.ForeColor = Color.WhiteSmoke;
            rollNoLblInView.Location = new Point(42, 11);
            rollNoLblInView.Name = "rollNoLblInView";
            rollNoLblInView.Size = new Size(48, 15);
            rollNoLblInView.TabIndex = 1;
            rollNoLblInView.Text = "Staff ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 23);
            label1.Name = "label1";
            label1.Size = new Size(0, 15);
            label1.TabIndex = 0;
            // 
            // viewByDept
            // 
            viewByDept.Controls.Add(deptInViewBox);
            viewByDept.Location = new Point(270, 45);
            viewByDept.Name = "viewByDept";
            viewByDept.Size = new Size(121, 35);
            viewByDept.TabIndex = 3;
            viewByDept.Visible = false;
            // 
            // deptInViewBox
            // 
            deptInViewBox.DropDownStyle = ComboBoxStyle.DropDownList;
            deptInViewBox.FormattingEnabled = true;
            deptInViewBox.Items.AddRange(new object[] { "Computer", "Software", "Electrical", "Social Sciences", "BBA" });
            deptInViewBox.Location = new Point(0, 12);
            deptInViewBox.Name = "deptInViewBox";
            deptInViewBox.Size = new Size(121, 23);
            deptInViewBox.TabIndex = 0;
            // 
            // viewStaffBox
            // 
            viewStaffBox.DropDownStyle = ComboBoxStyle.DropDownList;
            viewStaffBox.FormattingEnabled = true;
            viewStaffBox.Items.AddRange(new object[] { "View All Staff", "View By Staff Id" });
            viewStaffBox.Location = new Point(270, 13);
            viewStaffBox.Name = "viewStaffBox";
            viewStaffBox.Size = new Size(121, 23);
            viewStaffBox.TabIndex = 2;
            viewStaffBox.SelectedIndexChanged += viewStaffBox_SelectedIndexChanged;
            // 
            // viewStaffGrid
            // 
            viewStaffGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            viewStaffGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            viewStaffGrid.Location = new Point(13, 114);
            viewStaffGrid.Name = "viewStaffGrid";
            viewStaffGrid.RowTemplate.Height = 25;
            viewStaffGrid.Size = new Size(670, 185);
            viewStaffGrid.TabIndex = 0;
            // 
            // editEmpTab
            // 
            editEmpTab.BackColor = Color.FromArgb(30, 30, 30);
            editEmpTab.Controls.Add(updateBtnEdit);
            editEmpTab.Controls.Add(addressLblInEdit);
            editEmpTab.Controls.Add(contactLblInEdit);
            editEmpTab.Controls.Add(addressBoxEditStaff);
            editEmpTab.Controls.Add(contactBoxEditStaff);
            editEmpTab.Controls.Add(passBoxEditStaff);
            editEmpTab.Controls.Add(lastNameEditLbl);
            editEmpTab.Controls.Add(nameBoxEditStaff);
            editEmpTab.Controls.Add(fNameLblEdit);
            editEmpTab.Controls.Add(enterBtnEdit);
            editEmpTab.Controls.Add(idBoxEditStaff);
            editEmpTab.Controls.Add(rollNoLblInEdit);
            editEmpTab.Location = new Point(4, 24);
            editEmpTab.Name = "editEmpTab";
            editEmpTab.Padding = new Padding(10);
            editEmpTab.Size = new Size(696, 378);
            editEmpTab.TabIndex = 3;
            editEmpTab.Text = "Edit Staff";
            // 
            // updateBtnEdit
            // 
            updateBtnEdit.ForeColor = Color.Black;
            updateBtnEdit.Location = new Point(370, 269);
            updateBtnEdit.Name = "updateBtnEdit";
            updateBtnEdit.Size = new Size(203, 45);
            updateBtnEdit.TabIndex = 14;
            updateBtnEdit.Text = "Update";
            updateBtnEdit.UseVisualStyleBackColor = true;
            updateBtnEdit.Click += updateBtnEdit_Click;
            // 
            // addressLblInEdit
            // 
            addressLblInEdit.AutoSize = true;
            addressLblInEdit.Location = new Point(360, 166);
            addressLblInEdit.Name = "addressLblInEdit";
            addressLblInEdit.Size = new Size(52, 15);
            addressLblInEdit.TabIndex = 10;
            addressLblInEdit.Text = "Address:";
            // 
            // contactLblInEdit
            // 
            contactLblInEdit.AutoSize = true;
            contactLblInEdit.Location = new Point(360, 106);
            contactLblInEdit.Name = "contactLblInEdit";
            contactLblInEdit.Size = new Size(71, 15);
            contactLblInEdit.TabIndex = 9;
            contactLblInEdit.Text = "Contact No:";
            // 
            // addressBoxEditStaff
            // 
            addressBoxEditStaff.Location = new Point(433, 141);
            addressBoxEditStaff.Multiline = true;
            addressBoxEditStaff.Name = "addressBoxEditStaff";
            addressBoxEditStaff.Size = new Size(139, 68);
            addressBoxEditStaff.TabIndex = 8;
            // 
            // contactBoxEditStaff
            // 
            contactBoxEditStaff.Location = new Point(433, 103);
            contactBoxEditStaff.Name = "contactBoxEditStaff";
            contactBoxEditStaff.Size = new Size(139, 23);
            contactBoxEditStaff.TabIndex = 7;
            // 
            // passBoxEditStaff
            // 
            passBoxEditStaff.Location = new Point(433, 65);
            passBoxEditStaff.Name = "passBoxEditStaff";
            passBoxEditStaff.Size = new Size(139, 23);
            passBoxEditStaff.TabIndex = 6;
            // 
            // lastNameEditLbl
            // 
            lastNameEditLbl.AutoSize = true;
            lastNameEditLbl.Location = new Point(360, 68);
            lastNameEditLbl.Name = "lastNameEditLbl";
            lastNameEditLbl.Size = new Size(57, 15);
            lastNameEditLbl.TabIndex = 5;
            lastNameEditLbl.Text = "Password";
            // 
            // nameBoxEditStaff
            // 
            nameBoxEditStaff.Location = new Point(433, 23);
            nameBoxEditStaff.Name = "nameBoxEditStaff";
            nameBoxEditStaff.Size = new Size(139, 23);
            nameBoxEditStaff.TabIndex = 4;
            // 
            // fNameLblEdit
            // 
            fNameLblEdit.AutoSize = true;
            fNameLblEdit.Location = new Point(360, 26);
            fNameLblEdit.Name = "fNameLblEdit";
            fNameLblEdit.Size = new Size(42, 15);
            fNameLblEdit.TabIndex = 3;
            fNameLblEdit.Text = "Name:";
            // 
            // enterBtnEdit
            // 
            enterBtnEdit.ForeColor = Color.Black;
            enterBtnEdit.Location = new Point(116, 141);
            enterBtnEdit.Name = "enterBtnEdit";
            enterBtnEdit.Size = new Size(121, 28);
            enterBtnEdit.TabIndex = 2;
            enterBtnEdit.Text = "Enter";
            enterBtnEdit.UseVisualStyleBackColor = true;
            enterBtnEdit.Click += enterBtnEdit_Click;
            // 
            // idBoxEditStaff
            // 
            idBoxEditStaff.Location = new Point(116, 99);
            idBoxEditStaff.Multiline = true;
            idBoxEditStaff.Name = "idBoxEditStaff";
            idBoxEditStaff.Size = new Size(137, 27);
            idBoxEditStaff.TabIndex = 1;
            // 
            // rollNoLblInEdit
            // 
            rollNoLblInEdit.AutoSize = true;
            rollNoLblInEdit.Location = new Point(61, 102);
            rollNoLblInEdit.Name = "rollNoLblInEdit";
            rollNoLblInEdit.Size = new Size(44, 15);
            rollNoLblInEdit.TabIndex = 0;
            rollNoLblInEdit.Text = "Staff Id";
            // 
            // assTaskAdmin
            // 
            assTaskAdmin.BackColor = Color.FromArgb(30, 30, 30);
            assTaskAdmin.Controls.Add(taskNameBox);
            assTaskAdmin.Controls.Add(dateBoxAssign);
            assTaskAdmin.Controls.Add(QualificationLblTchEdit);
            assTaskAdmin.Controls.Add(assignBtnAdmin);
            assTaskAdmin.Controls.Add(idBoxAssign);
            assTaskAdmin.Controls.Add(tIdLbl);
            assTaskAdmin.Controls.Add(salaryLblEdit);
            assTaskAdmin.Location = new Point(4, 24);
            assTaskAdmin.Name = "assTaskAdmin";
            assTaskAdmin.Size = new Size(696, 378);
            assTaskAdmin.TabIndex = 4;
            assTaskAdmin.Text = "Assign Task";
            // 
            // taskNameBox
            // 
            taskNameBox.Location = new Point(437, 92);
            taskNameBox.Name = "taskNameBox";
            taskNameBox.Size = new Size(205, 23);
            taskNameBox.TabIndex = 33;
            // 
            // dateBoxAssign
            // 
            dateBoxAssign.Location = new Point(437, 135);
            dateBoxAssign.Name = "dateBoxAssign";
            dateBoxAssign.Size = new Size(205, 23);
            dateBoxAssign.TabIndex = 32;
            // 
            // QualificationLblTchEdit
            // 
            QualificationLblTchEdit.AutoSize = true;
            QualificationLblTchEdit.Location = new Point(357, 97);
            QualificationLblTchEdit.Name = "QualificationLblTchEdit";
            QualificationLblTchEdit.Size = new Size(32, 15);
            QualificationLblTchEdit.TabIndex = 30;
            QualificationLblTchEdit.Text = "Task:";
            // 
            // assignBtnAdmin
            // 
            assignBtnAdmin.ForeColor = Color.Black;
            assignBtnAdmin.Location = new Point(238, 273);
            assignBtnAdmin.Name = "assignBtnAdmin";
            assignBtnAdmin.Size = new Size(236, 45);
            assignBtnAdmin.TabIndex = 29;
            assignBtnAdmin.Text = "Assign";
            assignBtnAdmin.UseVisualStyleBackColor = true;
            assignBtnAdmin.Click += assignBtnAdmin_Click;
            // 
            // idBoxAssign
            // 
            idBoxAssign.Location = new Point(193, 114);
            idBoxAssign.Multiline = true;
            idBoxAssign.Name = "idBoxAssign";
            idBoxAssign.Size = new Size(137, 27);
            idBoxAssign.TabIndex = 16;
            // 
            // tIdLbl
            // 
            tIdLbl.AutoSize = true;
            tIdLbl.Location = new Point(118, 121);
            tIdLbl.Name = "tIdLbl";
            tIdLbl.Size = new Size(48, 15);
            tIdLbl.TabIndex = 15;
            tIdLbl.Text = "Staff ID:";
            // 
            // salaryLblEdit
            // 
            salaryLblEdit.AutoSize = true;
            salaryLblEdit.Location = new Point(357, 138);
            salaryLblEdit.Name = "salaryLblEdit";
            salaryLblEdit.Size = new Size(58, 15);
            salaryLblEdit.TabIndex = 20;
            salaryLblEdit.Text = "Due Date:";
            // 
            // reportTab
            // 
            reportTab.BackColor = Color.FromArgb(30, 30, 30);
            reportTab.Controls.Add(genRepBtn);
            reportTab.Controls.Add(label5);
            reportTab.Controls.Add(label4);
            reportTab.Controls.Add(dateBoxToRep);
            reportTab.Controls.Add(dateBoxFromRep);
            reportTab.Location = new Point(4, 24);
            reportTab.Name = "reportTab";
            reportTab.Size = new Size(696, 378);
            reportTab.TabIndex = 8;
            reportTab.Text = "Generate Report";
            // 
            // genRepBtn
            // 
            genRepBtn.ForeColor = Color.Black;
            genRepBtn.Location = new Point(234, 233);
            genRepBtn.Name = "genRepBtn";
            genRepBtn.Size = new Size(231, 57);
            genRepBtn.TabIndex = 4;
            genRepBtn.Text = "Generate Report";
            genRepBtn.UseVisualStyleBackColor = true;
            genRepBtn.Click += genRepBtn_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(377, 148);
            label5.Name = "label5";
            label5.Size = new Size(22, 15);
            label5.TabIndex = 3;
            label5.Text = "To:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(93, 148);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 2;
            label4.Text = "From:";
            // 
            // dateBoxToRep
            // 
            dateBoxToRep.Location = new Point(403, 142);
            dateBoxToRep.Name = "dateBoxToRep";
            dateBoxToRep.Size = new Size(200, 23);
            dateBoxToRep.TabIndex = 1;
            // 
            // dateBoxFromRep
            // 
            dateBoxFromRep.Location = new Point(137, 142);
            dateBoxFromRep.Name = "dateBoxFromRep";
            dateBoxFromRep.Size = new Size(207, 23);
            dateBoxFromRep.TabIndex = 0;
            // 
            // salTab
            // 
            salTab.BackColor = Color.FromArgb(30, 30, 30);
            salTab.Controls.Add(paySalBtn);
            salTab.Controls.Add(label13);
            salTab.Controls.Add(amountBoxSal);
            salTab.Controls.Add(idBoxSal);
            salTab.Controls.Add(label12);
            salTab.Location = new Point(4, 24);
            salTab.Name = "salTab";
            salTab.Size = new Size(696, 378);
            salTab.TabIndex = 9;
            salTab.Text = "Pay Salary";
            // 
            // paySalBtn
            // 
            paySalBtn.ForeColor = Color.Black;
            paySalBtn.Location = new Point(230, 239);
            paySalBtn.Name = "paySalBtn";
            paySalBtn.Size = new Size(236, 45);
            paySalBtn.TabIndex = 30;
            paySalBtn.Text = "Pay";
            paySalBtn.UseVisualStyleBackColor = true;
            paySalBtn.Click += paySalBtn_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(230, 167);
            label13.Name = "label13";
            label13.Size = new Size(54, 15);
            label13.TabIndex = 5;
            label13.Text = "Amount:";
            // 
            // amountBoxSal
            // 
            amountBoxSal.Location = new Point(285, 162);
            amountBoxSal.Multiline = true;
            amountBoxSal.Name = "amountBoxSal";
            amountBoxSal.Size = new Size(137, 27);
            amountBoxSal.TabIndex = 4;
            // 
            // idBoxSal
            // 
            idBoxSal.Location = new Point(285, 119);
            idBoxSal.Multiline = true;
            idBoxSal.Name = "idBoxSal";
            idBoxSal.Size = new Size(137, 27);
            idBoxSal.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(235, 124);
            label12.Name = "label12";
            label12.Size = new Size(47, 15);
            label12.TabIndex = 2;
            label12.Text = "Staff Id:";
            // 
            // logoutLBl
            // 
            logoutLBl.AutoSize = true;
            logoutLBl.Cursor = Cursors.Hand;
            logoutLBl.ForeColor = Color.FromArgb(0, 192, 192);
            logoutLBl.Location = new Point(709, 76);
            logoutLBl.Name = "logoutLBl";
            logoutLBl.Size = new Size(45, 15);
            logoutLBl.TabIndex = 6;
            logoutLBl.Text = "Logout";
            logoutLBl.Click += logoutLBl_Click;
            // 
            // logOutImage
            // 
            logOutImage.BackColor = Color.Transparent;
            logOutImage.Cursor = Cursors.Hand;
            logOutImage.Image = (Image)resources.GetObject("logOutImage.Image");
            logOutImage.Location = new Point(700, 25);
            logOutImage.Name = "logOutImage";
            logOutImage.Size = new Size(54, 48);
            logOutImage.TabIndex = 5;
            logOutImage.TabStop = false;
            logOutImage.Click += logOutImage_Click;
            // 
            // errorProviderContactTch
            // 
            errorProviderContactTch.ContainerControl = this;
            // 
            // notifyIcon1
            // 
            notifyIcon1.BalloonTipText = "Please enter only numbers";
            notifyIcon1.BalloonTipTitle = "Invalid Input";
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // adminForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(35, 35, 35);
            ClientSize = new Size(804, 641);
            Controls.Add(logoutLBl);
            Controls.Add(logOutImage);
            Controls.Add(adminTAB);
            ForeColor = Color.White;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "adminForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HM Medical Complex | Admin Form";
            adminTAB.ResumeLayout(false);
            viewProfAdminTab.ResumeLayout(false);
            viewProfAdminTab.PerformLayout();
            addEmp.ResumeLayout(false);
            addEmp.PerformLayout();
            viewStaff.ResumeLayout(false);
            viewByIdPnl.ResumeLayout(false);
            viewByIdPnl.PerformLayout();
            viewByDept.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)viewStaffGrid).EndInit();
            editEmpTab.ResumeLayout(false);
            editEmpTab.PerformLayout();
            assTaskAdmin.ResumeLayout(false);
            assTaskAdmin.PerformLayout();
            reportTab.ResumeLayout(false);
            reportTab.PerformLayout();
            salTab.ResumeLayout(false);
            salTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logOutImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProviderContactTch).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl adminTAB;
        private TabPage addEmp;
        private TabPage viewStaff;
        private TabPage editEmpTab;
        private TabPage assTaskAdmin;
        private DataGridView viewStaffGrid;
        private Panel viewByDept;
        private ComboBox deptInViewBox;
        private ComboBox viewStaffBox;
        private Panel viewByIdPnl;
        private Label label1;
        private TextBox idBoxView;
        private Label rollNoLblInView;
        private Button showBtn;
        private Label addressLblInEdit;
        private Label contactLblInEdit;
        private TextBox addressBoxEditStaff;
        private TextBox contactBoxEditStaff;
        private TextBox passBoxEditStaff;
        private Label lastNameEditLbl;
        private TextBox nameBoxEditStaff;
        private Label fNameLblEdit;
        private Button enterBtnEdit;
        private TextBox idBoxEditStaff;
        private Label rollNoLblInEdit;
        private Button updateBtnEdit;
        private TextBox nameBoxStaff;
        private Label addressLblTch;
        private Label label3;
        private TextBox addressBoxStaff;
        private TextBox contactBoxStaff;
        private ComboBox jobBoxStaff;
        private Label JobTitleLblAdmin;
        private Button addBtnStaff;
        private Button assignBtnAdmin;
        private TextBox idBoxAssign;
        private Label tIdLbl;
        private TextBox textBox4;
        private Label salaryLblEdit;
        private Label QualificationLblTchEdit;
        private Label logoutLBl;
        private PictureBox logOutImage;
        private ErrorProvider errorProviderContactTch;
        private NotifyIcon notifyIcon1;
        private ToolTip toolTip1;
        private TabPage viewProfAdminTab;
        private TextBox textBox1;
        private TextBox cnicBoxProf;
        private Label salaryLbl;
        private TextBox AdressStdBox;
        private Label label2;
        private TextBox QualificationStdBox;
        private Label label6;
        private Label label7;
        private TextBox ContactStdBox;
        private Label label9;
        private TextBox LNameStdBox;
        private Label label10;
        private TextBox FNameStdBox;
        private Label label11;
        private DateTimePicker dateBoxAssign;
        private TextBox taskNameBox;
        private TabPage reportTab;
        private DateTimePicker dateBoxFromRep;
        private Label label4;
        private DateTimePicker dateBoxToRep;
        private Label label5;
        private Button genRepBtn;
        private TabPage salTab;
        private DateTimePicker dateTimePicker1;
        private TextBox idBoxSal;
        private Label label12;
        private Button paySalBtn;
        private Label label13;
        private TextBox amountBoxSal;
        private Label fNameLblTch;
        private TextBox cnicBoxStaff;
        private Label label8;
        private Label label14;
        private TextBox emailBoxStaff;
    }
}