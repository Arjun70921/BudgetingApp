namespace BudgetingApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AddPanel = new Panel();
            btnReset = new Button();
            Exportbtn = new Button();
            ExitBtn = new Button();
            CategoryLabel = new Label();
            cbbCategory = new ComboBox();
            AmountLabel = new Label();
            nudExpense = new NumericUpDown();
            ExpenseBtn = new Button();
            DateLabel = new Label();
            dateTimePicker1 = new DateTimePicker();
            panel1 = new Panel();
            lblTotalExpense = new Label();
            TotalExpensesLabel = new Label();
            lblCurrentBudget = new Label();
            richTextBox1 = new RichTextBox();
            CurrentAmountLabel = new Label();
            label3 = new Label();
            lblSummaryText = new Label();
            lblAddExpenseText = new Label();
            AddPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudExpense).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // AddPanel
            // 
            AddPanel.BackColor = SystemColors.MenuHighlight;
            AddPanel.Controls.Add(lblAddExpenseText);
            AddPanel.Controls.Add(btnReset);
            AddPanel.Controls.Add(Exportbtn);
            AddPanel.Controls.Add(ExitBtn);
            AddPanel.Controls.Add(CategoryLabel);
            AddPanel.Controls.Add(cbbCategory);
            AddPanel.Controls.Add(AmountLabel);
            AddPanel.Controls.Add(nudExpense);
            AddPanel.Controls.Add(ExpenseBtn);
            AddPanel.Controls.Add(DateLabel);
            AddPanel.Controls.Add(dateTimePicker1);
            AddPanel.Location = new Point(12, 12);
            AddPanel.Name = "AddPanel";
            AddPanel.Size = new Size(428, 437);
            AddPanel.TabIndex = 0;
            // 
            // btnReset
            // 
            btnReset.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReset.Location = new Point(212, 386);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(104, 48);
            btnReset.TabIndex = 9;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // Exportbtn
            // 
            Exportbtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exportbtn.Location = new Point(102, 386);
            Exportbtn.Name = "Exportbtn";
            Exportbtn.Size = new Size(104, 48);
            Exportbtn.TabIndex = 8;
            Exportbtn.Text = "Export";
            Exportbtn.UseVisualStyleBackColor = true;
            Exportbtn.Click += Exportbtn_Click;
            // 
            // ExitBtn
            // 
            ExitBtn.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ExitBtn.Location = new Point(3, 386);
            ExitBtn.Name = "ExitBtn";
            ExitBtn.Size = new Size(93, 48);
            ExitBtn.TabIndex = 7;
            ExitBtn.Text = "Exit";
            ExitBtn.UseVisualStyleBackColor = true;
            ExitBtn.Click += ExitBtn_Click;
            // 
            // CategoryLabel
            // 
            CategoryLabel.AutoSize = true;
            CategoryLabel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CategoryLabel.ForeColor = SystemColors.ControlText;
            CategoryLabel.Location = new Point(81, 202);
            CategoryLabel.Name = "CategoryLabel";
            CategoryLabel.Size = new Size(68, 20);
            CategoryLabel.TabIndex = 6;
            CategoryLabel.Text = "Category:";
            // 
            // cbbCategory
            // 
            cbbCategory.FormattingEnabled = true;
            cbbCategory.Location = new Point(174, 199);
            cbbCategory.Name = "cbbCategory";
            cbbCategory.Size = new Size(211, 23);
            cbbCategory.TabIndex = 5;
            cbbCategory.SelectedIndexChanged += cbbCategory_SelectedIndexChanged;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AmountLabel.ForeColor = SystemColors.ControlText;
            AmountLabel.Location = new Point(50, 128);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(118, 20);
            AmountLabel.TabIndex = 4;
            AmountLabel.Text = "Expense Amount:";
            // 
            // nudExpense
            // 
            nudExpense.Location = new Point(174, 128);
            nudExpense.Maximum = new decimal(new int[] { -1530494976, 232830, 0, 0 });
            nudExpense.Name = "nudExpense";
            nudExpense.Size = new Size(211, 23);
            nudExpense.TabIndex = 3;
            nudExpense.ThousandsSeparator = true;
            nudExpense.ValueChanged += nudExpense_ValueChanged;
            // 
            // ExpenseBtn
            // 
            ExpenseBtn.BackColor = Color.LawnGreen;
            ExpenseBtn.ForeColor = SystemColors.ControlText;
            ExpenseBtn.Location = new Point(170, 276);
            ExpenseBtn.Name = "ExpenseBtn";
            ExpenseBtn.Size = new Size(146, 41);
            ExpenseBtn.TabIndex = 2;
            ExpenseBtn.Text = "Add Expense";
            ExpenseBtn.UseVisualStyleBackColor = false;
            ExpenseBtn.Click += ExpenseBtn_Click;
            // 
            // DateLabel
            // 
            DateLabel.AutoSize = true;
            DateLabel.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            DateLabel.ForeColor = SystemColors.ControlText;
            DateLabel.Location = new Point(56, 66);
            DateLabel.Name = "DateLabel";
            DateLabel.Size = new Size(112, 20);
            DateLabel.TabIndex = 1;
            DateLabel.Text = "Date of Expense:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(174, 64);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(211, 23);
            dateTimePicker1.TabIndex = 0;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.MenuHighlight;
            panel1.Controls.Add(lblSummaryText);
            panel1.Controls.Add(lblTotalExpense);
            panel1.Controls.Add(TotalExpensesLabel);
            panel1.Controls.Add(lblCurrentBudget);
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(CurrentAmountLabel);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(446, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(428, 437);
            panel1.TabIndex = 1;
            // 
            // lblTotalExpense
            // 
            lblTotalExpense.AutoSize = true;
            lblTotalExpense.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalExpense.Location = new Point(234, 383);
            lblTotalExpense.Name = "lblTotalExpense";
            lblTotalExpense.Size = new Size(124, 24);
            lblTotalExpense.TabIndex = 6;
            lblTotalExpense.Text = "[Expenses]";
            // 
            // TotalExpensesLabel
            // 
            TotalExpensesLabel.AutoSize = true;
            TotalExpensesLabel.Font = new Font("Arial Narrow", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TotalExpensesLabel.Location = new Point(42, 382);
            TotalExpensesLabel.Name = "TotalExpensesLabel";
            TotalExpensesLabel.Size = new Size(158, 25);
            TotalExpensesLabel.TabIndex = 5;
            TotalExpensesLabel.Text = "Total Expenses $";
            // 
            // lblCurrentBudget
            // 
            lblCurrentBudget.AutoSize = true;
            lblCurrentBudget.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentBudget.Location = new Point(234, 52);
            lblCurrentBudget.Name = "lblCurrentBudget";
            lblCurrentBudget.Size = new Size(98, 24);
            lblCurrentBudget.TabIndex = 4;
            lblCurrentBudget.Text = "[Income]";
            // 
            // richTextBox1
            // 
            richTextBox1.Font = new Font("Arial Narrow", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            richTextBox1.Location = new Point(42, 91);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(346, 279);
            richTextBox1.TabIndex = 3;
            richTextBox1.Text = "";
            // 
            // CurrentAmountLabel
            // 
            CurrentAmountLabel.AutoSize = true;
            CurrentAmountLabel.Font = new Font("Arial Narrow", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CurrentAmountLabel.Location = new Point(42, 52);
            CurrentAmountLabel.Name = "CurrentAmountLabel";
            CurrentAmountLabel.Size = new Size(162, 25);
            CurrentAmountLabel.TabIndex = 2;
            CurrentAmountLabel.Text = "Current Amount $";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Narrow", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlText;
            label3.Location = new Point(81, 41);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 1;
            // 
            // lblSummaryText
            // 
            lblSummaryText.AutoSize = true;
            lblSummaryText.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSummaryText.Location = new Point(147, 12);
            lblSummaryText.Name = "lblSummaryText";
            lblSummaryText.Size = new Size(122, 28);
            lblSummaryText.TabIndex = 10;
            lblSummaryText.Text = "Summary";
            // 
            // lblAddExpenseText
            // 
            lblAddExpenseText.AutoSize = true;
            lblAddExpenseText.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddExpenseText.Location = new Point(121, 12);
            lblAddExpenseText.Name = "lblAddExpenseText";
            lblAddExpenseText.Size = new Size(264, 28);
            lblAddExpenseText.TabIndex = 10;
            lblAddExpenseText.Text = "Add Expenses Details";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 461);
            Controls.Add(panel1);
            Controls.Add(AddPanel);
            Name = "MainForm";
            Text = " ";
            AddPanel.ResumeLayout(false);
            AddPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudExpense).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel AddPanel;
        private Button ExpenseBtn;
        private Label DateLabel;
        private DateTimePicker dateTimePicker1;
        private Label CategoryLabel;
        private ComboBox cbbCategory;
        private Label AmountLabel;
        private NumericUpDown nudExpense;
        private Button ExitBtn;
        private Button Exportbtn;
        private Panel panel1;
        private Label lblTotalExpense;
        private Label TotalExpensesLabel;
        private Label lblCurrentBudget;
        private RichTextBox richTextBox1;
        private Label CurrentAmountLabel;
        private Label label3;
        private Button btnReset;
        private Label lblAddExpenseText;
        private Label lblSummaryText;
    }
}
