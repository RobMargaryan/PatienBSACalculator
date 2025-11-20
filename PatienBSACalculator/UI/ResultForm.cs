using System;
using System.Linq;
using System.Windows.Forms;
using PatienBSACalculator.Assignments;

namespace PatienBSACalculator.UI
{
    public partial class ResultForm : Form
    {
        public ResultForm()
        {
            InitializeComponent();
            LoadAssignmentResults();
        }

        private void LoadAssignmentResults()
        {
            try
            {
                // Get Assignment 1 results: Patients > 18 years old AND SiteID > 0
                var assignment1Results = LinqPatientSiteAssignment.GetPatientsOlderThan18WithSite()
                    .Select(p => new { p.PatientName, p.Age, p.SiteID })
                    .ToList();

                // Bind Assignment 1 to dataGridViewAssignment1
                dataGridViewAssignment1.DataSource = assignment1Results;

                // Get Assignment 2 results: Group patients by SiteID
                var assignment2Results = LinqPatientSiteAssignment.GroupPatientsBySiteID();

                var assignment2List = assignment2Results
                    .Select(g => new { SiteID = g.Key, PatientNames = string.Join(", ", g.Value) })
                    .ToList();

                // Bind Assignment 2 to dataGridViewAssignment2
                dataGridViewAssignment2.DataSource = assignment2List;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading assignment results: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
