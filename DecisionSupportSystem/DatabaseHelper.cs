using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DecisionSupportSystem
{
    public class DatabaseHelper
    {
        private readonly string connectionString = @"Server=.\SQLEXPRESS;Database=DSS_Lab;Trusted_Connection=True;TrustServerCertificate=True;";

        private DataTable ExecuteSelect(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        private void ExecuteCommand(string query, Action<SqlCommand> addParameters)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                addParameters(cmd);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- АЛЬТЕРНАТИВИ ---
        public DataTable GetAlternatives() => ExecuteSelect("SELECT Alternative_id AS 'ID', Alternative_name AS 'Назва альтернативи' FROM Alternative");
        public void AddAlternative(string name) => ExecuteCommand("INSERT INTO Alternative (Alternative_name) VALUES (@n)", cmd => cmd.Parameters.AddWithValue("@n", name));
        public void DeleteAlternative(int id) => ExecuteCommand("DELETE FROM Alternative WHERE Alternative_id = @id", cmd => cmd.Parameters.AddWithValue("@id", id));
        public void UpdateAlternative(int id, string name) => ExecuteCommand("UPDATE Alternative SET Alternative_name = @n WHERE Alternative_id = @id", cmd => { cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@id", id); });

        // --- КРИТЕРІЇ ---
        public DataTable GetCriteria() => ExecuteSelect("SELECT Criterion_id AS 'ID', Criterion_name AS 'Назва критерію' FROM Criterion");
        public void AddCriterion(string name) => ExecuteCommand("INSERT INTO Criterion (Criterion_name) VALUES (@n)", cmd => cmd.Parameters.AddWithValue("@n", name));
        public void DeleteCriterion(int id) => ExecuteCommand("DELETE FROM Criterion WHERE Criterion_id = @id", cmd => cmd.Parameters.AddWithValue("@id", id));
        public void UpdateCriterion(int id, string name) => ExecuteCommand("UPDATE Criterion SET Criterion_name = @n WHERE Criterion_id = @id", cmd => { cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@id", id); });

        // --- ЕКСПЕРТИ (ОПР) ---
        public DataTable GetLPRs() => ExecuteSelect("SELECT LPR_id AS 'ID', LPR_name AS 'Ім`я експерта', LPR_range AS 'Компетентність' FROM LPR");
        public void AddLPR(string name, int range) => ExecuteCommand("INSERT INTO LPR (LPR_name, LPR_range) VALUES (@n, @r)", cmd => { cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@r", range); });
        public void DeleteLPR(int id) => ExecuteCommand("DELETE FROM LPR WHERE LPR_id = @id", cmd => cmd.Parameters.AddWithValue("@id", id));
        public void UpdateLPR(int id, string name, int range) => ExecuteCommand("UPDATE LPR SET LPR_name = @n, LPR_range = @r WHERE LPR_id = @id", cmd => { cmd.Parameters.AddWithValue("@n", name); cmd.Parameters.AddWithValue("@r", range); cmd.Parameters.AddWithValue("@id", id); });

        // --- ОЦІНКИ (ВЕКТОРИ) ---
        public DataTable GetVectors() => ExecuteSelect(@"SELECT v.Vector_id AS 'ID', a.Alternative_name AS 'Альтернатива', c.Criterion_name AS 'Критерій', v.Mark AS 'Оцінка' FROM Vector v JOIN Alternative a ON v.Alternative_id = a.Alternative_id JOIN Criterion c ON v.Criterion_id = c.Criterion_id");
        public void AddVector(int altId, int critId, string mark) => ExecuteCommand("INSERT INTO Vector (Alternative_id, Criterion_id, Mark) VALUES (@aid, @cid, @m)", cmd => { cmd.Parameters.AddWithValue("@aid", altId); cmd.Parameters.AddWithValue("@cid", critId); cmd.Parameters.AddWithValue("@m", mark); });
        public void DeleteVector(int id) => ExecuteCommand("DELETE FROM Vector WHERE Vector_id = @id", cmd => cmd.Parameters.AddWithValue("@id", id));
        public void UpdateVector(int id, string mark) => ExecuteCommand("UPDATE Vector SET Mark = @m WHERE Vector_id = @id", cmd => { cmd.Parameters.AddWithValue("@m", mark); cmd.Parameters.AddWithValue("@id", id); });

        // --- ІНШІ МЕТОДИ ЛАБ 2 та 3 ---
        public DataTable GetComparisonSpecs(int id1, int id2)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.Criterion_name AS 'Критерій', MAX(CASE WHEN v.Alternative_id = @id1 THEN v.Mark END) AS 'Альтернатива 1', MAX(CASE WHEN v.Alternative_id = @id2 THEN v.Mark END) AS 'Альтернатива 2' FROM Criterion c LEFT JOIN Vector v ON c.Criterion_id = v.Criterion_id AND v.Alternative_id IN (@id1, @id2) GROUP BY c.Criterion_id, c.Criterion_name";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id1", id1); cmd.Parameters.AddWithValue("@id2", id2);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd)) { DataTable dt = new DataTable(); adapter.Fill(dt); return dt; }
                }
            }
        }
        public void SaveResult(int lprId, int altId, int range)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand delCmd = new SqlCommand("DELETE FROM Result WHERE LPR_id = @lprId AND Alternative_id = @altId", conn)) { delCmd.Parameters.AddWithValue("@lprId", lprId); delCmd.Parameters.AddWithValue("@altId", altId); delCmd.ExecuteNonQuery(); }
                using (SqlCommand insCmd = new SqlCommand("INSERT INTO Result (LPR_id, Alternative_id, Alternative_range) VALUES (@lprId, @altId, @range)", conn)) { insCmd.Parameters.AddWithValue("@lprId", lprId); insCmd.Parameters.AddWithValue("@altId", altId); insCmd.Parameters.AddWithValue("@range", range); insCmd.ExecuteNonQuery(); }
            }
        }
        public DataTable GetDbResults() => ExecuteSelect(@"SELECT r.Result_id AS 'ID', l.LPR_name AS 'Експерт', a.Alternative_name AS 'Альтернатива', r.Alternative_range AS 'Ранг (Місце)' FROM Result r JOIN LPR l ON r.LPR_id = l.LPR_id JOIN Alternative a ON r.Alternative_id = a.Alternative_id ORDER BY l.LPR_name, r.Alternative_range");
        public DataTable GetAllResults() => ExecuteSelect(@"SELECT r.LPR_id, l.LPR_name, r.Alternative_id, a.Alternative_name, r.Alternative_range FROM Result r JOIN LPR l ON r.LPR_id = l.LPR_id JOIN Alternative a ON r.Alternative_id = a.Alternative_id");
    }
}