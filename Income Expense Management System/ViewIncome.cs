using MongoDB.Bson;
using MongoDB.Driver;


namespace Income_Expense_Management_System
{
    public partial class ViewIncome : Form
    {
        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> incomeCollection;

        string oldIncomeName;
        string oldCategory;
        bool isEditing = false;


        public ViewIncome()
        {
            InitializeComponent();

            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");
            incomeCollection = database.GetCollection<BsonDocument>("income");

            dgvIncomes.AllowUserToAddRows = false;
            SetupGrid();
            LoadIncomeData();
        }

        // 🔹 Grid setup
        private void SetupGrid()
        {
            dgvIncomes.Columns.Clear();
            dgvIncomes.Rows.Clear();

            dgvIncomes.Columns.Add("IncName", "Income Name");
            dgvIncomes.Columns.Add("IncCategory", "Category");
            dgvIncomes.Columns.Add("IncAmount", "Amount");
            dgvIncomes.Columns.Add("IncDate", "Date");
            dgvIncomes.Columns.Add("IncDesc", "Description");
            dgvIncomes.Columns.Add("IncUser", "User");
        }

        // 🔹 MongoDB se data load
        private void LoadIncomeData()
        {
            try
            {
                dgvIncomes.Rows.Clear();

                var filter = Builders<BsonDocument>.Filter.Eq("username", Login.User);
                var incomes = incomeCollection.Find(filter).ToList();

                foreach (var income in incomes)
                {
                    string date = income.Contains("date") ? income["date"].ToString() : "";

                    dgvIncomes.Rows.Add(
                        income.Contains("incomeName") ? income["incomeName"].AsString : "",
                        income.Contains("category") ? income["category"].AsString : "",
                        income.Contains("amount") ? income["amount"].ToDouble() : 0,
                        date,
                        income.Contains("description") ? income["description"].AsString : "",
                        income.Contains("username") ? income["username"].AsString : ""
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {
            Dashboard obj = new Dashboard();
            obj.Show();
            this.Hide();
        }

        private void lblIncome_Click(object sender, EventArgs e)
        {
            Income obj = new Income();
            obj.Show();
            this.Hide();
        }

        private void lblExpense_Click(object sender, EventArgs e)
        {
            Expenses obj = new Expenses();
            obj.Show();
            this.Hide();
        }

        private void lblViewIncome_Click(object sender, EventArgs e)
        {
            ViewIncome obj = new ViewIncome();
            obj.Show();
            this.Hide();
        }

        private void lblViewExpense_Click(object sender, EventArgs e)
        {
            ViewExpenses obj = new ViewExpenses();
            obj.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pboxCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDeletecategory_Click(object sender, EventArgs e)
        {
            if (dgvIncomes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an income to delete");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this income?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                string incomeName = dgvIncomes.SelectedRows[0].Cells[0].Value.ToString();
                string category = dgvIncomes.SelectedRows[0].Cells[1].Value.ToString();

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("incomeName", incomeName),
                    Builders<BsonDocument>.Filter.Eq("category", category),
                    Builders<BsonDocument>.Filter.Eq("username", Login.User)
                );

                incomeCollection.DeleteOne(filter);

                MessageBox.Show("Income deleted successfully");

                LoadIncomeData(); // refresh grid
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvIncomes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an income to edit");
                return;
            }

            DataGridViewRow row = dgvIncomes.SelectedRows[0];

            // store OLD values
            oldIncomeName = row.Cells[0].Value.ToString();
            oldCategory = row.Cells[1].Value.ToString();

            // load into inputs
            txtIncome.Text = oldIncomeName;
            cmbcategory.Text = oldCategory;
            txtAmount.Text = row.Cells[2].Value.ToString();

            isEditing = true;

            MessageBox.Show("Edit mode ON. Modify values and click Save.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!isEditing)
            {
                MessageBox.Show("Click Edit first");
                return;
            }

            var filter = Builders<BsonDocument>.Filter.And(
                Builders<BsonDocument>.Filter.Eq("incomeName", oldIncomeName),
                Builders<BsonDocument>.Filter.Eq("category", oldCategory),
                Builders<BsonDocument>.Filter.Eq("username", Login.User)
            );

            var update = Builders<BsonDocument>.Update
                .Set("incomeName", txtIncome.Text)
                .Set("category", cmbcategory.Text)
                .Set("amount", Convert.ToDouble(txtAmount.Text))
                .Set("date", DateTime.Now.ToString());

            var result = incomeCollection.UpdateOne(filter, update);

            if (result.ModifiedCount > 0)
                MessageBox.Show("Income updated successfully");
            else
                MessageBox.Show("No record updated");

            isEditing = false;
            LoadIncomeData();
        }

    }
}

