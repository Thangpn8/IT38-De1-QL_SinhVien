# QL-SinhVien — Đề tài 1: Quản lý sinh viên

Ứng dụng ASP.NET Core MVC dùng .NET 10, EF Core + SQLite, ASP.NET Core Identity, Bootstrap 5 và Fetch API. Dữ liệu mẫu được tạo tự động khi khởi động lần đầu.

## Chạy trên Windows / Visual Studio 2022/2026+

**Yêu cầu:** .NET 10 SDK, internet để khôi phục gói NuGet và tải Bootstrap qua CDN, và Visual Studio 2022/2026 (hoặc VS Code).

1. Giải nén gói, mở thư mục `QL-SinhVien` hoặc mở `QL-SinhVien.sln`.
2. Mở Terminal tại thư mục chứa `QL-SinhVien.csproj`.
3. Chạy `dotnet restore`, sau đó `dotnet run`.
4. Mở URL HTTPS được hiện trong terminal (mặc định launch profile: `https://localhost:7184`). Chấp nhận chứng chỉ HTTPS phát triển nếu được hỏi.
5. Ứng dụng mở màn hình **Đăng nhập** trước. Sau khi đăng nhập, ứng dụng mở **Tổng quan** (hoặc quay lại trang nội bộ đã yêu cầu). Đăng nhập bằng Admin để quản lý dữ liệu và dùng mục **Thống kê**. Khi đăng xuất, ứng dụng trở về màn hình đăng nhập.

Có thể chạy `run-windows.bat` ở thư mục gốc của gói.

## Tài khoản demo (Development)

| Vai trò | Email | Mật khẩu |
|---|---|---|
| Quản trị viên | `admin@abc.edu` | `Admin@12345` |
| Giáo vụ | `giaovu@abc.edu` | `GiaoVu@12345` |
| Sinh viên (gắn với hồ sơ sinh viên đầu tiên) | `sinhvien@abc.edu` | `SinhVien@12345` |

Đây chỉ là thông tin demo cho môi trường Development. Hãy thay đổi mật khẩu/tài khoản trước khi chia sẻ ứng dụng, không dùng cấu hình này trong Production. Có thể đổi tại `QL-SinhVien/appsettings.Development.json` (`SeedAdmin`, `SeedStaff`, `SeedStudent`). Nếu triển khai thật, đưa bí mật vào User Secrets/biến môi trường, không lưu trong source.

## Dữ liệu mẫu

Lần khởi động đầu, SQLite tạo `QL-SinhVien/App_Data/studentportal.db`. Seeder tạo 4 khoa, 4 khóa, 16 lớp, 32 hồ sơ sinh viên giả lập và 3 vai trò `Admin` (Quản trị viên), `GiaoVu` (Giáo vụ), `SinhVien` (Sinh viên). Các hồ sơ, địa chỉ, email và số điện thoại mẫu chỉ dùng để minh họa; ứng dụng không gửi thư tới các địa chỉ `@abc.edu`. Đăng ký công khai chỉ dành cho sinh viên: nhập mã sinh viên và ngày sinh đúng với hồ sơ, tài khoản mới được gắn với hồ sơ đó (vai trò `SinhVien`, mỗi hồ sơ một tài khoản). Xóa hồ sơ sinh viên thì tài khoản gắn kèm cũng bị xóa.

Sau khi đăng nhập, sinh viên vào thẳng trang **Hồ sơ của tôi** (`/Profile`): xem thông tin cá nhân, khoa, khóa, lớp và tự sửa email, số điện thoại, địa chỉ. Trang này luôn lấy hồ sơ theo tài khoản đang đăng nhập nên không xem được hồ sơ người khác.

Bản này thêm cột `UserId` vào bảng sinh viên. Ứng dụng dùng `EnsureCreated` nên **file CSDL tạo bởi bản trước không tự cập nhật**: hãy xóa (hoặc đổi tên) `QL-SinhVien/App_Data/studentportal.db` để ứng dụng tạo lại.

Muốn làm mới dữ liệu demo: dừng ứng dụng và xóa `QL-SinhVien/App_Data/studentportal.db`, sau đó chạy lại. Không xóa file database nếu cần giữ dữ liệu.

## Phân quyền

