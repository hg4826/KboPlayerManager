using Microsoft.Data.Sqlite;

namespace KboPlayerManager;

// ORM 없이 SQL Query로 SQLite에 접근하는 저장소
public sealed class SqlPlayerRepository : IPlayerRepository {
    private const string CreateTable = """
        CREATE TABLE Players (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            BackNumber INTEGER NOT NULL,
            Position TEXT NOT NULL,
            BatThrow TEXT NOT NULL,
            Record TEXT,
            ImageUrl TEXT
        );
        """;

    public SqlPlayerRepository() {
        using SqliteConnection conn = Open();

        // 테이블이 이미 있으면 기존 데이터를 그대로 사용
        using SqliteCommand exists = new(
            "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Players';", conn);
        if (Convert.ToInt64(exists.ExecuteScalar()) > 0) return;

        // 테이블 생성과 초기 데이터 추가를 한 번에 처리 (중간에 실패하면 모두 취소됨)
        using SqliteTransaction transaction = conn.BeginTransaction();
        using SqliteCommand create = new(CreateTable, conn, transaction);
        create.ExecuteNonQuery();
        foreach (Player player in SamplePlayers.All) Insert(conn, player, transaction);
        transaction.Commit();
    }

    private static SqliteConnection Open() {
        SqliteConnection conn = new(DatabaseFile.ConnectionString);
        conn.Open();
        return conn;
    }

    public List<Player> GetAll() {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new(
            "SELECT Id, Name, BackNumber, Position, BatThrow, Record, ImageUrl FROM Players ORDER BY Id;", conn);
        using SqliteDataReader reader = cmd.ExecuteReader();

        List<Player> result = [];
        while (reader.Read()) {
            result.Add(new Player(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetString(6)));
        }
        return result;
    }

    public int Add(Player player) {
        using SqliteConnection conn = Open();
        return Insert(conn, player);
    }

    public void Update(Player player) {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("""
            UPDATE Players
            SET Name = @name, BackNumber = @backNumber, Position = @position,
                BatThrow = @batThrow, Record = @record, ImageUrl = @imageUrl
            WHERE Id = @id;
            """, conn);
        cmd.Parameters.AddWithValue("@id", player.Id);
        AddValues(cmd, player);
        cmd.ExecuteNonQuery();
    }

    public void Remove(int id) {
        using SqliteConnection conn = Open();
        using SqliteCommand cmd = new("DELETE FROM Players WHERE Id = @id;", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    private static int Insert(SqliteConnection conn, Player player, SqliteTransaction? transaction = null) {
        using SqliteCommand cmd = new("""
            INSERT INTO Players (Name, BackNumber, Position, BatThrow, Record, ImageUrl)
            VALUES (@name, @backNumber, @position, @batThrow, @record, @imageUrl);
            SELECT last_insert_rowid();
            """, conn, transaction);
        AddValues(cmd, player);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    // SQL Injection 방지
    // 값을 SQL 안에 직접 넣지 않고 매개변수로 전달
    private static void AddValues(SqliteCommand cmd, Player player) {
        cmd.Parameters.AddWithValue("@name", player.Name);
        cmd.Parameters.AddWithValue("@backNumber", player.BackNumber);
        cmd.Parameters.AddWithValue("@position", player.Position);
        cmd.Parameters.AddWithValue("@batThrow", player.BatThrow);
        cmd.Parameters.AddWithValue("@record", (object?)player.Record ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@imageUrl", (object?)player.ImageUrl ?? DBNull.Value);
    }
}
