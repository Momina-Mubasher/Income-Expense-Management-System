using MongoDB.Bson;
using MongoDB.Driver;


namespace Income_Expense_Management_System
{
    public partial class Users : Form
    {
        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> usersCollection;

        public Users()
        {
            InitializeComponent();
            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");
            usersCollection = database.GetCollection<BsonDocument>("users");
        }


        private void Clear()
        {
            txtUsername.Text = "";
            txtPhne.Text = "";
            txtPsswrd.Text = "";
            dtpDOB.Value = DateTime.Today;
        }


        private void btnSignin_Click(object sender, EventArgs e)
        {
            Login obj = new Login();
            obj.Show();
            this.Hide();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPhne.Text == "" ||
               txtPsswrd.Text == "")
            {
                MessageBox.Show("Missing Information");
                return;
            }

            try
            {
                var user = new BsonDocument
        {
            { "username", txtUsername.Text },
            { "dob", dtpDOB.Value },
            { "phone", txtPhne.Text },
            { "password", txtPsswrd.Text }
        };

                usersCollection.InsertOne(user);

                MessageBox.Show("User Added Successfully!");
                Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            this.Hide();
        }

        private void pboxCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
