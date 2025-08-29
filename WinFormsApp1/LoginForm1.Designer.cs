using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WinFormsApp1
{

    partial class LoginForm1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm1));
            lblusername = new Label();
            lblpassword = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            lblforgor = new Label();
            btnlogin = new Button();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.BackColor = Color.FromArgb(64, 64, 64);
            lblusername.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblusername.Location = new Point(271, 282);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(73, 17);
            lblusername.TabIndex = 0;
            lblusername.Text = "Username:";
            lblusername.Click += lblusername_Click;
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.BackColor = Color.FromArgb(64, 64, 64);
            lblpassword.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblpassword.Location = new Point(274, 324);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(70, 17);
            lblpassword.TabIndex = 1;
            lblpassword.Text = "Password:";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(371, 276);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(135, 23);
            txtusername.TabIndex = 2;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(371, 323);
            txtpassword.Name = "txtpassword";
            txtpassword.PasswordChar = '*';
            txtpassword.Size = new Size(135, 23);
            txtpassword.TabIndex = 3;
            txtpassword.KeyPress += CheckEnterKeyPress;
            // 
            // lblforgor
            // 
            lblforgor.AutoSize = true;
            lblforgor.Font = new Font("Segoe UI", 8.25F, FontStyle.Underline, GraphicsUnit.Point);
            lblforgor.Location = new Point(435, 349);
            lblforgor.Name = "lblforgor";
            lblforgor.Size = new Size(99, 13);
            lblforgor.TabIndex = 4;
            lblforgor.Text = "Forgot Password?";
            lblforgor.Click += lblforgor_Click;
            lblforgor.MouseHover += lblforgor_MouseHover;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = SystemColors.HotTrack;
            btnlogin.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnlogin.BackgroundImage");
            btnlogin.FlatStyle = FlatStyle.Flat;
            btnlogin.Location = new Point(371, 381);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(119, 36);
            btnlogin.TabIndex = 5;
            btnlogin.Text = "Login";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            btnlogin.Paint += btnlogin_Paint;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (System.Drawing.Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(223, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(386, 149);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox2.Image = (System.Drawing.Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(512, 323);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(22, 23);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            pictureBox2.Click += showpassword_Click;
            pictureBox2.MouseClick += pictureBox2_MouseClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.Silver;
            label1.Location = new Point(55, 164);
            label1.Name = "label1";
            label1.Size = new Size(686, 86);
            label1.TabIndex = 11;
            label1.Text = "HM Medical Complex";
            label1.Click += label1_Click;
            // 
            // LoginForm1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(804, 641);
            Controls.Add(label1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(btnlogin);
            Controls.Add(lblforgor);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(lblpassword);
            Controls.Add(lblusername);
            ForeColor = Color.Black;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "LoginForm1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "HM Medical Complex | Login";
            TransparencyKey = SystemColors.ActiveCaption;
            Load += LoginForm1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblusername;
        private Label lblpassword;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Label lblforgor;
        private Button btnlogin;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label label1;
    }
}