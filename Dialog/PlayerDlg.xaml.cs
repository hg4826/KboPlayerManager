using System.Windows;

namespace KboPlayerManager;

public partial class PlayerDlg : Window {
    public PlayerDlg(PlayerDialogViewModel viewModel) {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.CloseRequested += OnCloseRequested;
        Closed += (_, _) => viewModel.CloseRequested -= OnCloseRequested;
    }

    // DialogResult에 값을 할당하면 창이 닫힘
    private void OnCloseRequested(bool accepted) => DialogResult = accepted;
}
