using MongoDB.Bson;
using MongoDB.Driver;
using System.Drawing;

namespace Income_Expense_Management_System
{
    public partial class ViewExpenses : Form
    {
        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> expenseCollection;

        string oldExpenseName = "";
        string oldCategory = "";
        bool isEditing = false;
        public ViewExpenses()
        {
            InitializeComponent();

            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");
            expenseCollection = database.GetCollection<BsonDocument>("expenses");

            SetupGrid();
            LoadExpenseData();


        }
        private void SetupGrid()
        {
            dgvExpenses.Columns.Clear();
            dgvExpenses.Rows.Clear();

            dgvExpenses.Columns.Add("ExpName", "Expense Name");
            dgvExpenses.Columns.Add("ExpCategory", "Category");
            dgvExpenses.Columns.Add("ExpAmount", "Amount");
            dgvExpenses.Columns.Add("ExpDate", "Date");
            dgvExpenses.Columns.Add("ExpDesc", "Description");
            dgvExpenses.Columns.Add("ExpUser", "User");
        }
        private void LoadExpenseData()
        {
            try
            {
                dgvExpenses.Rows.Clear();

                var filter = Builders<BsonDocument>.Filter.Eq("username", Login.User);
                var expenses = expenseCollection.Find(filter).ToList();

                foreach (var expense in expenses)
                {
                    string date = expense.Contains("date") ? expense["date"].ToString() : "";

                    dgvExpenses.Rows.Add(
                        expense.Contains("expenseName") ? expense["expenseName"].AsString : "",
                        expense.Contains("category") ? expense["category"].AsString : "",
                        expense.Contains("amount") ? expense["amount"].ToDouble() : 0,
                        date,
                        expense.Contains("description") ? expense["description"].AsString : "",
                        expense.Contains("username") ? expense["username"].AsString : ""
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

        private void btnDeletecategory_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an expense to delete");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this expense?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                string expName = dgvExpenses.SelectedRows[0].Cells[0].Value.ToString();
                string category = dgvExpenses.SelectedRows[0].Cells[1].Value.ToString();

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("expenseName", expName),
                    Builders<BsonDocument>.Filter.Eq("category", category),
                    Builders<BsonDocument>.Filter.Eq("username", Login.User)
                );

                expenseCollection.DeleteOne(filter);

                MessageBox.Show("Expense deleted successfully");

                LoadExpenseData(); 
            }
        }

        private void pboxCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an expense to edit");
                return;
            }

            DataGridViewRow row = dgvExpenses.SelectedRows[0];

            // store OLD values
            oldExpenseName = row.Cells[0].Value.ToString();
            oldCategory = row.Cells[1].Value.ToString();

            // load  inputs
            txtExpense.Text = oldExpenseName;
            cmbcategory.Text = oldCategory;
            txtAmount.Text = row.Cells[2].Value.ToString();
            

            isEditing = true;

            MessageBox.Show("Edit mode ON. Make changes and click Save.");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!isEditing)
            {
                MessageBox.Show("Click Edit first");
                return;
            }

            var filter = Builders<BsonDocument>.Filter.And(
                Builders<BsonDocument>.Filter.Eq("expenseName", oldExpenseName),
                Builders<BsonDocument>.Filter.Eq("category", oldCategory),
                Builders<BsonDocument>.Filter.Eq("username", Login.User)
            );

            var update = Builders<BsonDocument>.Update
                .Set("expenseName", txtExpense.Text)
                .Set("category", cmbcategory.Text)
                .Set("amount", Convert.ToDouble(txtAmount.Text))
                .Set("date", DateTime.Now.ToString());

            var result = expenseCollection.UpdateOne(filter, update);

            if (result.ModifiedCount > 0)
                MessageBox.Show("Expense updated successfully");
            else
                MessageBox.Show("No record updated");

            isEditing = false;
            LoadExpenseData();
        }


    }
}
