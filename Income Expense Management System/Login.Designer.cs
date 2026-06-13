namespace Income_Expense_Management_System
{
    partial class Login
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            label9 = new Label();
            txtUsername = new TextBox();
            label1 = new Label();
            txtPsswrd = new TextBox();
            btnLogin = new Guna.UI2.WinForms.Guna2Button();
            pictureBox2 = new PictureBox();
            pboxCancel = new PictureBox();
            panel1 = new Panel();
            btnRegister = new Guna.UI2.WinForms.Guna2Button();
            label4 = new Label();
            label2 = new Label();
            label16 = new Label();
            label3 = new Label();
            chkHidepsswd = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pboxCancel).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(24, 128);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(99, 28);
            label9.TabIndex = 83;
            label9.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(24, 165);
            txtUsername.Margin = new Padding(2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(297, 27);
            txtUsername.TabIndex = 82;
            txtUsername.Text = "safa";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(24, 210);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(93, 28);
            label1.TabIndex = 85;
            label1.Text = "Password";
            // 
            // txtPsswrd
            // 
            txtPsswrd.Location = new Point(24, 248);
            txtPsswrd.Margin = new Padding(2);
            txtPsswrd.Name = "txtPsswrd";
            txtPsswrd.Size = new Size(297, 27);
            txtPsswrd.TabIndex = 84;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(10, 112, 117);
            btnLogin.CustomizableEdges = customizableEdges1;
            btnLogin.DisabledState.BorderColor = Color.DarkGray;
            btnLogin.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogin.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogin.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogin.FillColor = Color.Empty;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(24, 348);
            btnLogin.Margin = new Padding(2);
            btnLogin.Name = "btnLogin";
            btnLogin.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnLogin.Size = new Size(120, 47);
            btnLogin.TabIndex = 86;
            btnLogin.Text = "LOGIN";
            btnLogin.Click += btnLogin_Click;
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
            // pboxCancel
            // 
            pboxCancel.Image = (Image)resources.GetObject("pboxCancel.Image");
            pboxCancel.Location = new Point(301, 11);
            pboxCancel.Margin = new Padding(2);
            pboxCancel.Name = "pboxCancel";
            pboxCancel.Size = new Size(24, 24);
            pboxCancel.SizeMode = PictureBoxSizeMode.Zoom;
            pboxCancel.TabIndex = 90;
            pboxCancel.TabStop = false;
            pboxCancel.Click += pboxCancel_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(3, 47, 48);
            panel1.Controls.Add(btnRegister);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(pboxCancel);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(label16);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(348, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(336, 501);
            panel1.TabIndex = 91;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(10, 112, 117);
            btnRegister.CustomizableEdges = customizableEdges3;
            btnRegister.DisabledState.BorderColor = Color.DarkGray;
            btnRegister.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRegister.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRegister.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRegister.FillColor = Color.Empty;
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(78, 425);
            btnRegister.Margin = new Padding(2);
            btnRegister.Name = "btnRegister";
            btnRegister.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnRegister.Size = new Size(184, 47);
            btnRegister.TabIndex = 94;
            btnRegister.Text = "REGISTER NOW";
            btnRegister.Click += btnRegister_Click;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(92, 394);
            label4.Name = "label4";
            label4.Size = new Size(159, 29);
            label4.TabIndex = 94;
            label4.Text = "Not Registered Yet!";
            // 
            // label2
            // 
            label2.ForeColor = Color.White;
            label2.Location = new Point(78, 248);
            label2.Name = "label2";
            label2.Size = new Size(198, 25);
            label2.TabIndex = 91;
            label2.Text = "Income and Expense Tracker";
            // 
            // label16
            // 
            label16.Font = new Font("Microsoft Sans Serif", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Transparent;
            label16.Location = new Point(106, 207);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(145, 31);
            label16.TabIndex = 81;
            label16.Text = "PaisaPilot";
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(24, 55);
            label3.Name = "label3";
            label3.Size = new Size(104, 38);
            label3.TabIndex = 92;
            label3.Text = "SIGN IN";
            // 
            // chkHidepsswd
            // 
            chkHidepsswd.AutoSize = true;
            chkHidepsswd.Location = new Point(189, 280);
            chkHidepsswd.Name = "chkHidepsswd";
            chkHidepsswd.Size = new Size(132, 24);
            chkHidepsswd.TabIndex = 93;
            chkHidepsswd.Text = "Show Password";
            chkHidepsswd.UseVisualStyleBackColor = true;
            chkHidepsswd.CheckedChanged += chkHidepsswd_CheckedChanged;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(684, 501);
            Controls.Add(chkHidepsswd);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(btnLogin);
            Controls.Add(label1);
            Controls.Add(txtPsswrd);
            Controls.Add(label9);
            Controls.Add(txtUsername);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pboxCancel).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label9;
        private TextBox txtUsername;
        private Label label1;
        private TextBox txtPsswrd;
        private Guna.UI2.WinForms.Guna2Button btnLogin;
        private PictureBox pictureBox8;
        private PictureBox pictureBox2;
        private PictureBox pboxCancel;
        private Panel panel1;
        private Label label16;
        private Label label2;
        private Label label3;
        private CheckBox chkHidepsswd;
        private Label label4;
        private Guna.UI2.WinForms.Guna2Button btnRegister;
    }
}