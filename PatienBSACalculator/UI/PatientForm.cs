using System;
using System.Globalization;
using System.Windows.Forms;
using PatienBSACalculator.Models;
using PatienBSACalculator.Services;
using PatienBSACalculator.Data;
using PatienBSACalculator.UI;

namespace PatienBSACalculator
{
    public partial class PatientForm : Form
    {
        // Adjust to your environment or move to configuration.
        private readonly string _connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=PatientDB;Integrated Security=True;";

        public PatientForm()
        {
            InitializeComponent();
            LoadPatients(); // populate grid when form opens
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            // Validate Height
            if (!decimal.TryParse(textBoxHeight.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal height) || height <= 0m)
            {
                MessageBox.Show("Please enter a valid Height (cm).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxHeight.Focus();
                return;
            }

            // Validate Weight
            if (!decimal.TryParse(textBoxWeight.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal weight) || weight <= 0m)
            {
                MessageBox.Show("Please enter a valid Weight (kg).", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxWeight.Focus();
                return;
            }

            // Validate Age
            if (!int.TryParse(textBoxAge.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int age) || age < 0)
            {
                MessageBox.Show("Please enter a valid Age.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxAge.Focus();
                return;
            }

            string gender = comboBoxGender.SelectedItem?.ToString() ?? string.Empty;
            string formulaType = comboBoxFormula.SelectedItem?.ToString() ?? string.Empty;

            decimal bsa;
            try
            {
                if (formulaType == "Du Bois BSA Formula")
                {
                    bsa = BsaCalculator.CalculateDuBois(weight, height);
                }
                else // default to Mosteller if not Du Bois
                {
                    bsa = BsaCalculator.CalculateMosteller(weight, height);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to calculate BSA: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Show computed BSA
            textBoxBsa.Text = Math.Round(bsa, 4).ToString(CultureInfo.InvariantCulture);

            // Create patient model and save
            var patient = new Patient
            {
                HeightCm = height,
                WeightKg = weight,
                Gender = gender,
                Age = age,
                BsaFormulaType = formulaType,
                BSA = bsa
            };

            try
            {
                var repo = new PatientRepository(_connectionString);
                repo.InsertPatient(patient);

                MessageBox.Show("Patient saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Refresh grid after save
                LoadPatients();

                // Optionally clear inputs (comment/uncomment as desired)
                // ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving patient: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Optional helper to clear inputs after save
        private void ClearInputs()
        {
            textBoxHeight.Text = string.Empty;
            textBoxWeight.Text = string.Empty;
            textBoxAge.Text = string.Empty;
            comboBoxGender.SelectedIndex = -1;
            comboBoxFormula.SelectedIndex = 0;
            textBoxBsa.Text = string.Empty;
        }

        // Load patients from database and bind to DataGridView
        private void LoadPatients()
        {
            try
            {
                var repo = new PatientRepository(_connectionString);
                var patients = repo.GetAllPatients();

                // Rebind to refresh the grid
                dataGridViewPatients.DataSource = null;
                dataGridViewPatients.DataSource = patients;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading patients: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonViewAssignments_Click(object sender, EventArgs e)
        {
            var resultForm = new ResultForm();
            resultForm.Show();
        }
    }
}
