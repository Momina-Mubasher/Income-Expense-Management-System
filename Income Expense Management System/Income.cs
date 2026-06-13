
using MongoDB.Bson;
using MongoDB.Driver;

namespace Income_Expense_Management_System
{
    public partial class Income : Form
    {
        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> incomeCollection;

        public Income()
        {
            InitializeComponent();
            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");
            incomeCollection = database.GetCollection<BsonDocument>("income");

            CalculateTotal();
        }

   
        private void CalculateTotal()
        {
            var filter = Builders<BsonDocument>.Filter.Eq("username", Login.User);
            var incomes = incomeCollection.Find(filter).ToList();

            double total = incomes.Sum(x => x["amount"].ToDouble());

            lblTotalIncome.Text = "RS " + total.ToString("0.00");
        }


        private void Clear()
        {
            txtIncome.Text = "";
            txtAmount.Text = "";
            txtDescription.Text = "";
            cbmCategory.SelectedIndex = -1;
            dtpDate.Value = DateTime.Today;
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIncome.Text) ||
        string.IsNullOrWhiteSpace(cbmCategory.Text) ||
        string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Missing Information");
                return;
            }

            if (!double.TryParse(txtAmount.Text, out double amount))
            {
                MessageBox.Show("Enter valid amount");
                return;
            }

            try
            {
                var income = new BsonDocument
        {
            { "username", Login.User },
            { "incomeName", txtIncome.Text },
            { "category", cbmCategory.Text },
            { "amount", amount },
            { "date", dtpDate.Value },
            { "description", txtDescription.Text }
        };

                incomeCollection.InsertOne(income);

                MessageBox.Show("Income Saved Successfully!");
                Clear();
                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void pboxcancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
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


    }
}