| Chức năng | Quản trị viên | Giáo vụ | Sinh viên |
|---|:-:|:-:|:-:|
| Tổng quan (số liệu chung) | ✓ | ✓ | ✓ |
| Tìm kiếm, lọc, xuất Excel danh sách sinh viên | ✓ | ✓ | |
| Thêm / sửa / xóa hồ sơ sinh viên | ✓ | ✓ | |
| Thống kê và xuất Excel báo cáo | ✓ | ✓ | |
| Danh mục đào tạo (khoa, khóa, lớp) | ✓ | | |
| Tạo tài khoản Quản trị viên / Giáo vụ | ✓ | | |
| Khóa / mở khóa tài khoản, đặt lại mật khẩu tạm | ✓ | | |
| Đổi mật khẩu của chính mình | ✓ | ✓ | ✓ |
| Hồ sơ của tôi, sửa thông tin liên hệ | | | ✓ |

Quản trị viên tạo tài khoản Giáo vụ hoặc Quản trị viên ở mục **Tài khoản → Tạo tài khoản**. Sinh viên không được tạo ở đây mà tự đăng ký bằng mã sinh viên và ngày sinh.

Trang **Tài khoản** lọc theo vai trò, hiện mã sinh viên của tài khoản đã gắn hồ sơ và trạng thái Hoạt động / Đã khóa. Admin có thể **Khóa** (người đó bị đăng xuất trong vòng 1 phút) hoặc **Đặt lại mật khẩu** (mật khẩu tạm hiện trong thông báo để Admin báo lại cho người dùng). Không tự khóa hay tự đặt lại mật khẩu của chính mình; mọi người đổi mật khẩu ở menu tên người dùng góc phải → **Đổi mật khẩu**.

## Chức năng

- Đăng ký thành viên, đăng nhập/đăng xuất, khóa đăng nhập tạm thời sau nhiều lần sai.
- Phân quyền `Admin` / `Member`; Member xem và lọc, Admin thêm/sửa/xóa hồ sơ, xem và tạo tài khoản theo vai trò.
- Admin có mục **Danh mục đào tạo** (trang "Khoa, khóa và lớp") với ba tab **Khoa**, **Khóa**, **Lớp**; bảng hiện số lớp của mỗi khoa/khóa, số sinh viên của mỗi lớp, và năm kết thúc của khóa (năm bắt đầu + 4). Mỗi tab có hộp tìm kiếm riêng theo mã/tên; tab Khóa tìm thêm theo năm, tab Lớp tìm theo mã/tên lớp, khoa hoặc khóa. Tìm kiếm không phân biệt chữ hoa/thường hoặc dấu tiếng Việt (ví dụ `ĐIỀU` khớp `dieu`). Mỗi tab hỗ trợ thêm, sửa, xóa. Một lớp phải có khoa và khóa hợp lệ. Không thể xóa danh mục có dữ liệu liên kết.
- Tìm kiếm theo mã sinh viên, họ tên hoặc email không phân biệt chữ hoa/thường và không phân biệt dấu tiếng Việt (ví dụ `NGUYEN`, `Nguyễn` và `nguyễn` đều khớp cùng tên; hỗ trợ cả `Đ`/`đ` và `D`/`d`). Có thể kết hợp từ khóa với bộ lọc khoa/khóa/lớp và phân trang qua Fetch API.
- Thống kê trang chủ theo khoa; kết quả dashboard được cache trong bộ nhớ, cache được xóa khi thay đổi hồ sơ sinh viên hoặc danh mục.
- SQLite + EF Core, validation phía server/client, chống CSRF, Razor auto-encoding chống XSS, cookie HttpOnly/SameSite, session timeout, bộ nhớ đệm riêng tư cho trang giới thiệu.

## Xuất kết quả tìm kiếm ra Excel

Hai nút **Tìm kiếm** và **Xuất kết quả** nằm cạnh nhau trong khu vực bộ lọc. Nút xuất dùng từ khóa và bộ lọc đã áp dụng cho bảng đang hiển thị, không dùng từ khóa vừa nhập nhưng chưa được áp dụng.

- Trong **Sinh viên**, nhập từ khóa và/hoặc chọn Khoa, Khóa, Lớp. Khi bảng kết quả được cập nhật, nút **Xuất kết quả** tải toàn bộ sinh viên phù hợp với từ khóa và bộ lọc hiện tại ra file `.xlsx` (không chỉ trang đang xem). Nút này xuất các cột đang có trong danh sách: mã sinh viên, họ tên, khoa, khóa, lớp, email.
- Trong **Danh mục đào tạo**, tìm kiếm ở tab Khoa, Khóa hoặc Lớp; nút **Xuất kết quả** tải các dòng khớp từ tab đang mở ra file `.xlsx`.
- Nếu không lọc hoặc nhập từ khóa, nút xuất toàn bộ danh sách tương ứng. Tìm kiếm không dấu giữ nguyên như trước. Việc xuất là thao tác đọc; không thay đổi dữ liệu trong cơ sở dữ liệu.
- Tệp Excel tạo khi bấm nút và dùng bộ lọc đã áp dụng trên màn hình. Đây là danh sách kết quả, không phải bảng tổng hợp thống kê; màn hình **Báo cáo** và chức năng xuất báo cáo riêng vẫn được giữ.

