using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using ExpensesTracker.Models;
using ExpensesTracker.Services;

namespace ExpensesTracker.ViewModels
{
    public class ExpensesListViewModel
    {
        public ObservableCollection<Expense> Expenses { get; set; } = new();

        public ICommand GoToAddCommand { get; }

        public ExpensesListViewModel()
        {
            GoToAddCommand = new Command(async () => await Shell.Current.GoToAsync("///AddExpensePage"));
            LoadExpenses();
        }

        private async void LoadExpenses()
        {
            var loaded = await ExpenseStorageService.LoadExpensesAsync();
            Expenses.Clear();
            foreach (var expense in loaded)
                Expenses.Add(expense);
        }

        public double MonthlyTotal =>
    (double)Expenses.Where(e => e.Date.Month == DateTime.Now.Month && e.Date.Year == DateTime.Now.Year)
                    .Sum(e => e.Amount);

        public double AverageExpense =>
            Expenses.Count > 0 ? (double)Expenses.Average(e => e.Amount) : 0;

    }
}
