# HƯỚNG DẪN SỬ DỤNG CHI TIẾT

## Giới thiệu
Đây là ứng dụng WPF (Windows Presentation Foundation) được viết bằng C# để lấy và hiển thị thông tin các trận bóng đá từ API.

## Cách ứng dụng hoạt động

### 1. Kết nối API
Ứng dụng gửi HTTP GET request đến:
```
https://queen-prod.wwyyuuvv22.com/api
```

Với các parameters:
- **operationName**: EventsQuery (tên operation GraphQL)
- **variables**: Chứa query parameters như:
  - sport: "Soccer" (bóng đá)
  - filter: "All" (tất cả), date: "Today" (hôm nay)
  - lang: "VI_VN" (tiếng Việt)
  - token: Authentication token
- **extensions**: Hash để verify query

### 2. Xử lý Response
Response trả về có cấu trúc:
```json
{
    "data": {
        "events": [
            {
                "id": 9178738,
                "eventCode": "0001-E1214251217002",
                "showTime": "12/17/2025 20:30",
                "isLive": false,
                "homeTeam": {
                    "teamName": "Vietnam (w)"
                },
                "awayTeam": {
                    "teamName": "Philippines (w)"
                },
                "tournament": {
                    "tournamentName": "SEA Games Thailand 2025"
                }
            }
        ]
    }
}
```

### 3. Lọc dữ liệu
Ứng dụng chỉ lấy các trận có:
```csharp
isLive == false  // Chỉ lấy trận chưa đá
```

### 4. Hiển thị
Dữ liệu được hiển thị trong DataGrid với các cột:
- **STT**: Số thứ tự tự động
- **Thời gian**: Từ field `showTime`
- **Giải đấu**: Từ `tournament.tournamentName`
- **Đội nhà**: Từ `homeTeam.teamName`
- **VS**: Cố định "vs"
- **Đội khách**: Từ `awayTeam.teamName`
- **Match ID**: Từ field `id`

## Chi tiết các file code

### 1. MainWindow.xaml
Giao diện chính với:
- Button "Làm mới" để reload data
- DataGrid hiển thị danh sách trận
- StatusBar hiển thị thông tin

### 2. MainWindow.xaml.cs
Logic xử lý UI:
- `Window_Loaded`: Tự động load khi mở app
- `BtnRefresh_Click`: Load lại khi nhấn nút
- `LoadMatches()`: Gọi service và cập nhật UI

### 3. Models/MatchInfo.cs
Model để hiển thị trong DataGrid:
```csharp
public class MatchInfo
{
    public int RowNumber { get; set; }        // STT
    public long MatchId { get; set; }         // ID trận
    public string ShowTime { get; set; }      // Thời gian
    public string TournamentName { get; set; } // Giải đấu
    public string HomeTeam { get; set; }      // Đội nhà
    public string AwayTeam { get; set; }      // Đội khách
}
```

### 4. Models/ApiModels.cs
Models để parse JSON từ API:
- `ApiResponse`: Root object
- `DataWrapper`: Chứa events array
- `Event`: Thông tin một trận đấu
- `Team`: Thông tin đội
- `Tournament`: Thông tin giải đấu

### 5. Services/MatchService.cs
Service xử lý API:
- `GetNonLiveMatchesAsync()`: Lấy dữ liệu và lọc
- `BuildVariablesJson()`: Tạo variables parameter
- `BuildExtensionsJson()`: Tạo extensions parameter

## Cách build và chạy

### Cách 1: Dùng Visual Studio
1. Mở file `SoccerMatchesApp.sln`
2. Nhấn F5 hoặc nút ▶ để chạy
3. Hoặc Build > Build Solution, sau đó chạy file .exe trong thư mục bin

### Cách 2: Dùng Command Line
```bash
# Di chuyển vào thư mục project
cd SoccerMatchesApp

# Restore packages
dotnet restore

# Build
dotnet build -c Release

# Chạy
dotnet run
```

### Cách 3: Tạo file .exe
```bash
# Publish self-contained app
dotnet publish -c Release -r win-x64 --self-contained true

# File .exe sẽ ở trong:
# bin/Release/net6.0-windows/win-x64/publish/
```

## Xử lý lỗi thường gặp

### 1. Lỗi "Token expired"
**Nguyên nhân**: Token trong API request đã hết hạn

**Cách fix**: 
- Mở file `Services/MatchService.cs`
- Tìm method `BuildVariablesJson()`
- Thay token mới vào field "token"

### 2. Lỗi "Cannot connect to API"
**Nguyên nhân**: Không kết nối được server

**Cách fix**:
- Kiểm tra internet
- Kiểm tra firewall/antivirus
- Thử truy cập URL trong browser

### 3. Lỗi "No data returned"
**Nguyên nhân**: API không trả về dữ liệu hoặc format thay đổi

**Cách fix**:
- Kiểm tra response trong Fiddler/Postman
- Cập nhật ApiModels.cs nếu format thay đổi

## Mở rộng chức năng

### Thêm filter theo giải đấu
Trong `MainWindow.xaml` thêm ComboBox:
```xml
<ComboBox x:Name="cmbTournament" SelectionChanged="CmbTournament_Changed"/>
```

Trong `MainWindow.xaml.cs`:
```csharp
private void CmbTournament_Changed(object sender, SelectionChangedEventArgs e)
{
    var filtered = _allMatches
        .Where(m => m.TournamentName == selectedTournament)
        .ToList();
    dgMatches.ItemsSource = filtered;
}
```

### Thêm auto refresh
```csharp
private DispatcherTimer _timer;

private void InitAutoRefresh()
{
    _timer = new DispatcherTimer();
    _timer.Interval = TimeSpan.FromMinutes(5); // 5 phút
    _timer.Tick += async (s, e) => await LoadMatches();
    _timer.Start();
}
```

### Export ra Excel
Cài package:
```bash
dotnet add package ClosedXML
```

Code:
```csharp
private void ExportToExcel()
{
    var workbook = new XLWorkbook();
    var worksheet = workbook.Worksheets.Add("Matches");
    
    // Header
    worksheet.Cell(1, 1).Value = "STT";
    worksheet.Cell(1, 2).Value = "Thời gian";
    // ... other headers
    
    // Data
    int row = 2;
    foreach (var match in _matches)
    {
        worksheet.Cell(row, 1).Value = match.RowNumber;
        worksheet.Cell(row, 2).Value = match.ShowTime;
        // ... other columns
        row++;
    }
    
    workbook.SaveAs("matches.xlsx");
}
```

## FAQ

**Q: Tại sao không có trận nào hiển thị?**
A: Có thể do:
- Token hết hạn
- Không có trận nào với isLive = false
- API đang bảo trì

**Q: Làm sao lấy được odds (tỷ giá)?**
A: Cần thêm một API request riêng với match ID để lấy chi tiết odds. Sẽ update ở phiên bản sau.

**Q: App có tự động cập nhật không?**
A: Hiện tại chưa, bạn cần nhấn "Làm mới". Có thể thêm auto-refresh như hướng dẫn ở trên.

**Q: Có thể lọc theo thời gian không?**
A: Có thể, thêm filter trong LINQ query:
```csharp
.Where(m => DateTime.Parse(m.ShowTime) > DateTime.Now)
```

## Liên hệ hỗ trợ
Nếu gặp vấn đề, vui lòng:
1. Kiểm tra log trong StatusBar
2. Thử nhấn "Làm mới" nhiều lần
3. Restart ứng dụng
4. Kiểm tra token có còn hợp lệ không
