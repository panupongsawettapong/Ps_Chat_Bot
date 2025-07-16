using MySql.Data.MySqlClient;

public class UserService
{
    private readonly MySqlConnection _conn;
    public UserService(MySqlConnection conn) => _conn = conn;

    public async Task<List<string>> GetUsernamesAsync()
    {
        var list = new List<string>();
        await _conn.OpenAsync();
        var cmd = new MySqlCommand("SELECT username FROM users", _conn);
        var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            list.Add(reader.GetString(0));
        await _conn.CloseAsync();
        return list;
    }
}
