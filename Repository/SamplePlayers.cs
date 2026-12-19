namespace KboPlayerManager;

// DB를 처음 만들 때 넣는 초기 데이터
// 출처: KBO 공식 홈페이지 선수 기록 (2026 정규시즌, 은퇴 선수는 통산 기록)
public static class SamplePlayers {
    private const string ImageBase = "https://6ptotvmi5753.edge.naverncp.com/KBO_IMAGE/person/middle/";

    public static Player[] All => [
        new(0, "원태인", 18, "투수", "우투우타", "2026 ERA 4.52", ImageBase + "2026/69446.jpg"),
        new(0, "후라도", 75, "투수", "우투우타", "2026 ERA 3.54", ImageBase + "2026/53375.jpg"),
        new(0, "배찬승", 55, "투수", "좌투좌타", "2026 ERA 2.25", ImageBase + "2026/55455.jpg"),
        new(0, "김재윤", 62, "투수", "우투우타", "2026 ERA 3.22", ImageBase + "2026/65062.jpg"),
        new(0, "강민호", 47, "포수", "우투우타", "2026 타율 0.267", ImageBase + "2026/74540.jpg"),
        new(0, "디아즈", 0, "내야수", "좌투좌타", "2026 타율 0.305", ImageBase + "2026/54400.jpg"),
        new(0, "류지혁", 16, "내야수", "우투좌타", "2026 타율 0.280", ImageBase + "2026/62234.jpg"),
        new(0, "이재현", 7, "내야수", "우투우타", "2026 타율 0.222", ImageBase + "2026/52415.jpg"),
        new(0, "김영웅", 30, "내야수", "우투좌타", "2026 타율 0.167", ImageBase + "2026/52430.jpg"),
        new(0, "최형우", 34, "외야수", "우투좌타", "2026 타율 0.301", ImageBase + "2026/72443.jpg"),
        new(0, "김성윤", 39, "외야수", "좌투좌타", "2026 타율 0.300", ImageBase + "2026/67449.jpg"),
        new(0, "김지찬", 58, "외야수", "우투좌타", "2026 타율 0.315", ImageBase + "2026/50458.jpg"),
        new(0, "이만수", 22, "포수", "우투우타", "통산 타율 0.296", ImageBase + "2014/82420.jpg"),
        new(0, "양준혁", 10, "외야수", "좌투좌타", "통산 타율 0.316", ImageBase + "2010/93410.jpg"),
        new(0, "이승엽", 36, "내야수", "좌투좌타", "통산 타율 0.302", ImageBase + "2024/95436.jpg"),
        new(0, "오승환", 21, "투수", "우투우타", "통산 ERA 2.32", ImageBase + "2025/75421.jpg")
    ];
}
