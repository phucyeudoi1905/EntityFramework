# BÀI THỰC HÀNH ENTITY FRAMEWORK

Dự án này thực hiện bài thực hành về Entity Framework với 4 câu hỏi chính.

## Cấu trúc dự án

### 1. CodeFirstToNewDatabase
- **Mô tả**: Sử dụng Code First để tạo database từ mô hình code
- **Yêu cầu**: 
  - Tạo các lớp mô hình Blog và Post
  - Tạo BloggingContext kế thừa từ DbContext
  - Thực hiện các thao tác CRUD cơ bản
- **File chính**: `Program.cs`, `Models/Blog.cs`, `Models/Post.cs`, `Data/BloggingContext.cs`

### 2. CodeFirstToExistingDatabase
- **Mô tả**: Đảo ngược với câu 1, tạo dự án từ database có sẵn
- **Yêu cầu**:
  - Tạo database với 2 bảng Post, Blog
  - Gieo mã nguồn dự án
  - Thêm bảng Student và gieo lại mã nguồn
- **File chính**: `CodeFirstToExistingDatabase/Program.cs`, `Models/`, `Data/BloggingContext.cs`

### 3. ModelFirst
- **Mô tả**: Xây dựng mô hình code, sau đó gieo nội dung database và code
- **Yêu cầu**:
  - Tạo mô hình BloggingModel
  - Thiết kế 2 bảng Blog và Post với quan hệ 1-n
  - Gieo mã nguồn và database
- **File chính**: `ModelFirst/Program.cs`, `Models/`, `Data/BloggingModel.cs`

### 4. DatabaseFirst
- **Mô tả**: Tạo dự án console và thực hiện gieo mã nguồn từ database
- **Yêu cầu**:
  - Tạo database với 2 bảng Blog, Post
  - Gieo mã nguồn từ mô hình BloggingModel
- **File chính**: `DatabaseFirst/Program.cs`, `Models/`, `Data/BloggingModel.cs`

## Yêu cầu hệ thống

- .NET 6.0 SDK
- SQL Server LocalDB (hoặc SQL Server Express)
- Visual Studio 2022 hoặc VS Code

## Cách chạy

### Cài đặt .NET SDK
```bash
# Kiểm tra phiên bản .NET
dotnet --version

# Nếu chưa cài đặt, tải từ: https://dotnet.microsoft.com/download
```

### Chạy dự án
```bash
# Chạy dự án đầu tiên
cd CodeFirstToNewDatabase
dotnet run

# Chạy dự án thứ hai
cd ../CodeFirstToExistingDatabase
dotnet run

# Chạy dự án thứ ba
cd ../ModelFirst
dotnet run

# Chạy dự án thứ tư
cd ../DatabaseFirst
dotnet run
```

## Cấu hình database

Tất cả các dự án đều sử dụng SQL Server LocalDB với connection string:
```
Server=(localdb)\mssqllocaldb;Database=[TênDatabase];Trusted_Connection=true;MultipleActiveResultSets=true
```

## Các thao tác được thực hiện

### CodeFirstToNewDatabase
- ✅ Tạo database từ mô hình code
- ✅ Thêm dữ liệu cho bảng Blog (4 records)
- ✅ Thêm dữ liệu cho bảng Post (4 records)
- ✅ Truy vấn Post theo Blog tên "Xã hội"
- ✅ Xóa Post có PostId = 4
- ✅ Cập nhật Title của Post có PostId = 3
- ✅ Truy vấn toàn bộ Blog và Post

### CodeFirstToExistingDatabase
- ✅ Tạo database với 2 bảng Blog và Post
- ✅ Gieo mã nguồn dự án
- ✅ Thêm bảng Student và gieo lại mã nguồn

### ModelFirst
- ✅ Tạo mô hình BloggingModel
- ✅ Thiết kế 2 bảng với quan hệ 1-n
- ✅ Gieo mã nguồn và database

### DatabaseFirst
- ✅ Tạo database với 2 bảng Blog và Post
- ✅ Gieo mã nguồn từ mô hình BloggingModel

## Lưu ý

- Đảm bảo SQL Server LocalDB đã được cài đặt
- Các database sẽ được tạo tự động khi chạy chương trình
- Dữ liệu mẫu sẽ được thêm vào database
- Mỗi dự án sử dụng database riêng biệt để tránh xung đột

## Troubleshooting

### Lỗi kết nối database
- Kiểm tra SQL Server LocalDB có đang chạy không
- Kiểm tra connection string trong file `BloggingContext.cs`

### Lỗi Entity Framework
- Đảm bảo đã cài đặt đúng phiên bản Entity Framework
- Kiểm tra file `.csproj` có đúng package references

### Lỗi build
- Chạy `dotnet restore` để restore packages
- Kiểm tra phiên bản .NET SDK
