# PHÂN TÍCH VÀ TRÍCH XUẤT DỮ LIỆU TỪ API RESPONSE

## Cấu trúc JSON Response

API trả về một JSON object với cấu trúc như sau:

```json
{
    "data": {
        "events": [
            {
                "id": 9178738,
                "eventCode": "0001-E1214251217002",
                "eventDate": "2025-12-17T00:00:00",
                "showTime": "12/17/2025 20:30",
                "isLive": false,
                "realKickoffTime": "2025-12-17T08:30:00.1000000",
                "homeTeam": {
                    "teamName": "Vietnam (w)"
                },
                "awayTeam": {
                    "teamName": "Philippines (w)"
                },
                "tournament": {
                    "id": 507916,
                    "tournamentName": "SEA Games Thailand 2025 - Women Football",
                    "tournamentInfo": "",
                    "tournamentSize": "Small"
                },
                "marketTypeCount": [...],
                "mainMarketEventResult": {...},
                "stream": null
            }
        ]
    }
}
```

## Các Trường Dữ Liệu Được Trích Xuất

### 1. **ID (Match ID)**
- **Field JSON**: `id`
- **Type**: `long` (số nguyên dài)
- **Ví dụ**: `9178738`
- **Mục đích**: Định danh duy nhất cho mỗi trận đấu
- **Hiển thị**: Cột "Match ID" trong bảng

**Code trích xuất**:
```csharp
MatchId = e.Id  // Direct mapping
```

### 2. **Thời Gian (Show Time)**
- **Field JSON**: `showTime`
- **Type**: `string`
- **Format**: `"MM/DD/YYYY HH:mm"`
- **Ví dụ**: `"12/17/2025 20:30"`
- **Mục đích**: Thời gian trận đấu sẽ diễn ra
- **Hiển thị**: Cột "Thời Gian" (màu đỏ, in đậm)

**Code trích xuất**:
```csharp
ShowTime = e.ShowTime
```

### 3. **Đội Nhà (Home Team)**
- **Field JSON**: `homeTeam.teamName`
- **Type**: `string`
- **Ví dụ**: `"Vietnam (w)"`, `"Manchester City"`
- **Mục đích**: Tên đội thi đấu sân nhà
- **Hiển thị**: Cột "Đội Nhà" (căn phải, in đậm)

**Code trích xuất**:
```csharp
HomeTeam = e.HomeTeam?.TeamName ?? "N/A"
// Sử dụng null-coalescing để tránh null reference
```

### 4. **Đội Khách (Away Team)**
- **Field JSON**: `awayTeam.teamName`
- **Type**: `string`
- **Ví dụ**: `"Philippines (w)"`, `"Brentford"`
- **Mục đích**: Tên đội thi đấu sân khách
- **Hiển thị**: Cột "Đội Khách" (in đậm)

**Code trích xuất**:
```csharp
AwayTeam = e.AwayTeam?.TeamName ?? "N/A"
```

### 5. **Giải Đấu (Tournament Name)**
- **Field JSON**: `tournament.tournamentName`
- **Type**: `string`
- **Ví dụ**: `"SEA Games Thailand 2025"`, `"ENGLISH FOOTBALL LEAGUE CUP"`
- **Mục đích**: Tên giải đấu/cup
- **Hiển thị**: Cột "Giải Đấu" (in đậm)

**Code trích xuất**:
```csharp
TournamentName = e.Tournament?.TournamentName ?? "N/A"
```

### 6. **Trạng Thái Live (Is Live)**
- **Field JSON**: `isLive`
- **Type**: `bool` (true/false)
- **Ví dụ**: `false`
- **Mục đích**: Xác định trận đang diễn ra hay chưa
- **Sử dụng**: Để lọc, chỉ lấy trận chưa đá

**Code trích xuất & filter**:
```csharp
.Where(e => !e.IsLive)  // Chỉ lấy trận chưa diễn ra
```

### 7. **Event Code**
- **Field JSON**: `eventCode`
- **Type**: `string`
- **Ví dụ**: `"0001-E1214251217002"`
- **Mục đích**: Mã code của event
- **Sử dụng**: Lưu trữ, không hiển thị

**Code trích xuất**:
```csharp
EventCode = e.EventCode
```

## Các Trường KHÔNG Được Trích Xuất (Hiện Tại)

### 1. **Tỷ Giá (Odds)**
- **Field JSON**: `marketTypeCount`, các fields khác
- **Lý do**: Yêu cầu API request riêng
- **Plan**: Sẽ thêm ở phiên bản sau

### 2. **Tỷ Số Live**
- **Field JSON**: `mainMarketEventResult.liveHomeScore`, `liveAwayScore`
- **Lý do**: Chỉ áp dụng cho trận live (isLive = true)

### 3. **Thông Tin Stream**
- **Field JSON**: `stream.videoUrl`
- **Lý do**: Không cần thiết cho mục đích hiện tại

### 4. **Tournament Info**
- **Field JSON**: `tournament.tournamentInfo`
- **Lý do**: Thông tin phụ, không hiển thị

## Quy Trình Trích Xuất Hoàn Chỉnh

### Bước 1: HTTP Request
```csharp
var response = await _httpClient.GetAsync(requestUrl);
response.EnsureSuccessStatusCode();
```

### Bước 2: Read JSON String
```csharp
var jsonContent = await response.Content.ReadAsStringAsync();
```

