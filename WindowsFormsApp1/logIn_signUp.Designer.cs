namespace WindowsFormsApp1
{
    partial class logIn_signUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(logIn_signUp));
            this.logInbutton = new System.Windows.Forms.Button();
            this.signUpbutton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // logInbutton
            // 
            this.logInbutton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.logInbutton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.logInbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logInbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logInbutton.ForeColor = System.Drawing.Color.Brown;
            this.logInbutton.Location = new System.Drawing.Point(524, 254);
            this.logInbutton.Name = "logInbutton";
            this.logInbutton.Size = new System.Drawing.Size(160, 52);
            this.logInbutton.TabIndex = 0;
            this.logInbutton.Text = "LogIn\r\n";
            this.logInbutton.UseVisualStyleBackColor = false;
            this.logInbutton.Click += new System.EventHandler(this.logInbutton_Click);
            // 
            // signUpbutton
            // 
            this.signUpbutton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.signUpbutton.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.signUpbutton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.signUpbutton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signUpbutton.ForeColor = System.Drawing.Color.Brown;
            this.signUpbutton.Location = new System.Drawing.Point(524, 378);
            this.signUpbutton.Name = "signUpbutton";
            this.signUpbutton.Size = new System.Drawing.Size(160, 55);
            this.signUpbutton.TabIndex = 0;
            this.signUpbutton.Text = "SignUp\r\n";
            this.signUpbutton.UseVisualStyleBackColor = false;
            this.signUpbutton.Click += new System.EventHandler(this.signUpbutton_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Calibri", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Brown;
            this.label1.Location = new System.Drawing.Point(438, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(541, 70);
            this.label1.TabIndex = 3;
            this.label1.Text = "Welcome to your trusted E-Commerce store !\r\n\r\n";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Cinzel Black", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkRed;
            this.label2.Location = new System.Drawing.Point(492, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(384, 97);
            this.label2.TabIndex = 4;
            this.label2.Text = "DEMURE\r\n";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // logIn_signUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 22F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(978, 495);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.signUpbutton);
            this.Controls.Add(this.logInbutton);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "logIn_signUp";
            this.Text = "loginSignup";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.logIn_signUp_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button logInbutton;
        private System.Windows.Forms.Button signUpbutton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;

    }
}

