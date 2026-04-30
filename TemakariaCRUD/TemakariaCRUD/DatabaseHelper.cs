using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace TemakariaCRUD
{
    public static class DatabaseHelper
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["UNASP"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable GetAllClientes()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var da = new SqlDataAdapter(
                    "SELECT ID, Nome, Telefone, Email, " +
                    "CONVERT(nvarchar(10), DataNasc, 103) AS DataNasc, " +
                    "Morada, CodigoPostal, NIF " +
                    "FROM Temakaria2 ORDER BY Nome", conn);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataTable SearchClientes(string termo)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var da = new SqlDataAdapter(
                    "SELECT ID, Nome, Telefone, Email, " +
                    "CONVERT(nvarchar(10), DataNasc, 103) AS DataNasc, " +
                    "Morada, CodigoPostal, NIF " +
                    "FROM Temakaria2 " +
                    "WHERE Nome LIKE @Termo OR NIF LIKE @Termo OR Telefone LIKE @Termo " +
                    "ORDER BY Nome", conn);
                da.SelectCommand.Parameters.AddWithValue("@Termo", "%" + termo + "%");
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataRow GetClienteById(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var da = new SqlDataAdapter(
                    "SELECT * FROM Temakaria2 WHERE ID = @ID", conn);
                da.SelectCommand.Parameters.AddWithValue("@ID", id);
                var dt = new DataTable();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        public static void InsertCliente(string nome, string telefone, string email,
            string dataNasc, string morada, string codigoPostal, string nif)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Temakaria2 (Nome, Telefone, Email, DataNasc, Morada, CodigoPostal, NIF) " +
                    "VALUES (@Nome, @Telefone, @Email, @DataNasc, @Morada, @CodigoPostal, @NIF)", conn);

                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Telefone", string.IsNullOrWhiteSpace(telefone) ? (object)DBNull.Value : telefone);
                cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                cmd.Parameters.AddWithValue("@DataNasc", ParseDate(dataNasc));
                cmd.Parameters.AddWithValue("@Morada", string.IsNullOrWhiteSpace(morada) ? (object)DBNull.Value : morada);
                cmd.Parameters.AddWithValue("@CodigoPostal", string.IsNullOrWhiteSpace(codigoPostal) ? (object)DBNull.Value : codigoPostal);
                cmd.Parameters.AddWithValue("@NIF", string.IsNullOrWhiteSpace(nif) ? (object)DBNull.Value : nif);
                cmd.ExecuteNonQuery();
            }
        }

        public static void UpdateCliente(int id, string nome, string telefone, string email,
            string dataNasc, string morada, string codigoPostal, string nif)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Temakaria2 SET " +
                    "Nome=@Nome, Telefone=@Telefone, Email=@Email, DataNasc=@DataNasc, " +
                    "Morada=@Morada, CodigoPostal=@CodigoPostal, NIF=@NIF " +
                    "WHERE ID=@ID", conn);

                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Nome", nome);
                cmd.Parameters.AddWithValue("@Telefone", string.IsNullOrWhiteSpace(telefone) ? (object)DBNull.Value : telefone);
                cmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                cmd.Parameters.AddWithValue("@DataNasc", ParseDate(dataNasc));
                cmd.Parameters.AddWithValue("@Morada", string.IsNullOrWhiteSpace(morada) ? (object)DBNull.Value : morada);
                cmd.Parameters.AddWithValue("@CodigoPostal", string.IsNullOrWhiteSpace(codigoPostal) ? (object)DBNull.Value : codigoPostal);
                cmd.Parameters.AddWithValue("@NIF", string.IsNullOrWhiteSpace(nif) ? (object)DBNull.Value : nif);
                cmd.ExecuteNonQuery();
            }
        }

        public static void DeleteCliente(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Temakaria2 WHERE ID=@ID", conn);
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static object ParseDate(string dataNasc)
        {
            if (string.IsNullOrWhiteSpace(dataNasc) || dataNasc.Replace("/", "").Trim().Length == 0)
                return DBNull.Value;

            if (DateTime.TryParseExact(dataNasc, "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dt))
                return dt;

            return DBNull.Value;
        }
    }
}
