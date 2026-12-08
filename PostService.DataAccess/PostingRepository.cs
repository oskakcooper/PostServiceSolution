using Microsoft.Data.Sqlite;
using PostService.CommonTypes;
using PostService.Models;

namespace PostService.DataAccess;

/// <summary>Репозиторій поштових відправлень на SQLite (ADO.NET).</summary>
public class PostingRepository : IPostingRepository
{
    private const string ConnectionString = "Data Source=PostingDb.db;";

    private const string SelectColumns =
        "SELECT Id, [From], [To], [Content], DeliveryType, Weight, Width, Height, Depth, [Value], Price, CreatedAt FROM Postings";

    /// <inheritdoc />
    public void CreateDb()
    {
        using var conn = Open();
        const string sqlText = @"
            CREATE TABLE IF NOT EXISTS Postings (
                [Id] INTEGER PRIMARY KEY,
                [From] TEXT NOT NULL,
                [To] TEXT NOT NULL,
                [Content] TEXT NOT NULL,
                DeliveryType INTEGER NOT NULL,
                Weight REAL NOT NULL,
                Width REAL NOT NULL,
                Height REAL NOT NULL,
                Depth REAL NOT NULL,
                [Value] REAL NULL,
                [Price] REAL NOT NULL,
                [CreatedAt] INTEGER NOT NULL);";
        using var cmd = new SqliteCommand(sqlText, conn);
        cmd.ExecuteNonQuery();
    }

    /// <inheritdoc />
    public List<Posting> GetList()
    {
        using var conn = Open();
        using var cmd = new SqliteCommand(SelectColumns + " ORDER BY Id;", conn);
        using var reader = cmd.ExecuteReader();

        var result = new List<Posting>();
        while (reader.Read())
        {
            result.Add(Read(reader));
        }
        return result;
    }

    /// <inheritdoc />
    public Posting? GetById(int postingId)
    {
        using var conn = Open();
        using var cmd = new SqliteCommand(SelectColumns + " WHERE Id = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", postingId);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? Read(reader) : null;
    }

    /// <inheritdoc />
    public int Create(Posting posting)
    {
        using var conn = Open();
        const string sqlText = @"
            INSERT INTO Postings ([From], [To], [Content], DeliveryType, Weight, Width, Height, Depth, [Value], Price, CreatedAt)
            VALUES (@From, @To, @Content, @DeliveryType, @Weight, @Width, @Height, @Depth, @Value, @Price, @CreatedAt);
            SELECT last_insert_rowid();";
        using var cmd = new SqliteCommand(sqlText, conn);
        AddParameters(cmd, posting);
        cmd.Parameters.AddWithValue("@CreatedAt", posting.CreatedAt.Ticks);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <inheritdoc />
    public int Update(Posting posting)
    {
        using var conn = Open();
        const string sqlText = @"
            UPDATE Postings SET [From] = @From, [To] = @To, [Content] = @Content, DeliveryType = @DeliveryType,
                Weight = @Weight, Width = @Width, Height = @Height, Depth = @Depth, [Value] = @Value, Price = @Price
            WHERE Id = @Id;";
        using var cmd = new SqliteCommand(sqlText, conn);
        AddParameters(cmd, posting);
        cmd.Parameters.AddWithValue("@Id", posting.Id);
        return cmd.ExecuteNonQuery();
    }

    /// <inheritdoc />
    public int Delete(int postingId)
    {
        using var conn = Open();
        using var cmd = new SqliteCommand("DELETE FROM Postings WHERE Id = @Id;", conn);
        cmd.Parameters.AddWithValue("@Id", postingId);
        return cmd.ExecuteNonQuery();
    }

    private static SqliteConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    private static void AddParameters(SqliteCommand cmd, Posting p)
    {
        cmd.Parameters.AddWithValue("@From", p.From);
        cmd.Parameters.AddWithValue("@To", p.To);
        cmd.Parameters.AddWithValue("@Content", p.Content);
        cmd.Parameters.AddWithValue("@DeliveryType", (int)p.DeliveryType);
        cmd.Parameters.AddWithValue("@Weight", p.Weight);
        cmd.Parameters.AddWithValue("@Width", p.Width);
        cmd.Parameters.AddWithValue("@Height", p.Height);
        cmd.Parameters.AddWithValue("@Depth", p.Depth);
        cmd.Parameters.AddWithValue("@Value", (object?)p.Value ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Price", p.Price);
    }

    private static Posting Read(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        From = r.GetString(1),
        To = r.GetString(2),
        Content = r.GetString(3),
        DeliveryType = (DeliveryType)r.GetInt32(4),
        Weight = r.GetFloat(5),
        Width = (int)r.GetDouble(6),
        Height = (int)r.GetDouble(7),
        Depth = (int)r.GetDouble(8),
        Value = r.IsDBNull(9) ? null : r.GetFloat(9),
        Price = r.GetFloat(10),
        CreatedAt = new DateTime(r.GetInt64(11), DateTimeKind.Utc)
    };
}
