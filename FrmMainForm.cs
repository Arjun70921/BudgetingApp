using Microsoft.VisualBasic;
using System.Text;
using System.IO;

namespace BudgetingApp
{
    public partial class MainForm : Form
    {
        // Global Variables
        float originalBudget;
        float totalExpenses = 0f;
        float remainingBudget;
        string selectedCategory = "";
        float enteredExpense;
        DateTime selectedDate;

        public MainForm(float startBudget)
        {
            InitializeComponent();

            originalBudget = startBudget;
            remainingBudget = startBudget;
            lblCurrentBudget.Text = $"${remainingBudget:F2}";
            lblTotalExpense.Text = "$0.00";


            nudExpense.Minimum = 0;
            nudExpense.DecimalPlaces = 2;
            nudExpense.Increment = 0.01M;

            UpdateExpenseMaximum();

            ExpenseBtn.Enabled = false;


            string[] categories = new string[]

    {
            "Housing & Utilities",
            "Food & Groceries",
            "Transport",
            "Healthcare & Insurance",
            "Debt & Savings",
            "Personal Shopping",
            "Entertainment & Leisure",
            "Gifts & Other"
    };

            cbbCategory.Items.AddRange(categories);
            cbbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void cbbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateExpenseCategoryInputs();
        }

        private void nudExpense_ValueChanged(object sender, EventArgs e)
        {
            ValidateExpenseCategoryInputs();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            selectedDate = dateTimePicker1.Value;
        }

        private void ExpenseBtn_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value;
            float number = (float)nudExpense.Value;
            string category = cbbCategory.SelectedItem?.ToString() ?? "";

            // Checks if the User Bypasses the Value check it displays a warning message
            if (nudExpense.Value <= 0 || cbbCategory.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please enter an expense amount greater than 0 and select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return; 
            }
            
            if ((float)nudExpense.Value > remainingBudget)
            {
                MessageBox.Show(
                    "This expense exceeds your remaining budget! Please enter a smaller amount.",
                    "Budget Limit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return; // stop execution
            }


            // Format number as money with $ sign
            richTextBox1.AppendText(
                $"{selectedDate:dd/MM/yyyy} | ${number:F2} | {category}{Environment.NewLine}"
            );

            // Minuses the entered expense from the Remaining Budget
            remainingBudget -= (float)nudExpense.Value;
            lblCurrentBudget.Text = $"${remainingBudget:F2}";

            // Add the Expense entered to the Total Expenses
            totalExpenses += (float)nudExpense.Value;
            lblTotalExpense.Text = $"${totalExpenses:F2}";

            // Resets the Categories and Expense amounts back to Default
            nudExpense.Value = nudExpense.Minimum;
            cbbCategory.SelectedIndex = -1;

            // Update maximum and re-validate button
            UpdateExpenseMaximum();
            ValidateExpenseCategoryInputs();

        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show(
                "Are you sure you want to reset your budget and clear all expenses?",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
                return;


            richTextBox1.Clear();


            totalExpenses = 0f;
            lblTotalExpense.Text = "$0.00";


            remainingBudget = originalBudget;
            lblCurrentBudget.Text = $"${remainingBudget:F2}";


            nudExpense.Value = nudExpense.Minimum;
            cbbCategory.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Today;

            UpdateExpenseMaximum();
            ValidateExpenseCategoryInputs();

        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Exportbtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text File|*.txt";
            saveFileDialog.Title = "Save Expenses";
            saveFileDialog.FileName = "Expenses.txt"; 

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                
                StringBuilder exportContent = new StringBuilder();

                // Add the list of expenses from the RichTextBox
                exportContent.AppendLine("=== Expenses List ===");
                exportContent.AppendLine(richTextBox1.Text);

                // Add summary info
                exportContent.AppendLine();
                exportContent.AppendLine("=== Summary ===");
                exportContent.AppendLine($"Remaining Budget: {lblCurrentBudget.Text}");
                exportContent.AppendLine($"Total Expenses: {lblTotalExpense.Text}");

                // Save everything to the file
                System.IO.File.WriteAllText(saveFileDialog.FileName, exportContent.ToString());

                MessageBox.Show("Expenses exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ValidateExpenseCategoryInputs()
        {

            bool validAmount = nudExpense.Value > 0;
            bool validCategory = cbbCategory.SelectedIndex != -1;

            ExpenseBtn.Enabled = validAmount && validCategory;
        }


        private void UpdateExpenseMaximum()
        {
            // If remaining budget is 0, disable the Add Expense button
            if (remainingBudget <= 0)
                ExpenseBtn.Enabled = false;
        }


    }

}
