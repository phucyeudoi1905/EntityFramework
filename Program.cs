using Microsoft.EntityFrameworkCore;
using CodeFirstToNewDatabase.Data;
using CodeFirstToNewDatabase.Models;

namespace CodeFirstToNewDatabase
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== BÀI THỰC HÀNH ENTITY FRAMEWORK - CODE FIRST ===");
            Console.WriteLine();

            using (var db = new BloggingContext())
            {
                try
                {
                    // a. Phát sinh database dựa theo mô hình code
                    Console.WriteLine("a. Đang tạo database...");
                    db.Database.EnsureCreated();
                    Console.WriteLine("✓ Database đã được tạo thành công!");
                    Console.WriteLine();

                    // b. Thêm mới dữ liệu cho bảng Blog (nếu chưa có)
                    Console.WriteLine("b. Kiểm tra và thêm dữ liệu cho bảng Blog...");
                    if (!db.Blogs.Any())
                    {
                        var blogs = new List<Blog>
                        {
                            new Blog { BlogId = 1, Name = "Văn hóa" },
                            new Blog { BlogId = 2, Name = "Xã hội" },
                            new Blog { BlogId = 3, Name = "Tự nhiên" },
                            new Blog { BlogId = 4, Name = "Kinh tế" }
                        };
                        db.Blogs.AddRange(blogs);
                        db.SaveChanges();
                        Console.WriteLine("✓ Đã thêm dữ liệu cho bảng Blog!");
                    }
                    else
                    {
                        Console.WriteLine("✓ Dữ liệu Blog đã tồn tại!");
                    }
                    Console.WriteLine();

                    // c. Thêm dữ liệu cho bảng Post (nếu chưa có)
                    Console.WriteLine("c. Kiểm tra và thêm dữ liệu cho bảng Post...");
                    if (!db.Posts.Any())
                    {
                        var posts = new List<Post>
                        {
                            new Post { PostId = 1, Title = "Bóng đá Việt Nam thay huấn luyện viên", Content = "Ông Nguyễn Hữu Thắng trở thành tân huấn luyện viên tuyển Việt Nam", BlogId = 1 },
                            new Post { PostId = 2, Title = "Tiêm phòng vắc xin bệnh dại", Content = "Tiêm phòng ngày 25/02/2012", BlogId = 2 },
                            new Post { PostId = 3, Title = "Tin tự nhiên", Content = "Tin tự nhiên", BlogId = 2 },
                            new Post { PostId = 4, Title = "ABC", Content = "DEF", BlogId = 4 }
                        };
                        db.Posts.AddRange(posts);
                        db.SaveChanges();
                        Console.WriteLine("✓ Đã thêm dữ liệu cho bảng Post!");
                    }
                    else
                    {
                        Console.WriteLine("✓ Dữ liệu Post đã tồn tại!");
                    }
                    Console.WriteLine();

                    // d. Truy vấn các Post có BlogId tên là "Xã hội"
                    Console.WriteLine("d. Truy vấn các Post có Blog tên 'Xã hội':");
                    var socialPosts = db.Posts
                        .Include(p => p.Blog)
                        .Where(p => p.Blog.Name == "Xã hội")
                        .ToList();
                    
                    foreach (var post in socialPosts)
                    {
                        Console.WriteLine($"  - PostId: {post.PostId}, Title: {post.Title}, Blog: {post.Blog.Name}");
                    }
                    Console.WriteLine();

                    // e. Xóa mục Post có PostId = 4
                    Console.WriteLine("e. Xóa Post có PostId = 4...");
                    var postToDelete = db.Posts.Find(4);
                    if (postToDelete != null)
                    {
                        db.Posts.Remove(postToDelete);
                        db.SaveChanges();
                        Console.WriteLine("✓ Đã xóa Post có PostId = 4!");
                    }
                    else
                    {
                        Console.WriteLine("Post có PostId = 4 không tồn tại!");
                    }
                    Console.WriteLine();

                    // f. Cập nhật nội dung cho PostId = 3
                    Console.WriteLine("f. Cập nhật Post có PostId = 3...");
                    var postToUpdate = db.Posts.Find(3);
                    if (postToUpdate != null)
                    {
                        postToUpdate.Title = "Tin không tự nhiên";
                        db.Entry(postToUpdate).State = EntityState.Modified;
                        db.SaveChanges();
                        Console.WriteLine("✓ Đã cập nhật Title của Post có PostId = 3 thành 'Tin không tự nhiên'!");
                    }
                    else
                    {
                        Console.WriteLine("Post có PostId = 3 không tồn tại!");
                    }
                    Console.WriteLine();

                    // g. Truy vấn toàn bộ nội dung bảng Blog và Post
                    Console.WriteLine("g. Truy vấn toàn bộ Blog và Post:");
                    var allBlogs = db.Blogs.Include(b => b.Posts).ToList();
                    
                    foreach (var blog in allBlogs)
                    {
                        Console.WriteLine($"Blog: {blog.Name} (ID: {blog.BlogId})");
                        if (blog.Posts.Any())
                        {
                            foreach (var post in blog.Posts)
                            {
                                Console.WriteLine($"  - Post: {post.Title} (ID: {post.PostId})");
                                Console.WriteLine($"    Content: {post.Content}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("  - Không có Post nào");
                        }
                        Console.WriteLine();
                    }

                    Console.WriteLine("=== HOÀN THÀNH TẤT CẢ CÁC YÊU CẦU ===");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Lỗi: {ex.Message}");
                    Console.WriteLine($"Chi tiết: {ex}");
                }
            }

            Console.WriteLine("\nNhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
