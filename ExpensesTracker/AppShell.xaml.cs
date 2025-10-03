namespace ExpensesTracker
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            GoToAsync("//AddExpensePage");
        }
    }
}
