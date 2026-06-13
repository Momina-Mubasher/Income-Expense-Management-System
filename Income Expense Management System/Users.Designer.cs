namespace Income_Expense_Management_System
{
    partial class Users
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Users));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pboxCancel = new PictureBox();
            label2 = new Label();
            btnAdd = new Guna.UI2.WinForms.Guna2Button();
            label1 = new Label();
            txtPhne = new TextBox();
            label9 = new Label();
            txtUsername = new TextBox();
            label16 = new Label();
            label3 = new Label();
            txtPsswrd = new TextBox();
            lblDOB = new Label();
            dtpDOB = new DateTimePicker();
            panel1 = new Panel();
            btnSignin = new Guna.UI2.WinForms.Guna2Button();
            label5 = new Label();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            label7 = new Label();
            btnSignup = new Guna.UI2.WinForms.Guna2Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            ((System.ComponentModel.ISupportInitialize)pboxCancel).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pboxCancel
            // 
            pboxCancel.Image = (Image)resources.GetObject("pboxCancel.Image");
            pboxCancel.Location = new Point(655, 10);
            pboxCancel.Margin = new Padding(2);
            pboxCancel.Name = "pboxCancel";
            pboxCancel.Size = new Size(22, 21);
            pboxCancel.SizeMode = PictureBoxSizeMode.Zoom;
            pboxCancel.TabIndex = 100;
            pboxCancel.TabStop = false;
            pboxCancel.Click += pboxCancel_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label2.Location = new Point(43, 590);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(67, 32);
            label2.TabIndex = 98;
            label2.Text = "Back";
            // 
            // btnAdd
            // 
            btnAdd.BorderRadius = 25;
            btnAdd.CustomizableEdges = customizableEdges1;
            btnAdd.DisabledState.BorderColor = Color.DarkGray;
            btnAdd.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAdd.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAdd.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAdd.FillColor = Color.PaleTurquoise;
            btnAdd.Font = new Font("Segoe UI", 12F);
            btnAdd.ForeColor = Color.DarkOrchid;
            btnAdd.Location = new Point(227, 586);
            btnAdd.Margin = new Padding(2);
            btnAdd.Name = "btnAdd";
            btnAdd.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnAdd.Size = new Size(107, 34);
            btnAdd.TabIndex = 96;
            btnAdd.Text = "Add";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(368, 265);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(67, 28);
            label1.TabIndex = 95;
            label1.Text = "Phone";
            // 
            // txtPhne
            // 
            txtPhne.Location = new Point(368, 295);
            txtPhne.Margin = new Padding(2);
            txtPhne.Name = "txtPhne";
            txtPhne.Size = new Size(273, 27);
            txtPhne.TabIndex = 94;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(368, 118);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(99, 28);
            label9.TabIndex = 93;
            label9.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(368, 148);
            txtUsername.Margin = new Padding(2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(273, 27);
            txtUsername.TabIndex = 92;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(368, 52);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(135, 38);
            label16.TabIndex = 91;
            label16.Text = "REGISTER";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(368, 333);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(93, 28);
            label3.TabIndex = 102;
            label3.Text = "Password";
            // 
            // txtPsswrd
            // 
            txtPsswrd.Location = new Point(368, 363);
            txtPsswrd.Margin = new Padding(2);
            txtPsswrd.Name = "txtPsswrd";
            txtPsswrd.Size = new Size(273, 27);
            txtPsswrd.TabIndex = 101;
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Font = new Font("Segoe UI", 12F);
            lblDOB.ForeColor = Color.Black;
            lblDOB.Location = new Point(368, 189);
            lblDOB.Margin = new Padding(2, 0, 2, 0);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(52, 28);
            lblDOB.TabIndex = 106;
            lblDOB.Text = "DOB";
            // 
            // dtpDOB
            // 
            dtpDOB.Format = DateTimePickerFormat.Short;
            dtpDOB.Location = new Point(368, 219);
            dtpDOB.Margin = new Padding(2);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(273, 27);
            dtpDOB.TabIndex = 107;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(3, 47, 48);
            panel1.Controls.Add(btnSignin);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label7);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(341, 501);
            panel1.TabIndex = 108;
            // 
            // btnSignin
            // 
            btnSignin.BackColor = Color.FromArgb(10, 112, 117);
            btnSignin.CustomizableEdges = customizableEdges3;
            btnSignin.DisabledState.BorderColor = Color.DarkGray;
            btnSignin.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSignin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSignin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSignin.FillColor = Color.Empty;
            btnSignin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignin.ForeColor = Color.White;
            btnSignin.Location = new Point(92, 425);
            btnSignin.Margin = new Padding(2);
            btnSignin.Name = "btnSignin";
            btnSignin.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSignin.Size = new Size(147, 47);
            btnSignin.TabIndex = 94;
            btnSignin.Text = "SIGN IN";
            btnSignin.Click += btnSignin_Click;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(92, 394);
            label5.Name = "label5";
            label5.Size = new Size(159, 29);
            label5.TabIndex = 94;
            label5.Text = "Already Registered!";
            // 
            // label6
            // 
            label6.ForeColor = Color.White;
            label6.Location = new Point(78, 248);
            label6.Name = "label6";
            label6.Size = new Size(198, 25);
            label6.TabIndex = 91;
            label6.Text = "Income and Expense Tracker";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(125, 92);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(100, 100);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 89;
            pictureBox2.TabStop = false;
            // 
            // label7
            // 
            label7.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Transparent;
            label7.Location = new Point(106, 207);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(145, 31);
            label7.TabIndex = 81;
            label7.Text = "PaisaPilot";
            // 
            // btnSignup
            // 
            btnSignup.BackColor = Color.FromArgb(10, 112, 117);
            btnSignup.CustomizableEdges = customizableEdges5;
            btnSignup.DisabledState.BorderColor = Color.DarkGray;
            btnSignup.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSignup.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSignup.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSignup.FillColor = Color.Empty;
            btnSignup.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSignup.ForeColor = Color.White;
            btnSignup.Location = new Point(533, 425);
            btnSignup.Margin = new Padding(2);
            btnSignup.Name = "btnSignup";
            btnSignup.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnSignup.Size = new Size(108, 47);
            btnSignup.TabIndex = 95;
            btnSignup.Text = "SIGNUP";
            btnSignup.Click += btnSignup_Click;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // Users
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(684, 501);
            Controls.Add(btnSignup);
            Controls.Add(panel1);
            Controls.Add(dtpDOB);
            Controls.Add(lblDOB);
            Controls.Add(label3);
            Controls.Add(txtPsswrd);
            Controls.Add(pboxCancel);
            Controls.Add(label2);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            Controls.Add(txtPhne);
            Controls.Add(label9);
            Controls.Add(txtUsername);
            Controls.Add(label16);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "Users";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users";
            ((System.ComponentModel.ISupportInitialize)pboxCancel).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pboxCancel;
        private Label label2;
        private Guna.UI2.WinForms.Guna2Button btnAdd;
        private Label label1;
        private TextBox txtPhne;
        private Label label9;
        private TextBox txtUsername;
        private Label label16;
        private Label label3;
        private TextBox txtPsswrd;
        private Label lblDOB;
        private DateTimePicker dtpDOB;
        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btnSignin;
        private Label label5;
        private Label label6;
        private PictureBox pictureBox2;
        private Label label7;
        private Guna.UI2.WinForms.Guna2Button btnSignup;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
    }
}