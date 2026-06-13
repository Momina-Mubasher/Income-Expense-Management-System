using MongoDB.Bson;
using MongoDB.Driver;

namespace Income_Expense_Management_System
{
    public partial class Dashboard : Form
    {

        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> incomeCollection;
        IMongoCollection<BsonDocument> expenseCollection;


        public Dashboard()
        {
            InitializeComponent();

            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");

            incomeCollection = database.GetCollection<BsonDocument>("income");
            expenseCollection = database.GetCollection<BsonDocument>("expenses");

            LoadTodaysIncome();
            LoadYesterdayIncome();
            LoadMonthlyIncome();
            LoadYearlyIncome();

            LoadTodaysExpense();
            LoadYesterdayExpense();
            LoadMonthlyExpense();
            LoadYearlyExpense();

            LoadTotalIncome();
            LoadTotalExpense();

        }

        // Income Data 
        private void LoadTodaysIncome()
        {
            try
            {
                DateTime todayStart = DateTime.Today;
                DateTime todayEnd = todayStart.AddDays(1);

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", todayStart),
                    Builders<BsonDocument>.Filter.Lt("date", todayEnd)
                );

                var incomes = incomeCollection.Find(filter).ToList();

                double totalTodayIncome = incomes.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_TodayIncome.Text = totalTodayIncome.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading today income:\n" + ex.Message);
            }
        }

        private void LoadYesterdayIncome()
        {
            try
            {
                DateTime yesterdayStart = DateTime.Today.AddDays(-1);
                DateTime yesterdayEnd = DateTime.Today;

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", yesterdayStart),
                    Builders<BsonDocument>.Filter.Lt("date", yesterdayEnd)
                );

                var incomes = incomeCollection.Find(filter).ToList();

                double total = incomes.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_YesterdayIncome.Text = total.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadMonthlyIncome()
        {
            try
            {
                DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                DateTime monthEnd = monthStart.AddMonths(1);

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", monthStart),
                    Builders<BsonDocument>.Filter.Lt("date", monthEnd)
                );

                var incomes = incomeCollection.Find(filter).ToList();

                double total = incomes.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_MonthlyIncome.Text = total.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadYearlyIncome()
        {
            try
            {
                DateTime yearStart = new DateTime(DateTime.Today.Year, 1, 1);
                DateTime yearEnd = yearStart.AddYears(1);

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", yearStart),
                    Builders<BsonDocument>.Filter.Lt("date", yearEnd)
                );

                var incomes = incomeCollection.Find(filter).ToList();

                double total = incomes.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_YearlyIncome.Text = total.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        //Expenses data 
        private void LoadTodaysExpense()
        {
            try
            {
                DateTime todayStart = DateTime.Today;
                DateTime todayEnd = todayStart.AddDays(1);

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", todayStart),
                    Builders<BsonDocument>.Filter.Lt("date", todayEnd)
                );

                var expenses = expenseCollection.Find(filter).ToList();

                double total = expenses.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_TodayExpense.Text = total.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadYesterdayExpense()
        {
            try
            {
                DateTime yesterdayStart = DateTime.Today.AddDays(-1);
                DateTime yesterdayEnd = DateTime.Today;

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", yesterdayStart),
                    Builders<BsonDocument>.Filter.Lt("date", yesterdayEnd)
                );

                var expenses = expenseCollection.Find(filter).ToList();

                double total = expenses.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_YesterdayExpense.Text = total.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadMonthlyExpense()
        {
            try
            {
                DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
                DateTime monthEnd = monthStart.AddMonths(1);

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", monthStart),
                    Builders<BsonDocument>.Filter.Lt("date", monthEnd)
                );

                var expenses = expenseCollection.Find(filter).ToList();

                double total = expenses.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_MonthlyExpense.Text = total.ToString("0.00") + " RS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadYearlyExpense()
        {
            try
            {
                DateTime yearStart = new DateTime(DateTime.Today.Year, 1, 1);
                DateTime yearEnd = yearStart.AddYears(1);

                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", Login.User),
                    Builders<BsonDocument>.Filter.Gte("date", yearStart),
                    Builders<BsonDocument>.Filter.Lt("date", yearEnd)
                );

                var expenses = expenseCollection.Find(filter).ToList();

                double total = expenses.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_YearlyExpense.Text = total.ToString("0.00") + " Rs";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadTotalIncome()
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("username", Login.User);
                var incomes = incomeCollection.Find(filter).ToList();

                double totalIncome = incomes.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_TotalIncome.Text = "RS " + totalIncome.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading total income:\n" + ex.Message);
            }
        }

        private void LoadTotalExpense()
        {
            try
            {
                var filter = Builders<BsonDocument>.Filter.Eq("username", Login.User);
                var expenses = expenseCollection.Find(filter).ToList();

                double totalExpense = expenses.Sum(x =>
                    x.Contains("amount") ? x["amount"].ToDouble() : 0
                );

                lbl_TotalExpenses.Text = "RS " + totalExpense.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading total expense:\n" + ex.Message);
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
    }
}

