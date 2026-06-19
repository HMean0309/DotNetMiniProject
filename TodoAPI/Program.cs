using Microsoft.EntityFrameworkCore;
using TodoAPI.Models; // Thư mục chứa các class vừa sinh ra từ DB First

var builder = WebApplication.CreateBuilder(args);

// 1. ĐĂNG KÝ DI CHUYỂN DATABASE CONTEXT VÀO HỆ THỐNG (Dependency Injection)
// Trỏ chuỗi kết nối thẳng vào cục Docker PostgreSQL của bạn
builder.Services.AddDbContext<MiniProjectDbContext>(options =>
    options.UseNpgsql("Host=localhost;Port=5432;Database=MiniProjectDb;Username=postgres;Password=123456"));

// Đăng ký dịch vụ Swagger để làm giao diện UI test API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Cấu hình hiển thị Swagger giao diện trực quan
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ==========================================
// 2. VIẾT CÁC ENDPOINT API SỬ DỤNG LINQ
// ==========================================

// API 1: Lấy toàn bộ danh sách Task (Dùng LINQ ToList)
app.MapGet("/api/tasks", async (MiniProjectDbContext db) =>
{
    var allTasks = await db.Tasks.ToListAsync();
    return Results.Ok(allTasks);
});

// API 2: Lọc các Task chưa hoàn thành của một User cụ thể (Sử dụng LINQ Where)
// Ví dụ chạy: /api/tasks/pending/1
app.MapGet("/api/tasks/pending/{userId:int}", async (int userId, MiniProjectDbContext db) =>
{
    // Dùng LINQ .Where để lọc dữ liệu trực tiếp dưới Database trước khi lấy lên
    var pendingTasks = await db.Tasks
        .Where(t => t.UserId == userId && t.IsCompleted == false)
        .ToListAsync();

    if (!pendingTasks.Any())
    {
        return Results.NotFound(new { Message = "Không có task nào chưa hoàn thành!" });
    }

    return Results.Ok(pendingTasks);
});

app.Run();