## Báo cáo và xuất Excel

1. Đăng nhập bằng tài khoản **Admin**, chọn **Báo cáo** trên thanh menu.
2. Chọn khoa, khóa, lớp hoặc để **Tất cả**, rồi nhấn **Áp dụng bộ lọc**. Các bộ lọc được kết hợp đồng thời. Lớp chưa có sinh viên vẫn hiển thị với sĩ số 0; bảng theo khoa/khóa tổng hợp từ các lớp phù hợp.
3. Bấm **Xuất Excel (.xlsx)** để tải bốn trang tính: **Tổng hợp**, **Theo khoa**, **Theo khóa**, **Theo lớp**. Tệp lấy sĩ số theo bộ lọc đang hiển thị, không chứa danh sách hồ sơ cá nhân. Số liệu được truy vấn lại khi xuất; nếu có thay đổi dữ liệu kể từ lúc mở trang, số liệu có thể khác.

Excel được tạo bằng ClosedXML. Không cần đổi cấu trúc cơ sở dữ liệu, xóa hoặc tạo lại dữ liệu cũ. Nếu chuyển project sang thư mục mới, sao lưu và chép tệp SQLite hiện tại sang cùng đường dẫn tương đối (kiểm tra `DefaultConnection` nếu đã tùy chỉnh).

### Kiểm tra thủ công sau khi chạy

- Mở URL gốc trong cửa sổ riêng tư: phải thấy trang Đăng nhập, không thấy thống kê hay menu quản trị. Đăng nhập, kiểm tra Tổng quan; đăng xuất và tải lại đường dẫn `/Students` để kiểm tra chuyển về Đăng nhập.
- Trong tab Khoa, gõ một từ khóa rồi bấm **Tìm kiếm**. Kiểm tra **Xuất kết quả** nằm cạnh **Tìm kiếm** và file `.xlsx` khớp danh sách trên màn hình. Thử lại với tab Khóa và Lớp.
- Trong Sinh viên, lọc theo khoa và chờ bảng cập nhật. Bấm **Xuất kết quả** ở dòng nút tìm kiếm và đối chiếu tổng số dòng dữ liệu với số kết quả, kể cả khi có nhiều trang.

- Với cơ sở dữ liệu demo mới và không lọc, đối chiếu 32 sinh viên và 16 lớp trên màn hình và trang tính **Tổng hợp**.
- Lọc theo một lớp rồi xuất. Đối chiếu số dòng và sĩ số giữa bảng **Theo lớp** và Excel.
- Chọn một lớp không thuộc khoa đã chọn: báo cáo hiển thị không có lớp phù hợp; tệp xuất vẫn có tiêu đề và số tổng bằng 0.
- Đăng nhập với vai trò Member: không thấy menu Báo cáo và không truy cập được trực tiếp `/Reports` hoặc `/Reports/ExportExcel`.

`BaoCao.pdf` là báo cáo đồ án đi kèm bản trước, không phải tệp Excel do tính năng mới xuất.

## Chọn lớp và tạo lớp từ hồ sơ

- Trong **Thêm sinh viên** hoặc **Sửa sinh viên**, trường **Lớp hành chính** bắt buộc. Danh sách hiển thị mã lớp — khoa / khóa.
- Bấm **+ Tạo lớp mới** cạnh ô chọn lớp, nhập mã, tên, khoa và khóa, rồi lưu. Hệ thống quay về biểu mẫu ban đầu với lớp mới được chọn. Hãy tạo lớp trước khi điền thông tin vì nội dung chưa lưu không được giữ khi chuyển trang. Khi sửa hồ sơ, bấm **Lưu thay đổi** để gán lớp mới cho sinh viên.
- Trên trang danh sách sinh viên, nút **+ Tạo lớp** và mục menu **Quản lý lớp** đã được bỏ; chức năng tạo lớp vẫn có trong tab **Lớp** ở **Danh mục đào tạo**, và từ biểu mẫu sinh viên.
- Với cơ sở dữ liệu cũ trong Development, hệ thống tạo `admin@abc.edu` nếu email chưa tồn tại. Để giữ dữ liệu, hãy sao lưu rồi chép `studentportal.db` sang bản mới; email đã lưu không bị đổi hàng loạt. Tài khoản cũ cũng không tự bị xóa. Nếu `admin@abc.edu` đã tồn tại thì quyền và mật khẩu của tài khoản đó được giữ nguyên.

