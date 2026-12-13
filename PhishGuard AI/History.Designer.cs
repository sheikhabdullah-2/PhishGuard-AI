namespace PhishGuard_AI
{
    partial class History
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
            this.label8 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.URL = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RISKSCORE = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RESULT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EXPLANATION = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SCANDATA = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.rtbHistoryExplanation = new System.Windows.Forms.RichTextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(599, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(145, 32);
            this.label8.TabIndex = 8;
            this.label8.Text = "HISTORY";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(0, -1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1360, 85);
            this.panel1.TabIndex = 9;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.URL,
            this.RISKSCORE,
            this.RESULT,
            this.EXPLANATION,
            this.SCANDATA});
            this.dataGridView1.Location = new System.Drawing.Point(0, 90);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1011, 369);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            this.ID.Width = 125;
            // 
            // URL
            // 
            this.URL.HeaderText = "URL";
            this.URL.MinimumWidth = 6;
            this.URL.Name = "URL";
            this.URL.Width = 125;
            // 
            // RISKSCORE
            // 
            this.RISKSCORE.HeaderText = "RISKSCORE";
            this.RISKSCORE.MinimumWidth = 6;
            this.RISKSCORE.Name = "RISKSCORE";
            this.RISKSCORE.Width = 125;
            // 
            // RESULT
            // 
            this.RESULT.HeaderText = "RESULT";
            this.RESULT.MinimumWidth = 6;
            this.RESULT.Name = "RESULT";
            this.RESULT.Width = 125;
            // 
            // EXPLANATION
            // 
            this.EXPLANATION.HeaderText = "EXPLANATION";
            this.EXPLANATION.MinimumWidth = 6;
            this.EXPLANATION.Name = "EXPLANATION";
            this.EXPLANATION.Width = 125;
            // 
            // SCANDATA
            // 
            this.SCANDATA.HeaderText = "SCANDATA";
            this.SCANDATA.MinimumWidth = 6;
            this.SCANDATA.Name = "SCANDATA";
            this.SCANDATA.Width = 125;
            // 
            // rtbHistoryExplanation
            // 
            this.rtbHistoryExplanation.Location = new System.Drawing.Point(1017, 90);
            this.rtbHistoryExplanation.Name = "rtbHistoryExplanation";
            this.rtbHistoryExplanation.Size = new System.Drawing.Size(343, 369);
            this.rtbHistoryExplanation.TabIndex = 11;
            this.rtbHistoryExplanation.Text = "";
            this.rtbHistoryExplanation.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // History
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1372, 470);
            this.Controls.Add(this.rtbHistoryExplanation);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panel1);
            this.Name = "History";
            this.Text = "History";
            this.Load += new System.EventHandler(this.History_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn URL;
        private System.Windows.Forms.DataGridViewTextBoxColumn RISKSCORE;
        private System.Windows.Forms.DataGridViewTextBoxColumn RESULT;
        private System.Windows.Forms.DataGridViewTextBoxColumn EXPLANATION;
        private System.Windows.Forms.DataGridViewTextBoxColumn SCANDATA;
        private System.Windows.Forms.RichTextBox rtbHistoryExplanation;
    }
}