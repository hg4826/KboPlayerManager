namespace KboPlayerManager;

// EF Core(ORM)로 SQLite에 접근하는 저장소
public sealed class EfPlayerRepository : IPlayerRepository {
    public EfPlayerRepository() {
        using PlayerDb db = new();
        // DB가 없어서 새로 만들었을 때만 true
        if (db.Database.EnsureCreated()) {
            db.Players.AddRange(SamplePlayers.All);
            db.SaveChanges();
        }
    }

    public List<Player> GetAll() {
        using PlayerDb db = new();
        return db.Players.OrderBy(p => p.Id).ToList();
    }

    public int Add(Player player) {
        using PlayerDb db = new();
        db.Players.Add(player);
        db.SaveChanges();
        return player.Id; // 저장하면 EF Core가 새 Id를 채워 줌
    }

    public void Update(Player player) {
        using PlayerDb db = new();
        db.Players.Update(player);
        db.SaveChanges();
    }

    public void Remove(int id) {
        using PlayerDb db = new();
        Player? found = db.Players.Find(id);
        if (found is null) return;

        db.Players.Remove(found);
        db.SaveChanges();
    }
}
