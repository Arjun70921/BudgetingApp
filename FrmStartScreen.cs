using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace BudgetingApp
{
    public partial class FrmStartScreen : Form
    {
        public FrmStartScreen()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            {
                float startBudget = (float)nudStartBudget.Value;

                if (startBudget <= 0)
                {
                    MessageBox.Show(
                        "Starting budget must be greater than 0.",
                        "Invalid Budget",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return; // stop here, don’t open MainForm
                }

                Form newForm = new MainForm((float)nudStartBudget.Value);
                this.Hide();
                newForm.Show();
                newForm.FormClosed += (s, args) => this.Close();
            }
        }

    }
}