namespace KboPlayerManager;

// 한글 조사 처리. View와 무관한 로직이므로 Model 계층에 위치
public static class KoreanExtensions {
    // 이재현 -> 이재현이, 최형우 -> 최형우가
    public static string WithSubject(this string str) => str + (HasJongsung(str) ? "이" : "가");

    // 이재현 -> 이재현을, 최형우 -> 최형우를
    public static string WithObject(this string str) => str + (HasJongsung(str) ? "을" : "를");

    // 마지막 글자에 종성(받침)이 있는지 판별
    private static bool HasJongsung(string str) {
        if (string.IsNullOrEmpty(str)) return false;

        char last = str[^1]; // 뒤에서 첫 번째 글자

        // 한글 완성형 범위('가': 0xAC00 ~ '힣': 0xD7A3)가 아니면 받침 없음으로 처리
        if (last < 0xAC00 || last > 0xD7A3) return false;

        return (last - 0xAC00) % 28 != 0;
    }
}
