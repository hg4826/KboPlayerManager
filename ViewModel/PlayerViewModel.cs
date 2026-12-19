using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace KboPlayerManager;

// 메인 화면 로직. 저장소와 대화상자를 모두 생성자로 주입받음 (생성자 DI)
// showDialog: 수정할 선수(추가일 때는 null)를 받아 입력 결과를 반환. 취소하면 null
// confirm: 메시지를 보여주고 사용자가 동의하면 true 반환
public partial class PlayerViewModel(
    IPlayerRepository repository,
    Func<Player?, Player?> showDialog,
    Func<string, bool> confirm
) : ObservableObject {
    private const string AllPositions = "전체";

    public string[] PositionFilters { get; } = [AllPositions, "투수", "포수", "내야수", "외야수"];

    [ObservableProperty]
    private ObservableCollection<Player> _players = new(repository.GetAll());

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private Player? _selectedPlayer;

    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private string _positionFilter = AllPositions;

    [ObservableProperty]
    private string _statusText = "선수를 선택하면 사진이 표시됩니다.";

    // 검색어나 포지션이 바뀌면 자동으로 호출됨 (소스 생성기가 만든 partial 메서드)
    partial void OnSearchTextChanged(string value) => Reload(SelectedPlayer?.Id);
    partial void OnPositionFilterChanged(string value) => Reload(SelectedPlayer?.Id);

    // DB에서 다시 읽고, 조건에 맞는 선수만 남긴 뒤 선택 상태를 복원
    private void Reload(int? selectedId) {
        string keyword = SearchText.Trim();

        Players = new(repository.GetAll().Where(p =>
            (PositionFilter == AllPositions || p.Position == PositionFilter) &&
            p.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)));

        SelectedPlayer = Players.FirstOrDefault(p => p.Id == selectedId);
    }

    [RelayCommand]
    private void Add() {
        if (showDialog(null) is not { } item) return;

        int id = repository.Add(item);
        ClearFilter(); // 검색 조건에 맞지 않는 선수를 추가해도 목록에 보이도록 조건 해제
        Reload(id);
        StatusText = $"{item.Name.WithSubject()} 추가되었습니다.";
    }

    // 선택된 행이 있으면 true. 수정, 삭제 버튼 활성화 조건
    private bool HasSelection() => SelectedPlayer is not null;

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Edit() {
        if (SelectedPlayer is not { } selected) return;
        if (showDialog(selected) is not { } item) return;

        repository.Update(item);
        Reload(item.Id);
        StatusText = $"{item.Name.WithSubject()} 수정되었습니다.";
    }

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Remove() {
        if (SelectedPlayer is not { } selected) return;
        if (!confirm($"{selected.Name.WithObject()} 삭제할까요?")) return;

        repository.Remove(selected.Id);
        Reload(null);
        StatusText = $"{selected.Name.WithSubject()} 삭제되었습니다.";
    }

    [RelayCommand]
    private void ClearFilter() {
        SearchText = "";
        PositionFilter = AllPositions;
    }
}
