using PhishGuard;
using System;
using System.Data.SqlClient;
using System.Net;
using System.Windows.Forms;

namespace PhishGuard_AI
{
    public partial class Form1 : Form
    {
        AIManager ai = new AIManager();

        public Form1()
        {
            InitializeComponent();
        }
 
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        
        private int CheckURL(string url)
        {
            int score = 0;

            Uri uri;
 
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
            {
                return -1;
            }
 
            if (uri.Scheme != "http" && uri.Scheme != "https")
            {
                return -1;
            }
 
            if (uri.Scheme == "http")
            {
                score += 10;
            }

          
            IPAddress ip;

            if (IPAddress.TryParse(uri.Host, out ip))
            {
                score += 30;
            }
 
            if (url.Contains("@"))
            {
                score += 20;
            }
 
            if (url.Length > 75)
            {
                score += 10;
            }
 
            string[] keywords =
            {
                "login", "verify", "password",
                "banking", "account"
            };

            foreach (string word in keywords)
            {
                if (url.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    score += 10;
                    break;
                }
            }

  
            if (!IPAddress.TryParse(uri.Host, out ip))
            {
                if (uri.Host.Split('.').Length > 3)
                {
                    score += 10;
                }
            }

     
            if (uri.Host.IndexOf("xn--", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                score += 10;
            }

            return Math.Min(score, 100);
        }





        private async void btnScan_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();

            if (url == "")
            {
                MessageBox.Show("Please enter a URL");
                return;
            }

            int score = CheckURL(url);

            if (score == -1)
            {
                MessageBox.Show("Invalid URL. Please enter a valid URL starting with http:// or https://");
                return;
            }

            string result;

            if (score == 0)
            {
                result = "No Risk Found";
            }
            else if (score >= 10 && score < 20)
            {
                result = "Low Risk";
            }
            else if (score >= 20 && score <= 50)
            {
                result = "Suspicious";
            }
            else
            {
                result = "High Risk";
            }

            lblResult.Text = result;
            lblScore.Text = score + "/100";

            lblAIStatus.Text = "(Connecting to Qwen AI...)";

            string explanation = await ai.GetExplanation(url, score, result);

            rtbExplanation.Text = explanation;

            lblAIStatus.Text = "(AI Response Received)";
 

            DBmanager db = new DBmanager();

            string query = @"INSERT INTO ScanHistory
                     (URL, RiskScore, Result, Explanation)
                     VALUES
                     (@URL, @Score, @Result, @Explanation)";

            SqlParameter[] parameters =
            {
                 new SqlParameter("@URL", url),
                 new SqlParameter("@Score", score),
                 new SqlParameter("@Result", result),
                 new SqlParameter("@Explanation", explanation)
            };
 
            try
            {
                int rows = db.ExecuteQuery(query, parameters);

                if (rows > 0)
                {
                    MessageBox.Show("Scan saved successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            History h = new History();
            this.Hide();
            h.Show();

        }
    }
}