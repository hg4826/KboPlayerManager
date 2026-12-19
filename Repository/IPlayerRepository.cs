namespace KboPlayerManager;

// ViewModel은 저장 방식(EF Core, SQL)이 아니라 이 인터페이스에만 의존함 (DIP)
public interface IPlayerRepository {
    List<Player> GetAll();
    int Add(Player player); // 새로 부여된 Id 반환
    void Update(Player player);
    void Remove(int id);
}
