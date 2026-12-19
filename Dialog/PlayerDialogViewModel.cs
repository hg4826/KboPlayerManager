using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace KboPlayerManager;

// 추가/수정 대화상자 로직. original이 null이면 추가, 아니면 수정
// pickImage: 파일 선택 창을 띄워 이미지 경로를 반환하는 delegate. 취소하면 null
public partial class PlayerDialogViewModel(
    Player? original,
    Func<string?> pickImage
) : ObservableObject {
    public string Title { get; } = original is null ? "선수 추가" : "선수 수정";
    public string[] Positions { get; } = ["투수", "포수", "내야수", "외야수"];
    public string[] BatThrows { get; } = ["우투우타", "우투좌타", "우투양타", "좌투좌타", "좌투우타", "우언우타"];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string _name = original?.Name ?? "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string _backNumber = original?.BackNumber.ToString() ?? "";

    [ObservableProperty]
    private string _position = original?.Position ?? "투수";

    [ObservableProperty]
    private string _batThrow = original?.BatThrow ?? "우투우타";

    [ObservableProperty]
    private string _record = original?.Record ?? "";

    [ObservableProperty]
    private string _imageUrl = original?.ImageUrl ?? "";

    public Player? Result { get; private set; }
    public event Action<bool>? CloseRequested;

    // 이름이 있고 등번호가 0~999 사이 숫자일 때만 true
    private bool CanOk() =>
        !string.IsNullOrWhiteSpace(Name) &&
        int.TryParse(BackNumber, out int number) && number is >= 0 and <= 999;

    // CanOk가 true일 때만 확인 버튼 활성화
    [RelayCommand(CanExecute = nameof(CanOk))]
    private void Ok() {
        Result = new(original?.Id ?? 0, Name.Trim(), int.Parse(BackNumber), Position, BatThrow,
            string.IsNullOrWhiteSpace(Record) ? null : Record.Trim(),
            string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim());
        CloseRequested?.Invoke(true);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(false);

    [RelayCommand]
    private void PickImage() {
        if (pickImage() is { } path) ImageUrl = path;
    }
}
