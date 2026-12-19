using System.IO;

namespace KboPlayerManager;

// 두 저장소(EF Core, SQL)가 함께 사용하는 DB 파일 위치. 실행 파일 옆에 저장
public static class DatabaseFile {
    public static string ConnectionString { get; } =
        $"Data Source={Path.Combine(AppContext.BaseDirectory, "players.db")}";
}
