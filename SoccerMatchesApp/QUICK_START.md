# 🚀 QUICK START GUIDE

## Chạy Nhanh Trong 3 Bước

### Bước 1: Mở Project
```bash
cd SoccerMatchesApp
```

### Bước 2: Build
```bash
dotnet restore
dotnet build
```

### Bước 3: Run
```bash
dotnet run
```

🎉 **Xong!** Ứng dụng sẽ mở và tự động tải dữ liệu.

---

## Hoặc Dùng Visual Studio

1. Double-click file `SoccerMatchesApp.sln`
2. Nhấn `F5`
3. Done! ✅

---

## Giao Diện Ứng Dụng

```
┌─────────────────────────────────────────────────────────┐
│  [Làm mới]  Trạng thái: Đã tải xong  Tổng: 140 trận   │
├─────────────────────────────────────────────────────────┤
│ STT │ Thời Gian        │ Giải Đấu      │ Đội Nhà  vs...│
├─────┼──────────────────┼───────────────┼───────────────┤
│  1  │ 12/17/2025 20:30 │ SEA Games     │ Vietnam vs... │
│  2  │ 12/17/2025 20:00 │ ASEAN Club    │ Lion vs...    │
│  3  │ 12/18/2025 03:30 │ EFL Cup       │ Man City vs...|
│ ... │ ...              │ ...           │ ...           │
├─────────────────────────────────────────────────────────┤
│ Cập nhật lúc: 15:30:45 17/12/2025 - Tổng: 140 trận    │
└─────────────────────────────────────────────────────────┘
```

---

## Các Chức Năng

### 📥 Tải Dữ Liệu
- **Auto**: Tự động khi mở app
- **Manual**: Nhấn nút "Làm mới"

### 🔍 Xem Thông Tin
- **STT**: Số thứ tự
- **Thời gian**: Khi nào trận đấu diễn ra
- **Giải đấu**: Tên giải/cup
- **Đội nhà vs Đội khách**: 2 đội thi đấu
- **Match ID**: ID để tra cứu

### 📊 Bộ Lọc
- Chỉ hiển thị trận **chưa diễn ra** (isLive = false)
- Sắp xếp theo **thời gian**

---

## Các Phím Tắt

- `F5` trong Visual Studio: Build & Run
- `Ctrl+R` trong app: Làm mới (nếu có bind)

---

## Lưu Ý Quan Trọng

⚠️ **Token có thể hết hạn**
- Nếu không load được data
- Cần update token trong `Services/MatchService.cs`

⚠️ **Cần Internet**
- App cần kết nối để gọi API

⚠️ **Chỉ hiện trận chưa đá**
- Filter: `isLive = false`
- Không hiện trận đang live

---

## Troubleshooting

### ❌ "No data"
**Fix**: 
1. Check internet
2. Update token
3. Nhấn "Làm mới"

### ❌ "Build error"
**Fix**:
```bash
dotnet clean
dotnet restore
dotnet build
```

### ❌ "Missing .NET"
**Fix**: Install .NET 6.0 SDK
- Download: https://dotnet.microsoft.com/download/dotnet/6.0

---

## Thông Tin Thêm

📖 Chi tiết: Xem `HUONG_DAN_SU_DUNG.md`
📖 Technical: Xem `SUMMARY.md`
📖 Data flow: Xem `DATA_EXTRACTION.md`

---

## Support

Có lỗi? Check:
1. StatusBar (dưới cùng)
2. Error message (popup)
3. Console output (nếu chạy từ terminal)

---

**Enjoy! 🎉**
