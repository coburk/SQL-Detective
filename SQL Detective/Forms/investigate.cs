using System;
using System.Data;
using System.Windows.Forms;
using SQL_Detective.Database;

namespace SQL_Detective.Forms
{
    public partial class frmSQLDetective : Form
    {
        // Declare the DatabaseManager instance at the class level
        private DatabaseManager dbManager;

        public frmSQLDetective()
        {
            InitializeComponent();
            // Instantiate the object once in the constructor
            this.dbManager = new DatabaseManager();
            this.Load += new EventHandler(this.investigate_Load);
        }


        // Event handler for form load to populate ComboBoxes
        private void investigate_Load(object sender, EventArgs e)
        {
            // Test the connection before trying to populate the ComboBoxes
            if (dbManager.TestConnection())
            {
                PopulateComboBoxes();
            }
            else
            {
                rtbxCrimeResults.Text = "Failed to connect to the database. Please check your connection settings.";
            }
        }

        // Method to populate the ComboBoxes with data from the database
        private void PopulateComboBoxes()
        {
            // Populate the Crime Type ComboBox
            DataTable crimeTypes = dbManager.GetDistinctValues("CrimeType", "CrimeTypeDescription");
            foreach (DataRow row in crimeTypes.Rows)
            {
                cmbCrimeType.Items.Add(row["CrimeTypeDescription"].ToString());
            }

            // Populate the Crime City ComboBox
            DataTable crimeCities = dbManager.GetDistinctValues("CrimeSceneReport", "ReportCity");
            foreach (DataRow row in crimeCities.Rows)
            {
                cmbCrimeCity.Items.Add(row["ReportCity"].ToString());
            }
        }

        // Event handler for the "Investigate Crimes" button
        private void btnInvestigateCrimes_Click(object sender, EventArgs e)
        {
            if (dbManager.TestConnection())
            {
                string crimeType = cmbCrimeType.Text;
                string crimeCity = cmbCrimeCity.Text;

                DateTime? startDate = null;
                if (dtpkStartDate.Checked) // Assuming you renamed the first date picker
                {
                    startDate = dtpkStartDate.Value;
                }

                DateTime? endDate = null;
                if (dtpkEndDate.Checked) // Assuming you added a checkbox to the new date picker
                {
                    endDate = dtpkEndDate.Value;
                }

                // Add a check to ensure the end date is not before the start date
                if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
                {
                    MessageBox.Show("The end date cannot be before the start date.");
                    return;
                }

                DataTable crimeList = dbManager.GetFilteredCrimes(crimeType, startDate, endDate, crimeCity);

                if (crimeList.Rows.Count > 0)
                {
                    rtbxCrimeResults.Text = $"Found {crimeList.Rows.Count} crimes matching criteria. Investigating each one...\n\n";

                    foreach (DataRow row in crimeList.Rows)
                    {
                        int reportId = Convert.ToInt32(row["ReportID"]);
                        rtbxCrimeResults.AppendText($"--- Investigating Case {reportId} ---\n");

                        rtbxCrimeResults.AppendText($"Description: {row["ReportDescription"]}\n\n");
                    }
                }
                else
                {
                    rtbxCrimeResults.Text = "No crimes found that match the filtering criteria.";
                }
            }
            else
            {
                rtbxCrimeResults.Text = "Failed to connect to the database.";
            }
        }

    }
}