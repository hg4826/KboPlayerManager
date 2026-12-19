# 삼성 라이온즈 선수 관리

GUI프로그래밍 텀 프로젝트(취미 데이터 관리)로 만든 WPF 애플리케이션입니다. 삼성 라이온즈 선수 정보를 SQLite에 저장하고 DataGrid로 보여 주며, 선수를 클릭하면 사진이 표시됩니다.

![선수를 선택한 화면](Screenshots/02_select_image.png)

## 기능

- 선수 목록 조회와 사진 표시
- 선수 추가, 수정, 삭제
- 이름 검색과 포지션 필터
- SQLite 저장 (프로그램을 다시 실행해도 데이터 유지)

## 구조

| 계층 | 파일 | 역할 |
|---|---|---|
| View | `MainWindow.xaml`, `Dialog/PlayerDlg.xaml` | 화면 배치와 데이터 바인딩 |
| ViewModel | `ViewModel/PlayerViewModel.cs`, `Dialog/PlayerDialogViewModel.cs` | 화면의 상태와 동작 |
| Repository | `Repository/SQL/SqlPlayerRepository.cs`, `Repository/EFCore/EfPlayerRepository.cs` | 데이터 읽기와 쓰기 |
| Model | `Model/Player.cs` | 선수 데이터 |

ViewModel은 `IPlayerRepository` 인터페이스를 생성자로 주입받습니다. `MainWindow.xaml.cs`의 한 줄만 바꾸면 SQL 저장소와 EF Core 저장소를 교체할 수 있습니다.

## 실행 방법

1. .NET 10 SDK와 WPF(.NET 데스크톱 개발)가 설치된 Visual Studio 2026에서 `KboPlayerManager.sln`을 엽니다.
2. Ctrl+F5로 실행합니다. 처음 실행하면 선수 16명의 데이터가 든 `players.db`가 실행 파일 옆에 만들어집니다.

선수 사진은 인터넷 주소에서 불러오므로 인터넷 연결이 필요합니다.

## 사용 기술과 출처

- .NET 10, WPF, CommunityToolkit.Mvvm, Microsoft.Data.Sqlite, Microsoft.EntityFrameworkCore.Sqlite
- 선수 사진과 기록: [KBO 공식 홈페이지](https://www.koreabaseball.com/)
- 코드 작성과 테스트에 생성형 AI(Claude)를 활용했습니다.
