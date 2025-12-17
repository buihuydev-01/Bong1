# 📚 SOCCER MATCHES APP - DOCUMENTATION INDEX

## 🎯 Bắt Đầu Nhanh

**Muốn chạy ngay?** → Đọc [QUICK_START.md](QUICK_START.md)

**Cần hướng dẫn chi tiết?** → Đọc [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md)

---

## 📖 Tài Liệu

### 1️⃣ Cho Người Dùng

| File | Mô tả | Độ khó |
|------|-------|--------|
| [**QUICK_START.md**](QUICK_START.md) | Hướng dẫn chạy trong 3 bước | ⭐ Dễ |
| [**README.md**](README.md) | Tổng quan và hướng dẫn cơ bản | ⭐⭐ Trung bình |
| [**HUONG_DAN_SU_DUNG.md**](HUONG_DAN_SU_DUNG.md) | Hướng dẫn chi tiết, FAQ, troubleshooting | ⭐⭐⭐ Chi tiết |

### 2️⃣ Cho Developer

| File | Mô tả | Độ khó |
|------|-------|--------|
| [**SUMMARY.md**](SUMMARY.md) | Tổng quan dự án, công nghệ, cấu trúc | ⭐⭐ Trung bình |
| [**ARCHITECTURE.md**](ARCHITECTURE.md) | Kiến trúc ứng dụng, design patterns | ⭐⭐⭐ Nâng cao |
| [**DATA_EXTRACTION.md**](DATA_EXTRACTION.md) | Chi tiết cách trích xuất dữ liệu từ API | ⭐⭐⭐ Nâng cao |

---

## 🗂️ Cấu Trúc Source Code

### Core Files

| File | Chức năng |
|------|-----------|
| `App.xaml` | Application entry point |
| `App.xaml.cs` | Application startup logic |
| `MainWindow.xaml` | UI layout với DataGrid |
| `MainWindow.xaml.cs` | UI event handlers & logic |

### Models

| File | Chức năng |
|------|-----------|
| `Models/MatchInfo.cs` | Model hiển thị (cho DataGrid) |
| `Models/ApiModels.cs` | Models để parse JSON response |

### Services

| File | Chức năng |
|------|-----------|
| `Services/MatchService.cs` | HTTP service, API calls, data filtering |

### Configuration

| File | Chức năng |
|------|-----------|
| `SoccerMatchesApp.csproj` | Project configuration |
| `SoccerMatchesApp.sln` | Solution file |
| `.gitignore` | Git ignore rules |

---

## 🎓 Learning Path

### Beginner (Người mới)
1. Đọc [QUICK_START.md](QUICK_START.md) - Chạy thử app
2. Đọc [README.md](README.md) - Hiểu app làm gì
3. Xem code trong `MainWindow.xaml` - Giao diện
4. Xem code trong `MainWindow.xaml.cs` - Logic cơ bản

### Intermediate (Trung cấp)
1. Đọc [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md) - Chi tiết sử dụng
2. Đọc [SUMMARY.md](SUMMARY.md) - Tổng quan kỹ thuật
3. Xem code trong `MatchService.cs` - API calls
4. Xem code trong `Models/` - Data structures

### Advanced (Nâng cao)
1. Đọc [ARCHITECTURE.md](ARCHITECTURE.md) - Kiến trúc
2. Đọc [DATA_EXTRACTION.md](DATA_EXTRACTION.md) - Data flow
3. Study design patterns used
4. Plan extensions & improvements

---

## 📋 Checklist Cho Người Mới

### Setup Environment
- [ ] Cài đặt .NET 6.0 SDK
- [ ] Cài đặt Visual Studio 2022 (hoặc VS Code)
- [ ] Clone/Download project
- [ ] Run `dotnet restore`

### Build & Run
- [ ] Build project (`dotnet build`)
- [ ] Run project (`dotnet run`)
- [ ] Test "Làm mới" button
- [ ] Verify data loads

### Understanding Code
- [ ] Đọc `MainWindow.xaml` (UI)
- [ ] Đọc `MainWindow.xaml.cs` (Logic)
- [ ] Đọc `MatchService.cs` (Service)
- [ ] Đọc `Models/` (Data)

### Debugging
- [ ] Set breakpoint in `LoadMatches()`
- [ ] Step through code
- [ ] Watch variables
- [ ] Understand flow

---

## 🔍 Quick Reference

### Làm gì khi...

#### ❓ App không load dữ liệu?
→ Xem [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md) → "Xử lý lỗi thường gặp"

#### ❓ Token hết hạn?
→ Xem [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md) → "Lỗi Token expired"

