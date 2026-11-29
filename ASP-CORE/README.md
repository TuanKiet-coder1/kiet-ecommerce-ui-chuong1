# CGV Cinema Demo

Bài lab ASP.NET Core MVC mô phỏng đặt vé xem phim.

**Sinh viên:** Mã Tuấn Kiệt  
**MSSV:** 31241024731  
**Website:** [Danh sách phim trên Somee](https://uehptudw31241024731.somee.com/Movies)

Ứng dụng hỗ trợ quản lý phim và thể loại, tải poster, thêm hoặc xóa vé khỏi giỏ và lưu đơn đặt vé.

## Chạy trên máy

Yêu cầu .NET 10 SDK, SQL Server và công cụ `dotnet-ef`.

1. Từ thư mục `ASP-CORE`, mở terminal và chạy `cd SourceCode`.
2. Lưu chuỗi kết nối SQL Server bằng `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<chuỗi kết nối SQL Server của bạn>"`.
3. Với cơ sở dữ liệu phát triển, chạy `dotnet ef database update` để tạo bảng.
4. Chạy `dotnet run`, mở địa chỉ `Now listening on` trong terminal và thêm `/Movies`.

Chuỗi kết nối và mật khẩu Gmail được cấu hình riêng trên máy bằng User Secrets.
