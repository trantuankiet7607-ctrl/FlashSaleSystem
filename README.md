# FlashSaleSystem — Hệ Thống Xử Lý Đơn Hàng Flash Sale

Đồ án môn học **Cấu trúc dữ liệu và Giải thuật** (Mã LHP: `26C1INF50900706`) — Đại học Kinh tế TP. Hồ Chí Minh (UEH).
- **Chuyên ngành:** Khoa Học Dữ Liệu — Khóa K51
- **Giảng viên hướng dẫn:** TS. Nguyễn Thành Huy

---

## 1. Giới thiệu bài toán & Kiến trúc 4 chặng
Hệ thống mô phỏng luồng tiếp nhận và xử lý đơn hàng cường độ cao trong sự kiện mở bán chớp nhoáng (**Flash Sale**) bằng ngôn ngữ **C# (.NET 10)**, kết hợp 4 cấu trúc dữ liệu và giải thuật trọng tâm vào một quy trình 4 chặng khép kín:

1. **Chặng 1 — Điều tiết lưu lượng (`CircularQueue<Order>`):** Tiếp nhận đơn hàng theo chuẩn FIFO với độ phức tạp $O(1)$ khấu hao, tự động từ chối đơn vượt ngưỡng `QueueCapacity` (**Ràng buộc R1**) và giải phóng tham chiếu `default!` khi rút đơn để hỗ trợ GC.
2. **Chặng 2 — Lọc trùng mã đơn (`HashTableChaining`):** Loại bỏ tức thì các đơn gửi trùng `OrderId` theo nguyên tắc *first-request-wins* với độ phức tạp trung bình $O(1)$ (tính hash 1 lần trong `Add()`, tự động `Resize` khi hệ số tải vượt `0,75`, **Ràng buộc R2**).
3. **Chặng 3 — Sắp xếp ưu tiên khách VIP (`MergeSort`):** Đưa toàn bộ khách hàng VIP (`IsVip = true`) lên đầu danh sách xét duyệt mà vẫn bảo toàn thứ tự tiếp nhận FIFO cho các đơn cùng hạng nhờ tính ổn định (*Stable*, $O(N \log N)$, **Ràng buộc R3**).
4. **Chặng 4 — Tra cứu sản phẩm, đồng bộ giá & trừ tồn kho (`BinarySearchTree`):** Kiểm tra khóa sản phẩm trên cây BST khử đệ quy ($O(\log M)$, xáo trộn Fisher-Yates khi nạp để tránh suy biến, chặn trùng khóa số), đồng bộ đơn giá niêm yết kiểu `decimal` từ `Product.Price` và trừ tồn kho đảm bảo bất biến `Stock >= 0` (**Ràng buộc R4**).

Song song với luồng chính, hệ thống cài đặt các cấu trúc và thuật toán đối chứng (`ListQueue<T>`, `BinarySearch`, `SentinelSearch` tại chỗ $O(1)$ RAM, `QuickSort` khử đệ quy đuôi $O(\log N)$ ngăn xếp, `InsertionSort`, `BST` suy biến và `List.Contains`) để thực nghiệm đối chiếu tốc độ và bộ nhớ cấp phát.

---

## 2. Cấu trúc thư mục dự án
```text
FlashSaleSystem/
├── Models/
│   ├── Order.cs                # Thực thể đơn hàng (OrderId, CustomerId, ProductId, Quantity, Price, TotalAmount, IsVip, CreatedAt)
│   └── Product.cs              # Thực thể sản phẩm (ProductId, Name, Price kiểu decimal, Stock)
├── DataStructures/
│   ├── CircularQueue.cs        # Hàng đợi vòng CircularQueue<T> & lớp đối chứng ListQueue<T>
│   ├── HashTableChaining.cs    # Bảng băm nối kết xử lý đụng độ & tự động Resize
│   └── BinarySearchTree.cs     # Cây nhị phân tìm kiếm khử đệ quy (Them, TimKiem, ChieuCao)
├── Algorithms/
│   ├── SearchAlgorithms.cs     # BinarySearch O(log N) & SentinelSearch tại chỗ O(N) thời gian, O(1) bộ nhớ
│   └── SortAlgorithms.cs       # MergeSort ổn định, QuickSort khử đệ quy đuôi O(log N) stack & InsertionSort
├── Services/
│   ├── DataGenerator.cs        # Sinh dữ liệu đơn hàng giả lập theo seed (khoảng 5% trùng, 10% VIP)
│   ├── FlashSaleEngine.cs      # Bộ điều phối 4 chặng, tách 6 bộ đếm kết quả (tổng = TotalIncoming)
│   └── BenchmarkRunner.cs      # Đo thời gian trung vị (Stopwatch + warm-up JIT) & bộ nhớ cấp phát trên luồng
├── Tests/
│   └── TestCases.cs            # Bộ 15 kịch bản kiểm thử tự động (TC01 - TC15)
└── Program.cs                  # Giao diện Console tương tác 4 lựa chọn (1, 2, 3, 0)
```

