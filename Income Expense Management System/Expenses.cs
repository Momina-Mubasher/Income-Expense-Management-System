using MongoDB.Bson;
using MongoDB.Driver;

namespace Income_Expense_Management_System
{
    public partial class Expenses : Form
    {
        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> expenseCollection;

        public Expenses()
        {
            InitializeComponent();
            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");
            expenseCollection = database.GetCollection<BsonDocument>("expenses");
            CalculateTotal();
        }

        private void Clear()
        {
            txtExpName.Text = "";
            txtAmount.Text = "";
            txtDescription.Text = "";
            cbmCategory.SelectedIndex = -1;
            dtpDate.Value = DateTime.Today;
        }

        private void CalculateTotal()
        {
            var filter = Builders<BsonDocument>.Filter.Eq("username", Login.User);
            var expenses = expenseCollection.Find(filter).ToList();

            double total = expenses.Sum(x => x["amount"].ToDouble());

            lblTotalExpense.Text = "RS " + total.ToString("0.00");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (txtExpName.Text == "" || cbmCategory.SelectedIndex == -1 ||
                txtAmount.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            try
            {
                var expense = new BsonDocument
        {
            { "username", Login.User },  
            { "expenseName", txtExpName.Text },
            { "category", cbmCategory.SelectedItem.ToString() },
            { "amount", Convert.ToDouble(txtAmount.Text) },
            { "date", dtpDate.Value },
            { "description", txtDescription.Text }
        };

                expenseCollection.InsertOne(expense);

                MessageBox.Show("Expense Saved Successfully!");
                Clear();
                CalculateTotal();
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

    }

}

