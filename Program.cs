using ef_core.Database;
using ef_core.Model;
using Microsoft.EntityFrameworkCore;

namespace ef_core
{
    class Program
    {
        static void CreateDatabase(AppDbContext appDb)
        {
            var dbName = appDb.Database.GetDbConnection().Database;

            var result = appDb.Database.EnsureCreated();
            if (result)
            {
                Console.WriteLine($"Tao db {dbName} thanh cong!");
            }else
            {
                Console.WriteLine($"Tao db {dbName} that bai!");
            }
        }
        static void DropDatabase(AppDbContext appDb)
        {
            var result = appDb.Database.EnsureDeleted();
            if (result)
            {
                Console.WriteLine($"Xoa db thanh cong!");
            }else
            {
                Console.WriteLine($"Xoa db that bai!");
            }
        }

        static void InsertCourse(AppDbContext appDb)
        {
            //C1
            // var c = new Course
            // {
            //   Code = "abc",
            //   Name = "AZURE"
            // };

            // appDb.Add(c);
            // appDb.SaveChanges();

            //C2
            var c = new object[]
            {
                new Course()
                {
                    Name = "C# Fundamentals",
                    Fee = 199000,
                    Duration = 45,
                    CateId = 1
                },
                new Course()
                {
                    Name = "ASP.NET Core",
                    Fee = 299000,
                    Duration = 50,
                    CateId = 1
                },
                new Course()
                {
                    Name = "SQL Server Basics",
                    Fee = 399000,
                    Duration = 60,
                    CateId = 2
                },
                new Course()
                {
                    Name = "Entity Framework Core",
                    Fee = 499000,
                    Duration = 60,
                    CateId = 2
                }
            };

            appDb.AddRange(c);
            appDb.SaveChanges();
        }

         static void InsertCategory(AppDbContext appDb)
        {
            //C1
            // var c = new Course
            // {
            //   Code = "abc",
            //   Name = "AZURE"
            // };

            // appDb.Add(c);
            // appDb.SaveChanges();

            //C2
            var c = new object[]
            {
                new Category()
                {
                    Name = "Programming",
                  
                },
                new Category()
                {
                    Name = "Database",
                   
                },
            };

            appDb.AddRange(c);
            appDb.SaveChanges();
        }

        static void UpdateCategory(AppDbContext appDb, int Id)
        {
            var category = appDb.Categories.Where( c => c.Id == Id).FirstOrDefault();
            if (category is null)
            {
                Console.WriteLine("Danh muc khong ton tai!");
                return;
            }

            category.Name = "Programming_1";
            appDb.SaveChanges();
            Console.WriteLine("Cap nhat thanh cong!");
        }

        static void DeleteCategory(AppDbContext appDb, int Id)
        {
            var course = appDb.Categories.Where( c => c.Id == Id).FirstOrDefault();
            if (course is null)
            {
                Console.WriteLine("Danh muc khong ton tai!");
                return;
            }

            appDb.Remove(course);
            appDb.SaveChanges();

            Console.WriteLine($"Xoa {Id} thanh cong!");
        }

        static void GetCategory(AppDbContext appDb)
        {
            //Method syntax
            // var courses = appDb.Courses.ToList();

            // courses.ForEach(c => c.PrintInfo());

            // foreach (var c in courses)
            // {
            //     Console.WriteLine(c.Id);
            //     Console.WriteLine(c.Code);
            //     Console.WriteLine(c.Name);
            // }

            //Query syntax
            // var courses = (from c in appDb.Courses
            // where c.Id == 2
            // select c
            // ).ToList();

            // courses.ForEach(c => c.PrintInfo());

            var categories = (from c in appDb.Categories
            // where c.Id == 3
            select c
            ).ToList();

            // if (course is null)
            // {
            //     Console.WriteLine("Khoa hoc khong ton tai!");
            //     return;
            // }
            foreach (var category in categories)
            {
                Console.WriteLine($"{category.Id} - {category.Name}");
            }

            //course.PrintInfo();
        }

        // Tìm kiếm khóa học theo tên.
        // Lọc khóa học theo danh mục.
        // Lọc khóa học theo khoảng học phí.
        // Lọc khóa học theo số giờ học.
        static void FilterCourse(AppDbContext appDb,
            string? name, 
            int? cateId,
            decimal? minFee,
            decimal? maxFee,
            int? duration,
            string? order = "asc"
        )
        {
            //Method syntax
            var result = appDb.Courses.Include(c => c.Category).AsNoTracking();

            if (!string.IsNullOrWhiteSpace(name))
            {
                result = result.Where(c => c.Name.Contains(name));
            }

            if (cateId is not null)
            {
                result = result.Where(c => c.CateId == cateId);
            }

            if (minFee is not null && maxFee is not null)
            {
                result = result.Where(c => c.Fee >= minFee && c.Fee <= maxFee);
            }

            if (duration is not null)
            {
                result = result.Where(c => c.Duration == duration);
            }

            switch (order?.ToLower())
            {
                case "desc":
                    //desc
                    result = result.OrderByDescending(c => c.Fee);
                break;
                default:
                    //asc
                    result = result.OrderBy(c => c.Fee);
                break;
            }

            foreach (var course in result.ToList())
            {
                Console.WriteLine($"{course.Name} - {course.Fee} - {course.Duration} - {course.CateId} - {course?.Category?.Name}");
            }
        }

        //Thống kê số lượng khóa học theo từng danh mục.
        static void SummaryCategory(AppDbContext appDb)
        {
            var result = appDb.Courses.Include(c => c.Category).
                GroupBy(c => c.Category!.Name).Select(
                    c => new
                    {
                        cateName = c.Key,
                        total = c.Count()
                    }
                );
            
            foreach (var category in result.ToList())
            {
                Console.WriteLine($"{category.cateName} - {category.total}");
            }
        }

        //Tính học phí trung bình theo từng danh mục.
         static void FeeAvg(AppDbContext appDb)
        {
            var result = appDb.Courses.Include(c => c.Category).
                GroupBy(c => c.Category!.Name).Select(
                    c => new
                    {
                        cateName = c.Key,
                        avgFee = c.Average(c => c.Fee)
                    }
                );
            
            foreach (var category in result.ToList())
            {
                Console.WriteLine($"{category.cateName} - {category.avgFee}");
            }
        }
        static void Main()
        {
            using var dbContext = new AppDbContext();

            // DropDatabase(dbContext);
            // CreateDatabase(dbContext);
            //InsertCategory(dbContext);
            //InsertCourse(dbContext);
            //UpdateCategory(dbContext, 1);
            //GetCategory(dbContext);
            //FilterCourse(dbContext, null, null, null, null, 60, null);
            //SummaryCategory(dbContext);
            FeeAvg(dbContext);
        }
    }
}
