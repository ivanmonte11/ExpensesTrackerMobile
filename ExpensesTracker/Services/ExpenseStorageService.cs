using System.Text.Json;
using ExpensesTracker.Models;

namespace ExpensesTracker.Services
{
   public static class ExpenseStorageService
    {
        private static readonly string FilePath = Path.Combine(FileSystem.AppDataDirectory, "expenses.json");
        public static async Task SaveExpenseAsync(Expense expense)
        {
            var expenses = await LoadExpensesAsync();
            expenses.Add(expense);
            var json = JsonSerializer.Serialize(expenses);
            await File.WriteAllTextAsync(FilePath, json);
        }

        public static async Task<List<Expense>> LoadExpensesAsync()
        {
            if (!File.Exists(FilePath))
                return new List<Expense>();

            var json = await File.ReadAllTextAsync(FilePath);
            return JsonSerializer.Deserialize<List<Expense>>(json) ?? new List<Expense>();
        }
    }
}
