using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PatienBSACalculator.Models;
using System.Data;
using Microsoft.Data.SqlClient;


namespace PatienBSACalculator.Data
{
    public class PatientRepository
    {
        private readonly string _connectionString;

        public PatientRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void InsertPatient(Patient patient)
        {
            using SqlConnection conn = new SqlConnection(_connectionString);
            using SqlCommand cmd = conn.CreateCommand();
            cmd.CommandText = @"
            INSERT INTO Patient
                (HeightCm, WeightKg, Gender, Age, BsaFormulaType, BSA)
            VALUES
                (@HeightCm, @WeightKg, @Gender, @Age, @BsaFormulaType, @BSA)";

            cmd.Parameters.AddWithValue("@HeightCm", patient.HeightCm);
            cmd.Parameters.AddWithValue("@WeightKg", patient.WeightKg);
            cmd.Parameters.AddWithValue("@Gender", (object)patient.Gender ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Age", patient.Age);
            cmd.Parameters.AddWithValue("@BsaFormulaType", (object)patient.BsaFormulaType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BSA", patient.BSA);

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Patient> GetAllPatients()
        {
            var patients = new List<Patient>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT PatientId, HeightCm, WeightKg, Gender, Age, BsaFormulaType, BSA FROM Patient";

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                {
                    // Get ordinals once for performance
                    int idxId = reader.GetOrdinal("PatientId");
                    int idxHeight = reader.GetOrdinal("HeightCm");
                    int idxWeight = reader.GetOrdinal("WeightKg");
                    int idxGender = reader.GetOrdinal("Gender");
                    int idxAge = reader.GetOrdinal("Age");
                    int idxFormula = reader.GetOrdinal("BsaFormulaType");
                    int idxBsa = reader.GetOrdinal("BSA");

                    while (reader.Read())
                    {
                        var patient = new Patient
                        {
                            PatientId = reader.IsDBNull(idxId) ? 0 : reader.GetInt32(idxId),
                            HeightCm = reader.IsDBNull(idxHeight) ? 0m : Convert.ToDecimal(reader.GetValue(idxHeight)),
                            WeightKg = reader.IsDBNull(idxWeight) ? 0m : Convert.ToDecimal(reader.GetValue(idxWeight)),
                            Gender = reader.IsDBNull(idxGender) ? string.Empty : reader.GetString(idxGender),
                            Age = reader.IsDBNull(idxAge) ? 0 : reader.GetInt32(idxAge),
                            BsaFormulaType = reader.IsDBNull(idxFormula) ? string.Empty : reader.GetString(idxFormula),
                            BSA = reader.IsDBNull(idxBsa) ? 0m : Convert.ToDecimal(reader.GetValue(idxBsa))
                        };

                        patients.Add(patient);
                    }
                }
            }

            return patients;
        }
    }
}
