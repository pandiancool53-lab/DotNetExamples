using Npgsql;

public class WordCountRepository
{
    private readonly string _connectionString;

    public WordCountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void SaveWordCount(string fileName, int wordCount)
    {
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        // Use MAX(id)+1 to simulate auto-increment
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Words (id, filename, wordcount)
            SELECT COALESCE(MAX(id), 0) + 1, @filename, @wordcount
            FROM Words;
        ";
        cmd.Parameters.AddWithValue("filename", fileName);
        cmd.Parameters.AddWithValue("wordcount", wordCount);

        cmd.ExecuteNonQuery();
    }
}