### Bước 3: Deserialize JSON
```csharp
var apiResponse = JsonSerializer.Deserialize<ApiResponse>(jsonContent, 
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });
```

### Bước 4: Null Check
```csharp
if (apiResponse?.Data?.Events == null)
{
    return new List<MatchInfo>();
}
```

### Bước 5: Filter & Transform
```csharp
var nonLiveMatches = apiResponse.Data.Events
    .Where(e => !e.IsLive)              // FILTER: Chỉ lấy isLive = false
    .Select(e => new MatchInfo          // TRANSFORM: Convert sang MatchInfo
    {
        MatchId = e.Id,
        EventCode = e.EventCode,
        ShowTime = e.ShowTime,
        HomeTeam = e.HomeTeam?.TeamName ?? "N/A",
        AwayTeam = e.AwayTeam?.TeamName ?? "N/A",
        TournamentName = e.Tournament?.TournamentName ?? "N/A",
        IsLive = e.IsLive
    })
    .OrderBy(m => m.ShowTime)           // SORT: Sắp xếp theo thời gian
    .ToList();
```

### Bước 6: Return Result
```csharp
return nonLiveMatches;
```

## Mapping Table

| JSON Path | C# Property | Display Column | Notes |
|-----------|-------------|----------------|-------|
| `data.events[].id` | `MatchId` | Match ID | long number |
| `data.events[].showTime` | `ShowTime` | Thời Gian | Red color |
| `data.events[].homeTeam.teamName` | `HomeTeam` | Đội Nhà | Right aligned |
| `data.events[].awayTeam.teamName` | `AwayTeam` | Đội Khách | Left aligned |
| `data.events[].tournament.tournamentName` | `TournamentName` | Giải Đấu | Bold font |
| `data.events[].eventCode` | `EventCode` | (hidden) | Not displayed |
| `data.events[].isLive` | `IsLive` | (filter) | Used for filtering |
| (auto) | `RowNumber` | STT | Auto-generated |

## Ví Dụ Thực Tế

### Input JSON (một event):
```json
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
```

### Output MatchInfo Object:
```csharp
new MatchInfo
{
    RowNumber = 1,                    // Auto-generated
    MatchId = 9178738,                // From id
    ShowTime = "12/17/2025 20:30",   // From showTime
    HomeTeam = "Vietnam (w)",         // From homeTeam.teamName
    AwayTeam = "Philippines (w)",     // From awayTeam.teamName
    TournamentName = "SEA Games Thailand 2025",  // From tournament.tournamentName
    EventCode = "0001-E1214251217002", // From eventCode
    IsLive = false                    // From isLive
}
```

### Display in DataGrid:

| STT | Thời Gian | Giải Đấu | Đội Nhà | VS | Đội Khách | Match ID |
|-----|-----------|----------|---------|----|-----------| ---------|
| 1 | 12/17/2025 20:30 | SEA Games Thailand 2025 | Vietnam (w) | vs | Philippines (w) | 9178738 |

## Error Handling

### Null Safety:
```csharp
HomeTeam = e.HomeTeam?.TeamName ?? "N/A"
```
- Nếu `homeTeam` là null → "N/A"
- Nếu `teamName` là null → "N/A"
- Ngăn chặn NullReferenceException

### Empty Check:
```csharp
if (apiResponse?.Data?.Events == null)
{
    return new List<MatchInfo>();
}
```
- Kiểm tra từng level: apiResponse → Data → Events
- Return empty list thay vì throw exception

### Try-Catch:
```csharp
try
{
    var matches = await _matchService.GetNonLiveMatchesAsync();
    // Process matches...
}
catch (Exception ex)
{
    MessageBox.Show($"Lỗi: {ex.Message}");
}
```
- Bắt mọi exception
- Hiển thị message thân thiện cho user

## Performance Considerations

### 1. **LINQ Lazy Evaluation**
```csharp
.Where(e => !e.IsLive)     // Lazy - chưa execute
.Select(e => new MatchInfo) // Lazy - chưa execute
.OrderBy(m => m.ShowTime)   // Lazy - chưa execute
.ToList();                  // Execute tất cả cùng lúc
```

### 2. **Async/Await**
```csharp
await _httpClient.GetAsync(requestUrl)  // Non-blocking
```
- UI không bị freeze trong khi chờ API

### 3. **ObservableCollection**
```csharp
_matches.Add(match);  // Auto-update UI
```
- Không cần manual refresh DataGrid

## Testing Data

Với response sample có 100+ events, sau khi filter:
- **Total events**: ~150
- **Live events (isLive = true)**: ~10
- **Non-live events (isLive = false)**: ~140
- **Display in app**: 140 rows

## Summary

**Dữ liệu được trích xuất**:
✅ ID trận đấu (id)
✅ Thời gian (showTime)
✅ Đội nhà (homeTeam.teamName)
✅ Đội khách (awayTeam.teamName)
✅ Giải đấu (tournament.tournamentName)
✅ Event code (eventCode)

**Bộ lọc áp dụng**:
✅ isLive = false (chỉ lấy trận chưa đá)

**Sắp xếp**:
✅ Theo ShowTime (thời gian)

**Hiển thị**:
✅ Trong DataGrid với 7 cột
✅ STT tự động
✅ Styling đẹp mắt