#### ❓ Muốn thêm tính năng?
→ Xem [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md) → "Mở rộng chức năng"

#### ❓ Muốn hiểu kiến trúc?
→ Xem [ARCHITECTURE.md](ARCHITECTURE.md)

#### ❓ Muốn hiểu data flow?
→ Xem [DATA_EXTRACTION.md](DATA_EXTRACTION.md)

#### ❓ Build error?
→ Xem [QUICK_START.md](QUICK_START.md) → "Troubleshooting"

---

## 📊 Project Statistics

### Code Stats
- **Files**: 7 C# files, 4 XAML files
- **Lines of Code**: ~800 lines
- **Models**: 2 files (6 classes)
- **Services**: 1 file (1 class)
- **Views**: 1 file (1 window)

### Documentation Stats
- **Total Docs**: 7 MD files
- **Total Pages**: ~50 pages
- **Languages**: Vietnamese (primary), English (secondary)

### Features
- ✅ API Integration
- ✅ JSON Parsing
- ✅ Data Filtering
- ✅ DataGrid Display
- ✅ Error Handling
- ✅ Loading States
- ❌ Odds/Betting (future)
- ❌ Auto Refresh (future)
- ❌ Export Excel (future)

---

## 🎯 Common Tasks

### Task 1: Run the app
```bash
dotnet restore
dotnet build
dotnet run
```
**Reference**: [QUICK_START.md](QUICK_START.md)

### Task 2: Update API token
**File**: `Services/MatchService.cs`
**Method**: `BuildVariablesJson()`
**Line**: ~52
**Reference**: [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md)

### Task 3: Add new column to DataGrid
**File**: `MainWindow.xaml`
**Section**: `<DataGrid.Columns>`
**Reference**: [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md)

### Task 4: Change filter logic
**File**: `Services/MatchService.cs`
**Method**: `GetNonLiveMatchesAsync()`
**Line**: `.Where(e => !e.IsLive)`
**Reference**: [DATA_EXTRACTION.md](DATA_EXTRACTION.md)

---

## 🌐 External Resources

### .NET & C#
- [.NET 6.0 Download](https://dotnet.microsoft.com/download/dotnet/6.0)
- [C# Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/)

### WPF
- [WPF Tutorial](https://docs.microsoft.com/en-us/dotnet/desktop/wpf/)
- [DataGrid Guide](https://docs.microsoft.com/en-us/dotnet/api/system.windows.controls.datagrid)

### Tools
- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [VS Code](https://code.visualstudio.com/)
- [Postman](https://www.postman.com/) (for API testing)

---

## 💡 Tips & Tricks

### For Users
1. Nhấn "Làm mới" nếu không thấy data
2. Check StatusBar dưới cùng để xem thông tin
3. Token có thể hết hạn, cần update

### For Developers
1. Set breakpoints để debug
2. Use Fiddler/Postman để test API
3. Read error messages carefully
4. Check StatusBar for runtime info

### For Contributors
1. Follow existing code style
2. Add comments for complex logic
3. Update documentation when changing code
4. Test thoroughly before committing

---

## 🚀 Next Steps

### For Users
1. ✅ Run the app
2. ✅ Explore features
3. ⏭️ Request new features
4. ⏭️ Report bugs

### For Developers
1. ✅ Understand architecture
2. ✅ Read all documentation
3. ⏭️ Add odds/betting info
4. ⏭️ Add auto-refresh
5. ⏭️ Add export to Excel

---

## 📞 Support

### Found a bug?
Create an issue with:
- Error message
- Steps to reproduce
- Expected vs actual behavior

### Need help?
Check:
1. StatusBar (bottom of app)
2. Error popup messages
3. [HUONG_DAN_SU_DUNG.md](HUONG_DAN_SU_DUNG.md) → FAQ

### Want to contribute?
1. Fork repository
2. Create feature branch
3. Make changes
4. Create pull request

---

## 📝 Version History

**v1.0.0** (Dec 17, 2025)
- ✅ Initial release
- ✅ Basic API integration
- ✅ DataGrid display
- ✅ Filter non-live matches

**Future versions**:
- v1.1.0: Add odds/betting info
- v1.2.0: Add auto-refresh
- v1.3.0: Add export to Excel

---

## 📄 License

MIT License - Free to use and modify

---

## 🙏 Acknowledgments

- API Provider: queen-prod.wwyyuuvv22.com
- Framework: Microsoft .NET
- UI: WPF (Windows Presentation Foundation)

---

**Happy Coding! 🎉**

*Last Updated: December 17, 2025*
