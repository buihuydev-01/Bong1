# Ứng Dụng Lấy Thông Tin Trận Đấu Bóng Đá

## Mô tả
Ứng dụng C# WPF để lấy và hiển thị danh sách các trận bóng đá có trạng thái **isLive: False** (chưa diễn ra).

## Tính năng
- ✅ Lấy dữ liệu từ API với các header cần thiết
- ✅ Lọc chỉ các trận đấu chưa diễn ra (isLive = false)
- ✅ Hiển thị thông tin:
  - **STT**: Số thứ tự
  - **Thời gian**: Thời gian diễn ra trận đấu
  - **Giải đấu**: Tên giải đấu
  - **Đội nhà vs Đội khách**: Tên 2 đội thi đấu
  - **Match ID**: ID của trận đấu
- ✅ Giao diện bảng đẹp mắt với màu sắc phân biệt
- ✅ Nút làm mới để cập nhật dữ liệu
- ✅ Hiển thị số lượng trận đấu
- ✅ Status bar hiển thị thông tin trạng thái

## Yêu cầu hệ thống
- .NET 6.0 hoặc cao hơn
- Windows 10/11
- Visual Studio 2022 (khuyến nghị)

## Cách sử dụng

### 1. Build dự án
```bash
cd SoccerMatchesApp
dotnet restore
dotnet build
```

### 2. Chạy ứng dụng
```bash
dotnet run
```

Hoặc mở file `.csproj` trong Visual Studio và nhấn F5.

### 3. Sử dụng
- Khi ứng dụng khởi động, nó sẽ tự động tải dữ liệu
- Nhấn nút **"Làm mới"** để cập nhật dữ liệu mới
- Xem danh sách các trận đấu trong bảng

## Cấu trúc dự án
```
SoccerMatchesApp/
├── App.xaml                    # Application entry point
├── App.xaml.cs
├── MainWindow.xaml             # Main UI
├── MainWindow.xaml.cs          # UI logic
├── Models/
│   ├── MatchInfo.cs           # Model hiển thị
│   └── ApiModels.cs           # Models cho API response
├── Services/
│   └── MatchService.cs        # Service gọi API
└── SoccerMatchesApp.csproj    # Project file
```

## API Endpoint
```
https://queen-prod.wwyyuuvv22.com/api
```

### Parameters:
- `operationName`: EventsQuery
- `variables`: JSON chứa query parameters (sport, filter, token...)
- `extensions`: persistedQuery với sha256Hash

## Lưu ý
- Token trong request có thể hết hạn, cần cập nhật token mới trong file `MatchService.cs`
- Dữ liệu chỉ lấy các trận có `isLive = false`
- Hiện tại chưa lấy thông tin tỷ giá (odds), sẽ được thêm vào sau

## Mở rộng trong tương lai
- [ ] Thêm cột hiển thị tỷ giá (odds)
- [ ] Thêm filter theo giải đấu
- [ ] Thêm tìm kiếm theo tên đội
- [ ] Auto refresh mỗi X phút
- [ ] Export dữ liệu ra Excel
- [ ] Hiển thị trận đang live (isLive = true) riêng

## License
Free to use

## Liên hệ
Nếu có vấn đề, vui lòng tạo issue.