## Kiểm tra bản cập nhật

1. Đăng nhập Admin, chọn **Danh mục đào tạo → Khoa → Thêm khoa**. Ví dụ: `KHMT` / `Khoa học máy tính`.
2. Chọn **Khóa → Thêm khóa**. Ví dụ: `K26` / `Khóa 2026` / `2026`.
3. Chọn **Lớp → Thêm lớp**. Ví dụ: `KHMT-K26A` / `KHMT K26A`, chọn khoa và khóa vừa tạo.
4. Vào **Sinh viên → Thêm sinh viên**, chọn lớp mới, lưu. Kiểm tra hồ sơ với bộ lọc lớp và thử tìm bằng hai cách viết hoa/thường của cùng mã, tên có dấu hoặc email. Với dữ liệu mẫu có thể dùng `NGUYỄN` và `nguyễn`.
5. Thử xóa lớp đang có sinh viên, hoặc xóa khoa/khóa đang có lớp: hệ thống hiển thị cảnh báo và không xóa. Đăng nhập bằng Member: không có mục Danh mục đào tạo và không được truy cập trực tiếp.
6. Nếu đang dùng bản cũ và muốn giữ dữ liệu, dừng ứng dụng, sao lưu `studentportal.db`, rồi đặt bản sao vào `QL-SinhVien/App_Data/` của bản mới trước khi chạy. Bản này không đổi cấu trúc bảng; dữ liệu mẫu chỉ được tạo khi cơ sở dữ liệu được khởi tạo mới.

## Nội dung gói

Gói gồm source code MVC, dữ liệu seeder tự động, tài liệu README và báo cáo PDF lưu từ bản gốc. Nếu báo cáo cũ còn địa chỉ đăng nhập trước đây, hãy dùng tài khoản cập nhật ghi trong README này. Sơ đồ CSDL được mô tả trong báo cáo.

## Cấu trúc thư mục

- `QL-SinhVien/Controllers`: luồng HTTP và nghiệp vụ MVC.
- `QL-SinhVien/Models`: thực thể EF Core; `Models/ViewModels`: biểu mẫu và mô hình trình bày.
- `QL-SinhVien/Data`: DbContext và khởi tạo dữ liệu demo.
- `QL-SinhVien/Infrastructure`: tiện ích dùng chung (tìm kiếm không dấu cho SQLite).
- `QL-SinhVien/Services`: thống kê và cache.
- `QL-SinhVien/Views`: giao diện Razor.
- `QL-SinhVien/wwwroot`: CSS/JavaScript.
- `QL-SinhVien/App_Data`: file SQLite `studentportal.db` (tự tạo, không đưa lên git).
- `BaoCao.pdf`: báo cáo dự án (cần điền danh sách thành viên/giảng viên nếu dùng để nộp).

## Ghi chú triển khai

Bản bài tập dùng `EnsureCreated` để người chấm chạy ngay mà không cần cài đặt database server hay migration. Khi phát triển dài hạn, chuyển sang EF Core Migrations: thêm gói `Microsoft.EntityFrameworkCore.Design` cùng phiên bản EF Core, dùng `dotnet ef migrations add InitialCreate`, thay `EnsureCreatedAsync()` bằng `MigrateAsync()`, sau đó chạy migration. Không dùng đồng thời `EnsureCreated` và migrations cho cùng database.

Đây là mẫu học tập, chưa cấu hình email xác nhận, khôi phục mật khẩu, đăng nhập đa yếu tố, phân quyền chi tiết theo hồ sơ hoặc triển khai production.

## Xử lý lỗi thường gặp

- `dotnet` không được nhận diện: cài .NET 10 SDK, mở terminal mới và chạy `dotnet --info`.
- Tải package thất bại: kiểm tra mạng/proxy, sau đó chạy lại `dotnet restore`.
- Cổng đang được dùng: dùng `dotnet run --urls http://localhost:5080` và mở URL tương ứng.
- Lỗi chứng chỉ HTTPS cục bộ: chạy `dotnet dev-certs https --trust` trên Windows; hoặc chạy HTTP cục bộ cho demo.
- Không đăng nhập được: cấu hình demo chỉ áp dụng Development; kiểm tra `ASPNETCORE_ENVIRONMENT` và cấu hình `SeedAdmin`. Không xóa cơ sở dữ liệu có hồ sơ cần giữ.
---------------------
