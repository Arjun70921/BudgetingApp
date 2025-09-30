namespace BudgetingApp
{
    partial class FrmStartScreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            nudStartBudget = new NumericUpDown();
            btnStart = new Button();
            lblEnterBudget = new Label();
            lblWelcomeText = new Label();
            ((System.ComponentModel.ISupportInitialize)nudStartBudget).BeginInit();
            SuspendLayout();
            // 
            // nudStartBudget
            // 
            nudStartBudget.Location = new Point(263, 210);
            nudStartBudget.Maximum = new decimal(new int[] { -1530494976, 232830, 0, 0 });
            nudStartBudget.Minimum = new decimal(new int[] { 1569325056, 23283064, 0, int.MinValue });
            nudStartBudget.Name = "nudStartBudget";
            nudStartBudget.Size = new Size(149, 23);
            nudStartBudget.TabIndex = 0;
            nudStartBudget.ThousandsSeparator = true;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.Lime;
            btnStart.Font = new Font("Arial Narrow", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = SystemColors.Desktop;
            btnStart.Location = new Point(263, 285);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(149, 52);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // lblEnterBudget
            // 
            lblEnterBudget.AutoSize = true;
            lblEnterBudget.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEnterBudget.Location = new Point(162, 148);
            lblEnterBudget.Name = "lblEnterBudget";
            lblEnterBudget.Size = new Size(354, 24);
            lblEnterBudget.TabIndex = 2;
            lblEnterBudget.Text = "Please Enter Your Starting Budget";
            // 
            // lblWelcomeText
            // 
            lblWelcomeText.AutoSize = true;
            lblWelcomeText.Font = new Font("Arial Rounded MT Bold", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcomeText.Location = new Point(189, 18);
            lblWelcomeText.Name = "lblWelcomeText";
            lblWelcomeText.Size = new Size(285, 24);
            lblWelcomeText.TabIndex = 3;
            lblWelcomeText.Text = "Welcome to Budgeting App";
            // 
            // FrmStartScreen
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(719, 450);
            Controls.Add(lblWelcomeText);
            Controls.Add(lblEnterBudget);
            Controls.Add(btnStart);
            Controls.Add(nudStartBudget);
            Name = "FrmStartScreen";
            Text = "FrmStartScreen";
            ((System.ComponentModel.ISupportInitialize)nudStartBudget).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown nudStartBudget;
        private Button btnStart;
        private Label lblEnterBudget;
        private Label lblWelcomeText;
    }
}