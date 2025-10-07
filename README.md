🧾 ExpensesTracker MAUI App
A modular mobile application for recording, visualizing, and auditing personal expenses. Built with .NET MAUI and designed with editorial precision, local persistence, and scalable architecture for future SaaS, dashboard, or multi-user versions.

🚀 Features
Add expenses with amount, date, category, and note

Visual expense list with category-based color coding

Monthly summary: total spent and average per expense

Navigation between views using Shell and routed commands

Local persistence using JSON file storage

MVVM architecture with clean separation of concerns

Culture-aware date formatting (English calendar and labels)

Responsive layout for Android/iOS

Editorial structure ready for branding and campaign strategy


🛠️ Usage
Clone the repository
bash
git clone https://github.com/yourusername/ExpensesTracker.git
cd ExpensesTracker
Open and run in Visual Studio
Requires Visual Studio 2022+ with .NET MAUI workload installed

Select Android or iOS target and run the app

Add expenses and view monthly summary

📦 Project Structure
Code
ExpensesTracker/
├── Models/              # Expense model
├── ViewModels/          # ExpenseViewModel, ExpensesListViewModel
├── Views/               # AddExpensePage.xaml, ExpensesListPage.xaml
├── Services/            # ExpenseStorageService for JSON persistence
├── Converters/          # CategoryColorConverter
├── AppShell.xaml        # Shell navigation
└── README.md            # Project documentation
⚠️ Current Limitations
No filters or sorting yet

No graphical dashboards or charts

Single-user only

No cloud sync or authentication

🧩 Future Roadmap
Category filters and date range selection

SQLite or cloud-based persistence

Export to CSV or PDF with editorial formatting

Visual dashboards with charts and summaries

Multi-user support with login and sync

Branding and campaign-ready UI with typography and color system

🧠 Author
Iván Monte 
