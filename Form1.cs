namespace BankAccountsApp
{
    public partial class BankAccountProgram : Form
    {
        List<BankAccount> bankAccounts = new List<BankAccount>();
        public BankAccountProgram()
        {
            InitializeComponent();
        }

        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {

            if (String.IsNullOrEmpty(OwnerTxt.Text))
                return;
            
                
            if (InterestRateNum.Value > 0)
                bankAccounts.Add(new SavingAccount(OwnerTxt.Text, InterestRateNum.Value));
            else                
                bankAccounts.Add(new BankAccount(OwnerTxt.Text));

            RefreshGrid();
            OwnerTxt.Clear();
            InterestRateNum.Value = 0;
        }
        private void RefreshGrid()
        {
            BankAccountsGrid.DataSource = null;
            BankAccountsGrid.DataSource = bankAccounts;
        }

        private void DepositeBtn_Click(object sender, EventArgs e)
        {
            decimal amount = AmountNum.Value;
            if (BankAccountsGrid.SelectedRows.Count == 1)
            {

                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;
                String message = selectedBankAccount.Deposite(amount);
                RefreshGrid();
                AmountNum.Value = 0;
                MessageBox.Show(message);
            }
            else
            {
                return;
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;
            decimal amount = AmountNum.Value;
            if (BankAccountsGrid.SelectedRows.Count == 1)
            {
                String message = selectedBankAccount.Withdraw(amount);
                RefreshGrid();
                AmountNum.Value = 0;
                MessageBox.Show(message);
            }
            else
            {
                return;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
