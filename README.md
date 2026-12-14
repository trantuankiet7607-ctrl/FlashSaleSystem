# FlashSaleSystem — Hệ Thống Xử Lý Đơn Hàng Flash Sale

Đồ án môn học **Cấu trúc dữ liệu và Giải thuật** (Mã LHP: `26C1INF50900706`) — Đại học Kinh tế TP. Hồ Chí Minh (UEH).
**Giảng viên hướng dẫn:** TS. Nguyễn Thành Huy.

## 1. Giới thiệu bài toán
Hệ thống mô phỏng luồng tiếp nhận và xử lý đơn hàng cường độ cao trong sự kiện mở bán chớp nhoáng (**Flash Sale**) bằng ngôn ngữ **C# (.NET 10)**, kết hợp 4 cấu trúc dữ liệu và giải thuật trọng tâm vào một quy trình 4 chặng khép kín:

1. **Chặng 1 — Điều tiết lưu lượng (`CircularQueue<Order>`):** Tiếp nhận đơn hàng theo chuẩn FIFO với độ phức tạp $O(1)$ khấu hao, tự động từ chối đơn vượt ngưỡng `QueueCapacity` (ràng buộc `R1`) và giải phóng tham chiếu `default!` khi rút đơn.
2. **Chặng 2 — Lọc trùng mã đơn (`HashTableChaining`):** Loại bỏ tức thì các đơn gửi trùng `OrderId` theo nguyên tắc *first-request-wins* với độ phức tạp trung bình $O(1)$ (tính hash 1 lần, tự động `Resize` khi hệ số tải vượt `0,75`, ràng buộc `R2`).
3. **Chặng 3 — Sắp xếp ưu tiên khách VIP (`MergeSort`):** Đưa toàn bộ khách hàng VIP (`IsVip = true`) lên đầu danh sách xét duyệt mà vẫn bảo toàn thứ tự tiếp nhận FIFO cho các đơn cùng hạng nhờ tính ổn định (*Stable*, $O(N \log N)$, ràng buộc `R3`).
4. **Chặng 4 — Tra cứu sản phẩm, đồng bộ giá & trừ tồn kho (`BinarySearchTree`):** Kiểm tra khóa sản phẩm trên cây BST khử đệ quy ($O(\log M)$, xáo trộn Fisher-Yates khi nạp để tránh suy biến), đồng bộ đơn giá niêm yết kiểu `decimal` từ `Product.Price` và trừ tồn kho đảm bảo bất biến `Stock >= 0` (ràng buộc `R4`).

## 2. Cấu trúc thư mục dự án
```text
FlashSaleSystem/
├── Models/
│   ├── Order.cs                # Thực thể đơn hàng (OrderId, ProductId, Quantity, Price, TotalAmount, IsVip, CreatedAt)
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
│   └── BenchmarkRunner.cs      # Đo thời gian trung vị (Stopwatch + warm-up JIT) & bộ nhớ cấp phát
├── Tests/
│   └── TestCases.cs            # Bộ 15 kịch bản kiểm thử tự động (TC01 - TC15)
└── Program.cs                  # Giao diện Console tương tác 4 lựa chọn (1, 2, 3, 0)
