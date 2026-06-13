namespace Income_Expense_Management_System
{
    partial class Income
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Income));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pboxcancel = new PictureBox();
            label16 = new Label();
            panel2 = new Panel();
            lblTotalIncome = new Label();
            label15 = new Label();
            btnsave = new Guna.UI2.WinForms.Guna2Button();
            label13 = new Label();
            dtpDate = new DateTimePicker();
            label12 = new Label();
            cbmCategory = new ComboBox();
            label11 = new Label();
            label10 = new Label();
            txtAmount = new TextBox();
            label9 = new Label();
            txtIncome = new TextBox();
            txtDescription = new TextBox();
            panel1 = new Panel();
            btnLogout = new Guna.UI2.WinForms.Guna2Button();
            label39 = new Label();
            pictureBox6 = new PictureBox();
            pictureBox8 = new PictureBox();
            pictureBox2 = new PictureBox();
            lblViewIncome = new Label();
            lblViewExpense = new Label();
            pictureBox5 = new PictureBox();
            pictureBox7 = new PictureBox();
            lblDashboard = new Label();
            lblIncome = new Label();
            pictureBox3 = new PictureBox();
            pictureBox4 = new PictureBox();
            lblExpense = new Label();
            ((System.ComponentModel.ISupportInitialize)pboxcancel).BeginInit();
            panel2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // pboxcancel
            // 
            pboxcancel.Image = (Image)resources.GetObject("pboxcancel.Image");
            pboxcancel.Location = new Point(1295, 11);
            pboxcancel.Margin = new Padding(2);
            pboxcancel.Name = "pboxcancel";
            pboxcancel.Size = new Size(24, 22);
            pboxcancel.SizeMode = PictureBoxSizeMode.Zoom;
            pboxcancel.TabIndex = 45;
            pboxcancel.TabStop = false;
            pboxcancel.Click += pboxcancel_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.BackColor = SystemColors.Control;
            label16.Font = new Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(645, 115);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(257, 39);
            label16.TabIndex = 107;
            label16.Text = "Income Details";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(10, 112, 117);
            panel2.Controls.Add(lblTotalIncome);
            panel2.Controls.Add(label15);
            panel2.ForeColor = Color.White;
            panel2.Location = new Point(343, 652);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(315, 90);
            panel2.TabIndex = 106;
            // 
            // lblTotalIncome
            // 
            lblTotalIncome.AutoSize = true;
            lblTotalIncome.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalIncome.ForeColor = Color.White;
            lblTotalIncome.Location = new Point(115, 44);
            lblTotalIncome.Margin = new Padding(2, 0, 2, 0);
            lblTotalIncome.Name = "lblTotalIncome";
            lblTotalIncome.Size = new Size(89, 28);
            lblTotalIncome.TabIndex = 11;
            lblTotalIncome.Text = "00.00RS";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.White;
            label15.Location = new Point(16, 16);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(134, 28);
            label15.TabIndex = 6;
            label15.Text = "Total Income";
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(10, 112, 117);
            btnsave.CustomizableEdges = customizableEdges1;
            btnsave.DisabledState.BorderColor = Color.DarkGray;
            btnsave.DisabledState.CustomBorderColor = Color.DarkGray;
            btnsave.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnsave.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnsave.FillColor = Color.Empty;
            btnsave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsave.ForeColor = Color.White;
            btnsave.Location = new Point(981, 675);
            btnsave.Margin = new Padding(2);
            btnsave.Name = "btnsave";
            btnsave.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnsave.Size = new Size(222, 60);
            btnsave.TabIndex = 108;
            btnsave.Text = "Save Income";
            btnsave.Click += btnsave_Click;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Black;
            label13.Location = new Point(840, 332);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(57, 28);
            label13.TabIndex = 105;
            label13.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 10.2F);
            dtpDate.Format = DateTimePickerFormat.Short;
            dtpDate.Location = new Point(840, 368);
            dtpDate.Margin = new Padding(2);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(210, 30);
            dtpDate.TabIndex = 104;
            dtpDate.Value = new DateTime(2025, 12, 29, 0, 0, 0, 0);
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(837, 200);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(112, 28);
            label12.TabIndex = 103;
            label12.Text = "Categories";
            // 
            // cbmCategory
            // 
            cbmCategory.Font = new Font("Segoe UI", 10.2F);
            cbmCategory.FormattingEnabled = true;
            cbmCategory.Items.AddRange(new object[] { "Salary", "Business", "Freelance", "Investment;", "Bonus", "Gift", "Other" });
            cbmCategory.Location = new Point(840, 242);
            cbmCategory.Margin = new Padding(2);
            cbmCategory.Name = "cbmCategory";
            cbmCategory.Size = new Size(210, 31);
            cbmCategory.TabIndex = 102;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Black;
            label11.Location = new Point(651, 439);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(121, 28);
            label11.TabIndex = 101;
            label11.Text = "Description";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(531, 332);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(88, 28);
            label10.TabIndex = 99;
            label10.Text = "Amount";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 10.2F);
            txtAmount.Location = new Point(531, 368);
            txtAmount.Margin = new Padding(2);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(175, 30);
            txtAmount.TabIndex = 98;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(531, 200);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(143, 28);
            label9.TabIndex = 97;
            label9.Text = "Income Name";
            // 
            // txtIncome
            // 
            txtIncome.Font = new Font("Segoe UI", 10.2F);
            txtIncome.Location = new Point(531, 242);
            txtIncome.Margin = new Padding(2);
            txtIncome.Name = "txtIncome";
            txtIncome.Size = new Size(175, 30);
            txtIncome.TabIndex = 96;
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 10.2F);
            txtDescription.Location = new Point(651, 481);
            txtDescription.Margin = new Padding(2);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(280, 120);
            txtDescription.TabIndex = 100;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(3, 47, 48);
            panel1.Controls.Add(btnLogout);
            panel1.Controls.Add(label39);
            panel1.Controls.Add(pictureBox6);
            panel1.Controls.Add(pictureBox8);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(lblViewIncome);
            panel1.Controls.Add(lblViewExpense);
            panel1.Controls.Add(pictureBox5);
            panel1.Controls.Add(pictureBox7);
            panel1.Controls.Add(lblDashboard);
            panel1.Controls.Add(lblIncome);
            panel1.Controls.Add(pictureBox3);
            panel1.Controls.Add(pictureBox4);
            panel1.Controls.Add(lblExpense);
            panel1.Dock = DockStyle.Left;
            panel1.Font = new Font("Segoe UI", 13.8F);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(276, 770);
            panel1.TabIndex = 111;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(3, 47, 48);
            btnLogout.CustomizableEdges = customizableEdges3;
            btnLogout.DisabledState.BorderColor = Color.DarkGray;
            btnLogout.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogout.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogout.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogout.FillColor = Color.Empty;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(61, 712);
            btnLogout.Margin = new Padding(2);
            btnLogout.Name = "btnLogout";
            btnLogout.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnLogout.Size = new Size(139, 47);
            btnLogout.TabIndex = 112;
            btnLogout.Text = "LOGOUT";
            btnLogout.Click += btnLogout_Click;
            // 
            // label39
            // 
            label39.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label39.ForeColor = Color.White;
            label39.Location = new Point(66, 148);
            label39.Name = "label39";
            label39.Size = new Size(143, 30);
            label39.TabIndex = 110;
            label39.Text = "Welcome";
            // 
            // pictureBox6
            // 
            pictureBox6.Image = (Image)resources.GetObject("pictureBox6.Image");
            pictureBox6.Location = new Point(66, 30);
            pictureBox6.Name = "pictureBox6";
            pictureBox6.Size = new Size(100, 100);
            pictureBox6.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox6.TabIndex = 109;
            pictureBox6.TabStop = false;
            // 
            // pictureBox8
            // 
            pictureBox8.Image = (Image)resources.GetObject("pictureBox8.Image");
            pictureBox8.Location = new Point(9, 714);
            pictureBox8.Margin = new Padding(2);
            pictureBox8.Name = "pictureBox8";
            pictureBox8.Size = new Size(45, 45);
            pictureBox8.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox8.TabIndex = 103;
            pictureBox8.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(10, 232);
            pictureBox2.Margin = new Padding(2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(45, 45);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 90;
            pictureBox2.TabStop = false;
            // 
            // lblViewIncome
            // 
            lblViewIncome.Font = new Font("Segoe UI", 13.8F);
            lblViewIncome.ForeColor = Color.LightCyan;
            lblViewIncome.Location = new Point(59, 426);
            lblViewIncome.Margin = new Padding(2, 0, 2, 0);
            lblViewIncome.Name = "lblViewIncome";
            lblViewIncome.Size = new Size(146, 36);
            lblViewIncome.TabIndex = 102;
            lblViewIncome.Text = "View Income";
            lblViewIncome.Click += lblViewIncome_Click;
            // 
            // lblViewExpense
            // 
            lblViewExpense.Font = new Font("Segoe UI", 13.8F);
            lblViewExpense.ForeColor = Color.LightCyan;
            lblViewExpense.Location = new Point(59, 490);
            lblViewExpense.Margin = new Padding(2, 0, 2, 0);
            lblViewExpense.Name = "lblViewExpense";
            lblViewExpense.Size = new Size(166, 36);
            lblViewExpense.TabIndex = 99;
            lblViewExpense.Text = "View Expense";
            lblViewExpense.Click += lblViewExpense_Click;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(9, 353);
            pictureBox5.Margin = new Padding(2);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(45, 45);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 93;
            pictureBox5.TabStop = false;
            // 
            // pictureBox7
            // 
            pictureBox7.Image = (Image)resources.GetObject("pictureBox7.Image");
            pictureBox7.Location = new Point(9, 481);
            pictureBox7.Margin = new Padding(2);
            pictureBox7.Name = "pictureBox7";
            pictureBox7.Size = new Size(45, 45);
            pictureBox7.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox7.TabIndex = 92;
            pictureBox7.TabStop = false;
            // 
            // lblDashboard
            // 
            lblDashboard.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.LightCyan;
            lblDashboard.Location = new Point(59, 243);
            lblDashboard.Margin = new Padding(2, 0, 2, 0);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(140, 36);
            lblDashboard.TabIndex = 97;
            lblDashboard.Text = "Dashboard";
            lblDashboard.Click += lblDashboard_Click;
            // 
            // lblIncome
            // 
            lblIncome.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncome.ForeColor = Color.LightCyan;
            lblIncome.Location = new Point(59, 301);
            lblIncome.Margin = new Padding(2, 0, 2, 0);
            lblIncome.Name = "lblIncome";
            lblIncome.Size = new Size(140, 36);
            lblIncome.TabIndex = 98;
            lblIncome.Text = "Income";
            lblIncome.Click += lblIncome_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(10, 294);
            pictureBox3.Margin = new Padding(2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(45, 45);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 91;
            pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(9, 417);
            pictureBox4.Margin = new Padding(2);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(45, 45);
            pictureBox4.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox4.TabIndex = 95;
            pictureBox4.TabStop = false;
            // 
            // lblExpense
            // 
            lblExpense.Font = new Font("Segoe UI", 13.8F);
            lblExpense.ForeColor = Color.LightCyan;
            lblExpense.Location = new Point(59, 358);
            lblExpense.Margin = new Padding(2, 0, 2, 0);
            lblExpense.Name = "lblExpense";
            lblExpense.Size = new Size(146, 36);
            lblExpense.TabIndex = 100;
            lblExpense.Text = "Expense";
            lblExpense.Click += lblExpense_Click;
            // 
            // Income
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1330, 770);
            Controls.Add(panel1);
            Controls.Add(label16);
            Controls.Add(panel2);
            Controls.Add(btnsave);
            Controls.Add(label13);
            Controls.Add(dtpDate);
            Controls.Add(label12);
            Controls.Add(cbmCategory);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(txtAmount);
            Controls.Add(label9);
            Controls.Add(txtIncome);
            Controls.Add(txtDescription);
            Controls.Add(pboxcancel);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "Income";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Income";
            ((System.ComponentModel.ISupportInitialize)pboxcancel).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pboxcancel;
        private Label label16;
        private Panel panel2;
        private Label lblTotalIncome;
        private Label label15;
        private Guna.UI2.WinForms.Guna2Button btnsave;
        private Label label13;
        private DateTimePicker dtpDate;
        private Label label12;
        private ComboBox cbmCategory;
        private Label label11;
        private Label label10;
        private TextBox txtAmount;
        private Label label9;
        private TextBox txtIncome;
        private TextBox txtDescription;
        private Panel panel1;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Label label39;
        private PictureBox pictureBox6;
        private PictureBox pictureBox8;
        private PictureBox pictureBox2;
        private Label lblViewIncome;
        private Label lblViewExpense;
        private PictureBox pictureBox5;
        private PictureBox pictureBox7;
        private Label lblDashboard;
        private Label lblIncome;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Label lblExpense;
    }
}