using MongoDB.Bson;
using MongoDB.Driver;


namespace Income_Expense_Management_System
{
    public partial class Login : Form
    {
        MongoClient client;
        IMongoDatabase database;
        IMongoCollection<BsonDocument> usersCollection;

        public static string User;

        public Login()
        {
            InitializeComponent();
            client = new MongoClient("mongodb://localhost:27017");
            database = client.GetDatabase("income-expense");
            usersCollection = database.GetCollection<BsonDocument>("users");

            txtPsswrd.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPsswrd.Text == "")
            {
                MessageBox.Show("Enter both Username and Password");
                return;
            }

            try
            {
                var filter = Builders<BsonDocument>.Filter.And(
                    Builders<BsonDocument>.Filter.Eq("username", txtUsername.Text),
                    Builders<BsonDocument>.Filter.Eq("password", txtPsswrd.Text)
                );

                var user = usersCollection.Find(filter).FirstOrDefault();

                if (user != null)
                {
                    User = txtUsername.Text;

                    Dashboard obj = new Dashboard();
                    obj.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong Username or Password!");
                    txtUsername.Text = "";
                    txtPsswrd.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkHidepsswd_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHidepsswd.Checked)
            {
                txtPsswrd.UseSystemPasswordChar = false; // show 
            }
            else
            {
                txtPsswrd.UseSystemPasswordChar = true;  // hide 
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Users obj = new Users();
            obj.Show();
        }

        private void pboxCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
