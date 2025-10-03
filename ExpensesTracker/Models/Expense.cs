namespace ExpensesTracker.Models
{
    public class Expense
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime Date { get; set; } = DateTime.Today;
        public decimal Amount { get; set; }
        public string Category { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
    }
}
