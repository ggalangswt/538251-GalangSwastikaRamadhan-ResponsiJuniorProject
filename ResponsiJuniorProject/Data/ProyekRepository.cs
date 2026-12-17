using Npgsql;
using ResponsiJuniorProject.Models;

namespace ResponsiJuniorProject.Data;

public sealed class ProyekRepository(string connectionString)
{
    public async Task<List<Proyek>> GetAllAsync()
    {
        var projects = new List<Proyek>();
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync();

        const string sql = "SELECT * FROM public.proyek_select() ORDER BY nama_proyek, id_proyek";
        await using var command = new NpgsqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            projects.Add(new Proyek(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3)));
        }

        return projects;
    }
}
