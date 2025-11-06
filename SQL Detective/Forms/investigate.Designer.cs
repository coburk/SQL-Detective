namespace SQL_Detective.Forms
{
    partial class frmSQLDetective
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
            cmbCrimeType = new ComboBox();
            lblCrimeType = new Label();
            dtpkStartDate = new DateTimePicker();
            lblCrimeDate = new Label();
            cmbCrimeCity = new ComboBox();
            lblCrimeCity = new Label();
            btnInvestigateCrimes = new Button();
            rtbxCrimeResults = new RichTextBox();
            lblReportID = new Label();
            cmbReportID = new ComboBox();
            lblEndDate = new Label();
            dtpkEndDate = new DateTimePicker();
            Tools = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            investigateToolStripMenuItem = new ToolStripMenuItem();
            databaseCheckToolStripMenuItem = new ToolStripMenuItem();
            Tools.SuspendLayout();
            SuspendLayout();
            // 
            // cmbCrimeType
            // 
            cmbCrimeType.FormattingEnabled = true;
            cmbCrimeType.Location = new Point(157, 64);
            cmbCrimeType.Name = "cmbCrimeType";
            cmbCrimeType.Size = new Size(121, 23);
            cmbCrimeType.TabIndex = 2;
            // 
            // lblCrimeType
            // 
            lblCrimeType.AutoSize = true;
            lblCrimeType.Location = new Point(78, 67);
            lblCrimeType.Name = "lblCrimeType";
            lblCrimeType.Size = new Size(66, 15);
            lblCrimeType.TabIndex = 3;
            lblCrimeType.Text = "Crime Type";
            // 
            // dtpkStartDate
            // 
            dtpkStartDate.Checked = false;
            dtpkStartDate.Location = new Point(157, 93);
            dtpkStartDate.Name = "dtpkStartDate";
            dtpkStartDate.ShowCheckBox = true;
            dtpkStartDate.Size = new Size(200, 23);
            dtpkStartDate.TabIndex = 4;
            // 
            // lblCrimeDate
            // 
            lblCrimeDate.AutoSize = true;
            lblCrimeDate.Location = new Point(78, 99);
            lblCrimeDate.Name = "lblCrimeDate";
            lblCrimeDate.Size = new Size(66, 15);
            lblCrimeDate.TabIndex = 5;
            lblCrimeDate.Text = "Crime Date";
            // 
            // cmbCrimeCity
            // 
            cmbCrimeCity.FormattingEnabled = true;
            cmbCrimeCity.Location = new Point(159, 122);
            cmbCrimeCity.Name = "cmbCrimeCity";
            cmbCrimeCity.Size = new Size(121, 23);
            cmbCrimeCity.TabIndex = 6;
            // 
            // lblCrimeCity
            // 
            lblCrimeCity.AutoSize = true;
            lblCrimeCity.Location = new Point(78, 125);
            lblCrimeCity.Name = "lblCrimeCity";
            lblCrimeCity.Size = new Size(63, 15);
            lblCrimeCity.TabIndex = 7;
            lblCrimeCity.Text = "Crime City";
            // 
            // btnInvestigateCrimes
            // 
            btnInvestigateCrimes.Location = new Point(564, 31);
            btnInvestigateCrimes.Name = "btnInvestigateCrimes";
            btnInvestigateCrimes.Size = new Size(205, 23);
            btnInvestigateCrimes.TabIndex = 8;
            btnInvestigateCrimes.Text = "Investigate Crimes";
            btnInvestigateCrimes.UseVisualStyleBackColor = true;
            btnInvestigateCrimes.Click += btnInvestigateCrimes_Click;
            // 
            // rtbxCrimeResults
            // 
            rtbxCrimeResults.Location = new Point(33, 173);
            rtbxCrimeResults.Name = "rtbxCrimeResults";
            rtbxCrimeResults.Size = new Size(736, 265);
            rtbxCrimeResults.TabIndex = 9;
            rtbxCrimeResults.Text = "";
            // 
            // lblReportID
            // 
            lblReportID.AutoSize = true;
            lblReportID.Location = new Point(78, 34);
            lblReportID.Name = "lblReportID";
            lblReportID.Size = new Size(56, 15);
            lblReportID.TabIndex = 10;
            lblReportID.Text = "Report ID";
            // 
            // cmbReportID
            // 
            cmbReportID.FormattingEnabled = true;
            cmbReportID.Location = new Point(157, 31);
            cmbReportID.Name = "cmbReportID";
            cmbReportID.Size = new Size(121, 23);
            cmbReportID.TabIndex = 11;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(389, 99);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(54, 15);
            lblEndDate.TabIndex = 12;
            lblEndDate.Text = "End Date";
            // 
            // dtpkEndDate
            // 
            dtpkEndDate.Checked = false;
            dtpkEndDate.Location = new Point(449, 93);
            dtpkEndDate.Name = "dtpkEndDate";
            dtpkEndDate.ShowCheckBox = true;
            dtpkEndDate.Size = new Size(200, 23);
            dtpkEndDate.TabIndex = 13;
            // 
            // Tools
            // 
            Tools.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            Tools.Location = new Point(0, 0);
            Tools.Name = "Tools";
            Tools.Size = new Size(800, 24);
            Tools.TabIndex = 14;
            Tools.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { investigateToolStripMenuItem, databaseCheckToolStripMenuItem });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(46, 20);
            toolStripMenuItem1.Text = "Tools";
            // 
            // investigateToolStripMenuItem
            // 
            investigateToolStripMenuItem.Name = "investigateToolStripMenuItem";
            investigateToolStripMenuItem.Size = new Size(180, 22);
            investigateToolStripMenuItem.Text = "Investigate";
            // 
            // databaseCheckToolStripMenuItem
            // 
            databaseCheckToolStripMenuItem.Name = "databaseCheckToolStripMenuItem";
            databaseCheckToolStripMenuItem.Size = new Size(180, 22);
            databaseCheckToolStripMenuItem.Text = "Database Check";
            // 
            // frmSQLDetective
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dtpkEndDate);
            Controls.Add(lblEndDate);
            Controls.Add(cmbReportID);
            Controls.Add(lblReportID);
            Controls.Add(rtbxCrimeResults);
            Controls.Add(btnInvestigateCrimes);
            Controls.Add(lblCrimeCity);
            Controls.Add(cmbCrimeCity);
            Controls.Add(lblCrimeDate);
            Controls.Add(dtpkStartDate);
            Controls.Add(lblCrimeType);
            Controls.Add(cmbCrimeType);
            Controls.Add(Tools);
            MainMenuStrip = Tools;
            Name = "frmSQLDetective";
            Text = "SQL Detective";
            Tools.ResumeLayout(false);
            Tools.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbCrimeType;
        private Label lblCrimeType;
        private DateTimePicker dtpkStartDate;
        private Label lblCrimeDate;
        private ComboBox cmbCrimeCity;
        private Label lblCrimeCity;
        private Button btnInvestigateCrimes;
        private RichTextBox rtbxCrimeResults;
        private Label lblReportID;
        private ComboBox cmbReportID;
        private Label lblEndDate;
        private DateTimePicker dtpkEndDate;
        private MenuStrip Tools;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem investigateToolStripMenuItem;
        private ToolStripMenuItem databaseCheckToolStripMenuItem;
    }
}