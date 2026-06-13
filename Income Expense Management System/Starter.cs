

namespace Income_Expense_Management_System
{
    public partial class Starter : Form
    {
        
        public Starter()
        {
            InitializeComponent();
        }

        private void Starter_Load(object sender, EventArgs e)
        {
            timer1.Interval = 2000; 
            timer1.Tick += Timer_Tick;
            timer1.Start();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            Login login = new Login();
            login.Show();

            this.Hide();  
        }
    }
}
