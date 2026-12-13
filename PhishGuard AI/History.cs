using PhishGuard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhishGuard_AI
{
    public partial class History : Form
    {
        public History()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void History_Load(object sender, EventArgs e)
        {
            try
            {
                DBmanager db = new DBmanager();

                string query = "SELECT * FROM ScanHistory";

                DataTable dt = db.GetData(query, null);

                dataGridView1.DataSource = null;

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.Columns.Clear();

                dataGridView1.DataSource = dt;

                dataGridView1.Refresh();

               // MessageBox.Show(dt.Rows.Count + " records found!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                object value = dataGridView1.Rows[e.RowIndex]
                    .Cells["Explanation"].Value;

                if (value != null && value != DBNull.Value)
                {
                    rtbHistoryExplanation.Text = value.ToString();
                }
                else
                {
                    rtbHistoryExplanation.Text = "No explanation available.";
                }
            }
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}