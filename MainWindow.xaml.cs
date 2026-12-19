using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;

namespace KboPlayerManager;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        // 저장소와 대화상자 처리 delegate를 ViewModel에 주입 (생성자 DI)
        // 저장 방식을 바꾸려면 이 한 줄만 교체하면 됨
        // IPlayerRepository repository = new EfPlayerRepository();
        IPlayerRepository repository = new SqlPlayerRepository();
        DataContext = new PlayerViewModel(repository, ShowPlayerDialog, Confirm);
    }

    private Player? ShowPlayerDialog(Player? original) {
        var viewModel = new PlayerDialogViewModel(original, PickImage);
        var dialog = new PlayerDlg(viewModel) { Owner = this };
        return dialog.ShowDialog() == true ? viewModel.Result : null;
    }

    private static string? PickImage() {
        OpenFileDialog dialog = new() {
            Title = "선수 이미지 선택",
            Filter = "이미지 파일|*.png;*.jpg;*.jpeg;*.bmp;*.gif"
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    private bool Confirm(string message) =>
        MessageBox.Show(this, message, "확인", MessageBoxButton.YesNo, MessageBoxImage.Question)
            == MessageBoxResult.Yes;

    // 추가하거나 수정한 선수가 목록의 보이지 않는 위치에 있으면 그 행까지 스크롤
    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e) {
        if (sender is DataGrid { SelectedItem: { } item } grid) grid.ScrollIntoView(item);
    }

    private void OnClose(object sender, ExecutedRoutedEventArgs e) => Close();

    // 사용한 이미지, 데이터, 오픈 소스의 출처 표시
    private void OnHelp(object sender, ExecutedRoutedEventArgs e) =>
        MessageBox.Show(this, """
            삼성 라이온즈 선수 관리
            WPF + MVVM + SQLite

            [선수 사진, 기록 출처]
            KBO 공식 홈페이지 (www.koreabaseball.com)

            [오픈 소스]
            CommunityToolkit.Mvvm (MIT License)
            Microsoft.Data.Sqlite (MIT License)
            Microsoft.EntityFrameworkCore.Sqlite (MIT License)
            """, "프로그램 정보");
}
