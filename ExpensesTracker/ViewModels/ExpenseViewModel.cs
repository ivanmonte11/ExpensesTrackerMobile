using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ExpensesTracker.Models;
using ExpensesTracker.Services;

namespace ExpensesTracker.ViewModels
{
    public class ExpenseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private Expense _expense = new();
        public Expense Expense
        {
            get => _expense;
            set => SetProperty(ref _expense, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand GoToListCommand { get; }

        public ExpenseViewModel()
        {
            SaveCommand = new Command(async () => await OnSave());
            GoToListCommand = new Command(async () => await Shell.Current.GoToAsync("///ExpensesListPage"));

        }



        private async Task OnSave()
        {
            if (Expense.Amount <= 0 || string.IsNullOrWhiteSpace(Expense.Category))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Amount and category are mandatory", "OK");
                return;
            }

            await ExpenseStorageService.SaveExpenseAsync(Expense);
            await Application.Current.MainPage.DisplayAlert("Saved", "Correctly recorded expense", "OK");

            Expense = new Expense();
        }

        protected void SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return;

            backingStore = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