---

## 3. Yêu cầu môi trường & Hướng dẫn khởi chạy
### Yêu cầu
- **.NET 10.0 SDK** trở lên (hoặc mở trực tiếp trên **GitHub Codespaces** / **VS Code**).

### Biên dịch và chạy chương trình (khuyến nghị cấu hình Release)
```bash
git clone [https://github.com/trantuankiet7607-ctrl/FlashSaleSystem.git](https://github.com/trantuankiet7607-ctrl/FlashSaleSystem.git)
cd FlashSaleSystem
dotnet run -c Release --project FlashSaleSystem
```
> **Lưu ý:** Luôn chạy kèm cờ `-c Release` để bật tối ưu hóa trình biên dịch JIT, giúp kết quả đo Benchmark phản ánh chính xác hiệu năng thực tế.

### Ý nghĩa các chức năng trên Menu
- Nhập `1`: Chạy mô phỏng luồng Flash Sale (`1.000` đơn hàng, `seed = 1`, `50` sản phẩm, tồn kho `15/SP`, đơn giá `i × 100.000đ`).
  - Kết quả chuẩn: `279` đơn thành công, `61` đơn trùng, `660` đơn hết hàng, `0` sai mã SP, `0` SL $\le 0$, `0` rớt hàng đợi (tổng 6 bộ đếm kết quả = `1.000`).
- Nhập `2`: Chạy Benchmark đo thời gian thực thi trung vị (`ms`) sau 2 lần làm nóng JIT và bộ nhớ cấp phát trên luồng (`KB`) ở hai quy mô `N = 1.000` và `N = 10.000` (gồm cả đối chứng `BST tăng dần suy biến`).
- Nhập `3`: Chạy toàn bộ **15 Test Cases** kiểm thử tự động (`TC01` – `TC15`), kiểm chứng nghiệp vụ, thuật toán, độ ổn định và toàn bộ bất biến `R1`–`R4`.
- Nhập `0`: Thoát chương trình.

---

## 4. Tóm tắt kết quả thực nghiệm (Release)
- **Kiểm thử tự động:** Đạt **15/15 PASS** (`TC01`–`TC15`).
- **Hiệu năng tại `N = 10.000`:**
  - `CircularQueue` (`0,516 ms`) nhanh gấp **18,93×** `ListQueue` (`9,768 ms`).
  - `HashTableChaining` (`0,103 ms`) nhanh gấp **186,78×** `SentinelSearch` (`19,238 ms`) và **1,81×** `BinarySearch` (`0,186 ms`); cả 3 đều cấp phát `0,0 KB` khi truy vấn.
  - `MergeSort` (`2,280 ms`, cấp phát `78,1 KB` mảng tạm) nhanh gấp **29,69×** `InsertionSort` (`67,688 ms`) và bảo toàn tính ổn định so với `QuickSort` (`1,725 ms`).
  - `BinarySearchTree` cân đối (`0,109 ms`) nhanh gấp **115,70×** `BST` chèn tăng dần suy biến (`12,611 ms`) và **3,84×** `List.Contains` (`0,419 ms`).

---

## 5. Danh sách thành viên thực hiện
| STT | Họ và tên | MSSV | Phụ trách chính |
| :---: | :--- | :---: | :--- |
| 1 | Nguyễn Gia Khang | `31251021882` | `CircularQueue<T>`, `ListQueue<T>`, `DataGenerator.cs` |
| 2 | Nguyễn Văn Đạt | `31241028155` | `HashTableChaining.cs`, `SearchAlgorithms.cs` |
| 3 | Nguyễn Hoàng Nam Quân | `31251021641` | `BinarySearchTree.cs`, `SortAlgorithms.cs` |
| 4 | Trần Tuấn Kiệt | `31251021286` | `Models`, `FlashSaleEngine.cs`, `BenchmarkRunner.cs`, `TestCases.cs`, `Program.cs` |

---

## 6. Khai báo sử dụng công cụ AI
Nhóm sử dụng **Google Gemini** để hỗ trợ rà soát lỗi logic biên, gợi ý mở rộng bộ kiểm thử lên 15 test cases và chuẩn hóa bố cục báo cáo. Toàn bộ cấu trúc dữ liệu lõi, thuật toán, kiểm thử (`15/15 PASS`) và số liệu thực nghiệm đều do nhóm trực tiếp cài đặt, đối chiếu và chịu trách nhiệm hoàn toàn.
