using Npgsql;
using NpgsqlTypes;
using ResponsiJuniorProject.Models;

namespace ResponsiJuniorProject.Data;

public sealed class DeveloperRepository(string connectionString) : IRepository<Developer>
{
    public async Task<List<Developer>> GetAllAsync()
    {
        var developers = new List<Developer>();
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT * FROM public.dev_select() ORDER BY id_dev";
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            Developer developer = Developer.Create(reader.GetString(2));
            developer.IdDev = reader.GetInt32(0);
            developer.NamaDev = reader.GetString(1);
            developer.FiturSelesai = reader.GetInt32(3);
            developer.JumlahBug = reader.GetInt32(4);
            developer.IdProyek = reader.IsDBNull(5) ? null : reader.GetInt32(5);
            developer.NamaProyek = reader.IsDBNull(6) ? "—" : reader.GetString(6);
            developers.Add(developer);
        }

        return developers;
    }

    public async Task<int> InsertAsync(Developer developer)
    {
        if (!developer.Validate())
            throw new InvalidOperationException("Data developer tidak valid.");

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT public.dev_insert(@nama, @status, @fitur, @bug, @proyek)";
        await using var command = new NpgsqlCommand(sql, connection);
        AddDeveloperParameters(command, developer);

        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task<bool> UpdateAsync(Developer developer)
    {
        if (developer.IdDev <= 0 || !developer.Validate())
            throw new InvalidOperationException("ID atau data developer tidak valid.");

        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT public.dev_update(@id, @nama, @status, @fitur, @bug, @proyek)";
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", NpgsqlDbType.Integer, developer.IdDev);
        AddDeveloperParameters(command, developer);

        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        await using var command = new NpgsqlCommand(
            "SELECT public.dev_delete(@id)", connection);
        command.Parameters.AddWithValue("id", NpgsqlDbType.Integer, id);

        return Convert.ToInt32(await command.ExecuteScalarAsync()) > 0;
    }

    private static void AddDeveloperParameters(NpgsqlCommand command, Developer developer)
    {
        command.Parameters.AddWithValue("nama", NpgsqlDbType.Text, developer.NamaDev);
        command.Parameters.AddWithValue("status", NpgsqlDbType.Text, developer.StatusKontrak);
        command.Parameters.AddWithValue("fitur", NpgsqlDbType.Integer, developer.FiturSelesai);
        command.Parameters.AddWithValue("bug", NpgsqlDbType.Integer, developer.JumlahBug);
        command.Parameters.Add("proyek", NpgsqlDbType.Integer).Value =
            (object?)developer.IdProyek ?? DBNull.Value;
    }
}
