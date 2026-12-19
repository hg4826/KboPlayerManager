namespace KboPlayerManager;

// 선수 한 명의 데이터. DB의 Players 테이블 한 행과 대응됨
public sealed record Player(
    int Id,
    string Name,
    int BackNumber,
    string Position,
    string BatThrow,
    string? Record,
    string? ImageUrl
);
