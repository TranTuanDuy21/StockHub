
# StockHub - Hệ thống quản lý kho hàng

## 1. Giới thiệu đề tài

StockHub là hệ thống quản lý kho hàng được phát triển nhằm hỗ trợ
quản lý sản phẩm, danh mục, kho hàng, tồn kho và các nghiệp vụ
nhập xuất hàng hóa.

Hệ thống được xây dựng theo kiến trúc Clean Architecture,
sử dụng ASP.NET Core Web API và cơ sở dữ liệu PostgreSQL.

## 2. Chức năng dự kiến

- Đăng nhập, xác thực và phân quyền người dùng.
- Quản lý danh mục sản phẩm.
- Quản lý sản phẩm.
- Quản lý kho hàng.
- Quản lý số lượng tồn kho.
- Quản lý phiếu nhập kho.
- Quản lý phiếu xuất kho.
- Phê duyệt phiếu nhập xuất.
- Thống kê và báo cáo kho hàng.

## 3. Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ lập trình | C# |
| Framework | .NET 10 |
| Backend | ASP.NET Core Web API |
| Kiến trúc | Clean Architecture |
| Cơ sở dữ liệu | PostgreSQL 16 |
| ORM | Entity Framework Core |
| Database Provider | Npgsql |
| Xác thực dự kiến | JWT Bearer |
| Băm mật khẩu dự kiến | Argon2id |
| Tài liệu API | OpenAPI, Swagger UI |
| Unit Testing | xUnit, Moq |
| Code Coverage | Coverlet |
| Container | Docker |
| Kiểm thử API | Postman |
| Quản lý mã nguồn | Git, GitHub |
| IDE | Visual Studio Code |

## 4. Kiến trúc hệ thống

StockHub được tổ chức thành bốn tầng chính:

- StockHub.Domain: Entity và quy tắc nghiệp vụ cốt lõi.
- StockHub.Application: Use Case, DTO, Interface và nghiệp vụ.
- StockHub.Infrastructure: Repository, EF Core và PostgreSQL.
- StockHub.API: REST API, Controller và cấu hình ứng dụng.

Project StockHub.UnitTests được dùng để kiểm thử tự động.

## 5. Cấu trúc thư mục

```text
StockHub/
├── src/
│   ├── StockHub.API/
│   ├── StockHub.Application/
│   ├── StockHub.Domain/
│   └── StockHub.Infrastructure/
├── tests/
│   └── StockHub.UnitTests/
├── .gitignore
├── dotnet-tools.json
├── global.json
├── README.md
└── StockHub.slnx
```

## 6. Yêu cầu môi trường

- .NET 10 SDK (10.0.405 hoặc bản vá tương thích).
- Visual Studio Code và C# Dev Kit.
- Git.
- Docker Desktop.
- PostgreSQL 16.
- Postman hoặc công cụ kiểm thử HTTP tương đương.

## 7. Cài đặt và chạy dự án

### Clone Repository

```bash
git clone https://github.com/TranTuanDuy21/StockHub.git
cd StockHub
```

### Khôi phục công cụ và thư viện

```bash
dotnet tool restore
dotnet restore StockHub.slnx
```

### Build Solution

```bash
dotnet build StockHub.slnx
```

### Chạy Unit Test

```bash
dotnet test StockHub.slnx
```

### Chạy Code Coverage

```bash
dotnet test tests/StockHub.UnitTests/StockHub.UnitTests.csproj --collect:"XPlat Code Coverage"
```

### Khởi động Web API

```bash
dotnet run --project src/StockHub.API/StockHub.API.csproj
```

Địa chỉ API được hiển thị trong Terminal khi ứng dụng khởi động.

Phần hướng dẫn kết nối cơ sở dữ liệu đầy đủ sẽ được cập nhật
sau khi hoàn thành cấu hình Backend và Docker Compose.

## 8. Thông tin PostgreSQL Local

| Thông tin | Giá trị |
|---|---|
| Database | stockhub |
| Host | 127.0.0.1 |
| Port | 5433 |
| Container | stockhub-postgres |

Mật khẩu PostgreSQL và JWT Secret không được lưu trong mã nguồn
hoặc công khai trên GitHub.

## 9. Quy tắc nghiệp vụ dự kiến

- Không cho phép tồn kho âm.
- Không cho phép xuất kho vượt quá số lượng tồn.
- Không cho phép chỉnh sửa phiếu đã được phê duyệt.
- Liên kết phê duyệt chỉ được sử dụng một lần.

## 10. Yêu cầu kiểm thử

- Sử dụng xUnit để viết Unit Test.
- Sử dụng Moq để giả lập thành phần phụ thuộc.
- Sử dụng Coverlet để đo Code Coverage.
- Mục tiêu Code Coverage tối thiểu 50% khi hoàn thành nghiệp vụ.

## 11. Tiến độ phát triển

- [x] Thiết lập môi trường lập trình.
- [x] Khởi tạo Git Repository.
- [x] Cấu hình .NET 10 SDK.
- [x] Khởi tạo Clean Architecture.
- [x] Cài đặt NuGet Package.
- [x] Khởi tạo môi trường Unit Test.
- [x] Thiết lập Code Coverage.
- [x] Cấu hình Git Ignore.
- [ ] Thiết kế Domain Entities.
- [ ] Cấu hình DbContext và Migration.
- [ ] Xây dựng Authentication và Authorization.
- [ ] Xây dựng các nghiệp vụ quản lý kho.
- [ ] Hoàn thiện REST API.
- [ ] Kiểm thử nghiệp vụ và Code Coverage.
- [ ] Cấu hình Docker Compose.
- [ ] Cấu hình CI/CD bằng GitHub Actions.
- [ ] Hoàn thiện hệ thống.

## 12. Tác giả

- Trần Tuấn Duy

## 13. Repository

https://github.com/TranTuanDuy21/StockHub

---

StockHub - Warehouse Management System

Trạng thái: Đang phát triển.
