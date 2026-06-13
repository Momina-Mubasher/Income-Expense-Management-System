namespace Income_Expense_Management_System
{
    partial class ViewExpenses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewExpenses));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pboxCancel = new PictureBox();
            label9 = new Label();
            txtExpense = new TextBox();
            label16 = new Label();
            label12 = new Label();
            cmbcategory = new ComboBox();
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
            dgvExpenses = new Guna.UI2.WinForms.Guna2DataGridView();
            btnDeletecategory = new Button();
            label10 = new Label();
            txtAmount = new TextBox();
            btnEdit = new Button();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)pboxCancel).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox6).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // pboxCancel
            // 
            pboxCancel.Image = (Image)resources.GetObject("pboxCancel.Image");
            pboxCancel.Location = new Point(1289, 11);
            pboxCancel.Margin = new Padding(2);
            pboxCancel.Name = "pboxCancel";
            pboxCancel.Size = new Size(30, 28);
            pboxCancel.SizeMode = PictureBoxSizeMode.Zoom;
            pboxCancel.TabIndex = 87;
            pboxCancel.TabStop = false;
            pboxCancel.Click += pboxCancel_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Black;
            label9.Location = new Point(499, 84);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(151, 28);
            label9.TabIndex = 89;
            label9.Text = "Expense Name";
            // 
            // txtExpense
            // 
            txtExpense.Location = new Point(480, 122);
            txtExpense.Margin = new Padding(2);
            txtExpense.Name = "txtExpense";
            txtExpense.Size = new Size(194, 27);
            txtExpense.TabIndex = 88;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.Black;
            label16.Location = new Point(317, 30);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(274, 39);
            label16.TabIndex = 92;
            label16.Text = "View Expenses ";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.Black;
            label12.Location = new Point(798, 84);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(112, 28);
            label12.TabIndex = 91;
            label12.Text = "Categories";
            // 
            // cmbcategory
            // 
            cmbcategory.FormattingEnabled = true;
            cmbcategory.Items.AddRange(new object[] { "Food", "Transport", "Shopping", "Rent", "Bills", "Education", "Health", "Entertainment", "Other" });
            cmbcategory.Location = new Point(798, 122);
            cmbcategory.Margin = new Padding(2);
            cmbcategory.Name = "cmbcategory";
            cmbcategory.Size = new Size(210, 28);
            cmbcategory.TabIndex = 90;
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
            // 
            // label39
            // 
            label39.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label39.ForeColor = Color.White;
            label39.Location = new Point(66, 146);
            label39.Name = "label39";
            label39.Size = new Size(91, 21);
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
            pictureBox8.Location = new Point(9, 712);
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
            lblViewExpense.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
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
            lblIncome.Font = new Font("Segoe UI", 13.8F);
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
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(3, 47, 48);
            dgvExpenses.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvExpenses.BackgroundColor = Color.FromArgb(3, 47, 48);
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(3, 47, 48);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.LightCyan;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvExpenses.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvExpenses.ColumnHeadersHeight = 45;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(3, 47, 48);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.SelectionBackColor = Color.LightCyan;
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(3, 47, 48);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvExpenses.DefaultCellStyle = dataGridViewCellStyle6;
            dgvExpenses.GridColor = Color.White;
            dgvExpenses.Location = new Point(275, 294);
            dgvExpenses.Margin = new Padding(2);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersVisible = false;
            dgvExpenses.RowHeadersWidth = 62;
            dgvExpenses.RowTemplate.Height = 35;
            dgvExpenses.Size = new Size(1059, 476);
            dgvExpenses.TabIndex = 112;
            dgvExpenses.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.GreenSea;
            dgvExpenses.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(3, 47, 48);
            dgvExpenses.ThemeStyle.AlternatingRowsStyle.Font = null;
            dgvExpenses.ThemeStyle.AlternatingRowsStyle.ForeColor = Color.Empty;
            dgvExpenses.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = Color.Empty;
            dgvExpenses.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = Color.Empty;
            dgvExpenses.ThemeStyle.BackColor = Color.FromArgb(3, 47, 48);
            dgvExpenses.ThemeStyle.GridColor = Color.White;
            dgvExpenses.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(3, 47, 48);
            dgvExpenses.ThemeStyle.HeaderStyle.BorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvExpenses.ThemeStyle.HeaderStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvExpenses.ThemeStyle.HeaderStyle.ForeColor = Color.LightCyan;
            dgvExpenses.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvExpenses.ThemeStyle.HeaderStyle.Height = 45;
            dgvExpenses.ThemeStyle.ReadOnly = true;
            dgvExpenses.ThemeStyle.RowsStyle.BackColor = Color.FromArgb(3, 47, 48);
            dgvExpenses.ThemeStyle.RowsStyle.BorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvExpenses.ThemeStyle.RowsStyle.Font = new Font("Segoe UI", 10F);
            dgvExpenses.ThemeStyle.RowsStyle.ForeColor = Color.White;
            dgvExpenses.ThemeStyle.RowsStyle.Height = 35;
            dgvExpenses.ThemeStyle.RowsStyle.SelectionBackColor = Color.LightCyan;
            dgvExpenses.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(3, 47, 48);
            // 
            // btnDeletecategory
            // 
            btnDeletecategory.BackColor = Color.FromArgb(10, 112, 117);
            btnDeletecategory.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDeletecategory.ForeColor = Color.White;
            btnDeletecategory.Location = new Point(944, 169);
            btnDeletecategory.Name = "btnDeletecategory";
            btnDeletecategory.Size = new Size(121, 52);
            btnDeletecategory.TabIndex = 114;
            btnDeletecategory.Text = "Delete";
            btnDeletecategory.UseVisualStyleBackColor = false;
            btnDeletecategory.Click += btnDeletecategory_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(499, 152);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(88, 28);
            label10.TabIndex = 121;
            label10.Text = "Amount";
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 10.2F);
            txtAmount.Location = new Point(499, 183);
            txtAmount.Margin = new Padding(2);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(175, 30);
            txtAmount.TabIndex = 120;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(10, 112, 117);
            btnEdit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(789, 169);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(121, 52);
            btnEdit.TabIndex = 119;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(10, 112, 117);
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(1100, 169);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(121, 52);
            btnSave.TabIndex = 122;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // ViewExpenses
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1330, 770);
            Controls.Add(btnSave);
            Controls.Add(label10);
            Controls.Add(txtAmount);
            Controls.Add(btnEdit);
            Controls.Add(btnDeletecategory);
            Controls.Add(dgvExpenses);
            Controls.Add(panel1);
            Controls.Add(pboxCancel);
            Controls.Add(label9);
            Controls.Add(txtExpense);
            Controls.Add(label16);
            Controls.Add(label12);
            Controls.Add(cmbcategory);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(2);
            Name = "ViewExpenses";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ViewExpenses";
            ((System.ComponentModel.ISupportInitialize)pboxCancel).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox6).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox8).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox7).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox pboxCancel;
        private Label label9;
        private TextBox txtExpense;
        private Label label16;
        private Label label12;
        private ComboBox cmbcategory;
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
        private Guna.UI2.WinForms.Guna2DataGridView dgvExpenses;
        private Button btnDeletecategory;
        private Label label10;
        private TextBox txtAmount;
        private Button btnEdit;
        private Button btnSave;
    }
}