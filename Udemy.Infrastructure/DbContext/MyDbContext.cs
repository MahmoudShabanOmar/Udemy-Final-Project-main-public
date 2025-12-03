using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Udemy.Domain.Entities;
using Udemy.Domain.Enums;

namespace Udemy.Infrastructure.DbContext
{
    public class MyDbContext : IdentityDbContext<UserApp, IdentityRole,string>
    {


        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options)
        {

        }



        public DbSet<Answer> Answers { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseComment> CourseComments { get; set; }
        public DbSet<CourseCoupon> CourseCoupons { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Lecture> Lectures { get; set; }
        public DbSet<LectureProgress> LectureProgresses { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Quiz> Quizzes { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Section> Sections { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }
        public DbSet<StudentQuizAttempt> StudentQuizAttempts { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }

        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ مفتاح مركب لـ CourseCoupon
            modelBuilder.Entity<CourseCoupon>()
                .HasKey(cc => new { cc.CourseId, cc.CouponId });

            // ✅ Course - Instructor
            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(u => u.InstructorCourses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict); // علشان متحذفش الكورس لو ال Instructor اتمسح

            // ✅ Enrollment - Student
            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Student)
                .WithMany(u => u.Enrollments)
                .HasForeignKey(e => e.StudentId)
                .OnDelete(DeleteBehavior.Cascade); // أو Restrict حسب ما تحب

            // ✅ Review - Student
            modelBuilder.Entity<Review>()
                .HasOne(r => r.Student)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Cart - Student
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Student)
                .WithMany(u => u.Carts)
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Wishlist - Student
            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.Student)
                .WithMany(u => u.Wishlists)
                .HasForeignKey(w => w.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Payment - Student
            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Student)
                .WithMany(u => u.Payments)
                .HasForeignKey(p => p.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ Certificate - Student
            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.Student)
                .WithMany(u => u.Certificates)
                .HasForeignKey(c => c.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ CourseComment - User
            modelBuilder.Entity<CourseComment>()
                .HasOne(cc => cc.User)
                .WithMany(u => u.CourseComments)
                .HasForeignKey(cc => cc.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ LectureProgress - Student
            modelBuilder.Entity<LectureProgress>()
                .HasOne(lp => lp.Student)
                .WithMany(u => u.LectureProgresses)
                .HasForeignKey(lp => lp.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            // ✅ StudentQuizAttempt - Student
            modelBuilder.Entity<StudentQuizAttempt>()
                .HasOne(a => a.Student)
                .WithMany(u => u.StudentQuizAttempts)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);


            // ✅ StudentAnswer -> Question (NO CASCADE)
            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.Question)
                .WithMany(q => q.StudentAnswers)
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.Restrict); // أو DeleteBehavior.NoAction

            // ✅ StudentAnswer -> Attempt (NO CASCADE)
            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.Attempt)
                .WithMany(a => a.StudentAnswers)
                .HasForeignKey(sa => sa.AttemptId)
                .OnDelete(DeleteBehavior.Restrict);

            // ✅ StudentAnswer -> Answer (ممكن تسيبه Cascade أو تعمله Restrict برضه لو حابب)
            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.SelectedAnswer)
                .WithMany(a => a.StudentAnswers)
                .HasForeignKey(sa => sa.SelectedAnswerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserApp>()
                    .HasMany(u => u.RefreshTokens)
                    .WithOne(rt => rt.User)
                    .HasForeignKey(rt => rt.UserId)
                    .OnDelete(DeleteBehavior.Cascade); // أو Restrict حسب احتياجك


            //  modelBuilder.Entity<Category>().HasData(
            //    new Category
            //    {
            //        Id = 1,
            //        Name = "Development",
            //        CreatedAt = new DateTime(2024, 1, 1),
            //        IsDeleted = false
            //    },
            //    new Category
            //    {
            //        Id = 2,
            //        Name = "Business",
            //        CreatedAt = new DateTime(2024, 1, 1),
            //        IsDeleted = false
            //    }
            //);
            // ==================== SEED DATA ====================

            var seedDate = new DateTime(2024, 1, 1);

            // 1️⃣ Categories
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Development",
                    Description = "Build your programming skills",
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 2,
                    Name = "Business",
                    Description = "Improve your business knowledge",
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Category
                {
                    Id = 3,
                    Name = "Design",
                    Description = "Master creative design tools",
                    CreatedAt = seedDate,
                    IsDeleted = false
                }
            );

            // 2️⃣ SubCategories
            modelBuilder.Entity<SubCategory>().HasData(
                new SubCategory
                {
                    Id = 1,
                    Name = "Web Development",
                    Description = "Learn to build websites and web apps",
                    CategoryId = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new SubCategory
                {
                    Id = 2,
                    Name = "Mobile Development",
                    Description = "Create mobile applications",
                    CategoryId = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new SubCategory
                {
                    Id = 3,
                    Name = "Finance",
                    Description = "Financial management and analysis",
                    CategoryId = 2,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new SubCategory
                {
                    Id = 4,
                    Name = "Graphic Design",
                    Description = "Visual design fundamentals",
                    CategoryId = 3,
                    CreatedAt = seedDate,
                    IsDeleted = false
                }
            );

            // 3️⃣ Topics
            modelBuilder.Entity<Topic>().HasData(
                new Topic
                {
                    Id = 1,
                    Name = "ASP.NET Core",
                    Description = "Modern web framework for .NET",
                    SubCategoryId = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Topic
                {
                    Id = 2,
                    Name = "React",
                    Description = "JavaScript library for building UIs",
                    SubCategoryId = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Topic
                {
                    Id = 3,
                    Name = "Flutter",
                    Description = "Cross-platform mobile development",
                    SubCategoryId = 2,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Topic
                {
                    Id = 4,
                    Name = "Accounting",
                    Description = "Business accounting principles",
                    SubCategoryId = 3,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Topic
                {
                    Id = 5,
                    Name = "Adobe Photoshop",
                    Description = "Professional image editing",
                    SubCategoryId = 4,
                    CreatedAt = seedDate,
                    IsDeleted = false
                }
            );

            // 4️⃣ Coupons
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    Id = 1,
                    Code = "NEWYEAR2024",
                    DiscountPercentage = 50,
                    ExpiryDate = new DateTime(2024, 12, 31),
                    IsActive = true,
                    MaxUsageCount = 1000,
                    CurrentUsageCount = 150,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Coupon
                {
                    Id = 2,
                    Code = "STUDENT20",
                    DiscountPercentage = 20,
                    ExpiryDate = new DateTime(2024, 6, 30),
                    IsActive = true,
                    MaxUsageCount = 500,
                    CurrentUsageCount = 80,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Coupon
                {
                    Id = 3,
                    Code = "FLASH75",
                    DiscountPercentage = 75,
                    ExpiryDate = new DateTime(2024, 3, 15),
                    IsActive = false,
                    MaxUsageCount = 100,
                    CurrentUsageCount = 100,
                    CreatedAt = seedDate,
                    IsDeleted = false
                }



            );




            modelBuilder.Entity<Course>().HasData(
    new Course
    {
        Id = 1,
        Title = "Complete ASP.NET Core Developer Guide",
        Description = "Master ASP.NET Core from basics to advanced. Build real-world web applications with Entity Framework, Identity, and Web APIs. Learn MVC architecture, dependency injection, middleware, authentication, authorization, and deployment to Azure.",
        ShortDescription = "Learn ASP.NET Core, EF Core, and Web APIs",
        Price = 599.99m,
        Level = LevelType.Intermediate,
        Language = "Arabic",
        ThumbnailUrl = "https://img-c.udemycdn.com/course/750x422/1363070_b1a1_3.jpg",
        PreviewVideoUrl = "https://sample-videos.com/video321/mp4/720/big_buck_bunny_720p_1mb.mp4",
        InstructorId = "instructor-1",
        TopicId = 1,
        LastUpdatedDate = new DateTime(2024, 1, 15),
        IsPublished = true,
        CreatedAt = seedDate,
        IsDeleted = false
    },
    new Course
    {
        Id = 2,
        Title = "React - The Complete Guide 2024",
        Description = "Learn React from scratch! Includes Hooks, Redux, React Router, Next.js, TypeScript integration, testing with Jest, performance optimization, and modern best practices. Build 5+ real-world projects.",
        ShortDescription = "Master React with hands-on projects",
        Price = 499.99m,
        Level = LevelType.Beginner,
        Language = "English",
        ThumbnailUrl = "https://img-c.udemycdn.com/course/750x422/1362070_b9a1_2.jpg",
        PreviewVideoUrl = "https://sample-videos.com/video321/mp4/720/big_buck_bunny_720p_2mb.mp4",
        InstructorId = "instructor-1",
        TopicId = 2,
        LastUpdatedDate = new DateTime(2024, 1, 20),
        IsPublished = true,
        CreatedAt = seedDate,
        IsDeleted = false
    },
    new Course
    {
        Id = 3,
        Title = "Flutter & Dart - Complete Development Bootcamp",
        Description = "Build iOS and Android apps with Flutter and Dart. Learn widgets, state management (Provider, Riverpod, BLoC), navigation, API integration, Firebase, local storage, animations, and publish apps to Play Store and App Store.",
        ShortDescription = "Create cross-platform mobile apps",
        Price = 699.99m,
        Level = LevelType.Advanced,
        Language = "Arabic",
        ThumbnailUrl = "https://img-c.udemycdn.com/course/750x422/2776760_f176_10.jpg",
        PreviewVideoUrl = "https://sample-videos.com/video321/mp4/720/big_buck_bunny_720p_5mb.mp4",
        InstructorId = "instructor-2",
        TopicId = 3,
        LastUpdatedDate = new DateTime(2024, 1, 25),
        IsPublished = true,
        CreatedAt = seedDate,
        IsDeleted = false
    }
);

            // 6️⃣ SECTIONS
            modelBuilder.Entity<Section>().HasData(
                // Course 1 Sections
                new Section { Id = 1, Title = "Introduction to ASP.NET Core", OrderIndex = 1, CourseId = 1, CreatedAt = seedDate, IsDeleted = false },
                new Section { Id = 2, Title = "Entity Framework Core", OrderIndex = 2, CourseId = 1, CreatedAt = seedDate, IsDeleted = false },
                new Section { Id = 3, Title = "Building Web APIs", OrderIndex = 3, CourseId = 1, CreatedAt = seedDate, IsDeleted = false },

                // Course 2 Sections
                new Section { Id = 4, Title = "React Fundamentals", OrderIndex = 1, CourseId = 2, CreatedAt = seedDate, IsDeleted = false },
                new Section { Id = 5, Title = "React Hooks Deep Dive", OrderIndex = 2, CourseId = 2, CreatedAt = seedDate, IsDeleted = false },

                // Course 3 Sections
                new Section { Id = 6, Title = "Dart Programming Basics", OrderIndex = 1, CourseId = 3, CreatedAt = seedDate, IsDeleted = false },
                new Section { Id = 7, Title = "Flutter Widgets", OrderIndex = 2, CourseId = 3, CreatedAt = seedDate, IsDeleted = false }
            );

            // 7️⃣ LECTURES
            modelBuilder.Entity<Lecture>().HasData(
                // Section 1 Lectures
                new Lecture
                {
                    Id = 1,
                    Title = "What is ASP.NET Core?",
                    Description = "Introduction to the framework and its features",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/lecture1.mp4",
                    Duration = 600,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 1,
                    IsFree = true,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 2,
                    Title = "Setting Up Development Environment",
                    Description = "Install Visual Studio and .NET SDK",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/lecture2.mp4",
                    Duration = 900,
                    OrderIndex = 2,
                    ContentType = "Video",
                    SectionId = 1,
                    IsFree = true,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 3,
                    Title = "Your First ASP.NET Core App",
                    Description = "Build a simple Hello World application",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/lecture3.mp4",
                    Duration = 1200,
                    OrderIndex = 3,
                    ContentType = "Video",
                    SectionId = 1,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Section 2 Lectures
                new Lecture
                {
                    Id = 4,
                    Title = "Introduction to EF Core",
                    Description = "What is Entity Framework Core",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/lecture4.mp4",
                    Duration = 800,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 2,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 5,
                    Title = "Code First Approach",
                    Description = "Create database using code first",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/lecture5.mp4",
                    Duration = 1500,
                    OrderIndex = 2,
                    ContentType = "Video",
                    SectionId = 2,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Section 3 Lectures
                new Lecture
                {
                    Id = 6,
                    Title = "REST API Fundamentals",
                    Description = "Understanding RESTful services",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/lecture6.mp4",
                    Duration = 1000,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 3,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Section 4 Lectures (React)
                new Lecture
                {
                    Id = 7,
                    Title = "What is React?",
                    Description = "Introduction to React library",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/react1.mp4",
                    Duration = 500,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 4,
                    IsFree = true,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 8,
                    Title = "JSX Basics",
                    Description = "Understanding JSX syntax",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/react2.mp4",
                    Duration = 700,
                    OrderIndex = 2,
                    ContentType = "Video",
                    SectionId = 4,
                    IsFree = true,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 9,
                    Title = "Components and Props",
                    Description = "Building reusable components",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/react3.mp4",
                    Duration = 1200,
                    OrderIndex = 3,
                    ContentType = "Video",
                    SectionId = 4,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Section 5 Lectures (React Hooks)
                new Lecture
                {
                    Id = 10,
                    Title = "useState Hook",
                    Description = "Managing component state",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/react4.mp4",
                    Duration = 900,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 5,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 11,
                    Title = "useEffect Hook",
                    Description = "Side effects in React",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/react5.mp4",
                    Duration = 1100,
                    OrderIndex = 2,
                    ContentType = "Video",
                    SectionId = 5,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Section 6 Lectures (Dart)
                new Lecture
                {
                    Id = 12,
                    Title = "Dart Basics",
                    Description = "Variables and data types",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/flutter1.mp4",
                    Duration = 800,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 6,
                    IsFree = true,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 13,
                    Title = "Functions in Dart",
                    Description = "Creating and using functions",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/flutter2.mp4",
                    Duration = 950,
                    OrderIndex = 2,
                    ContentType = "Video",
                    SectionId = 6,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Section 7 Lectures (Flutter Widgets)
                new Lecture
                {
                    Id = 14,
                    Title = "Stateless vs Stateful Widgets",
                    Description = "Understanding widget types",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/flutter3.mp4",
                    Duration = 1100,
                    OrderIndex = 1,
                    ContentType = "Video",
                    SectionId = 7,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Lecture
                {
                    Id = 15,
                    Title = "Layout Widgets",
                    Description = "Container, Row, Column, Stack",
                    VideoUrl = "https://sample-videos.com/video321/mp4/720/flutter4.mp4",
                    Duration = 1300,
                    OrderIndex = 2,
                    ContentType = "Video",
                    SectionId = 7,
                    IsFree = false,
                    CreatedAt = seedDate,
                    IsDeleted = false
                }
            );

            // 8️⃣ QUIZZES
            modelBuilder.Entity<Quiz>().HasData(
                new Quiz
                {
                    Id = 1,
                    Title = "ASP.NET Core Basics Quiz",
                    Description = "Test your knowledge of ASP.NET Core fundamentals",
                    PassingScore = 70,
                    SectionId = 1,
                    OrderIndex = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Quiz
                {
                    Id = 2,
                    Title = "React Fundamentals Assessment",
                    Description = "Assess your React fundamentals",
                    PassingScore = 70,
                    SectionId = 4,
                    OrderIndex = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                }
            );

            // 9️⃣ QUESTIONS
            modelBuilder.Entity<Question>().HasData(
                // Quiz 1 Questions
                new Question
                {
                    Id = 1,
                    QuizId = 1,
                    QuestionText = "What does ASP stand for in ASP.NET Core?",
                    Type = QuestionType.MultipleChoice,
                    Points = 10,
                    OrderIndex = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Question
                {
                    Id = 2,
                    QuizId = 1,
                    QuestionText = "Is ASP.NET Core cross-platform?",
                    Type = QuestionType.TrueFalse,
                    Points = 5,
                    OrderIndex = 2,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Question
                {
                    Id = 3,
                    QuizId = 1,
                    QuestionText = "Which pattern does ASP.NET Core MVC use?",
                    Type = QuestionType.MultipleChoice,
                    Points = 10,
                    OrderIndex = 3,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },

                // Quiz 2 Questions
                new Question
                {
                    Id = 4,
                    QuizId = 2,
                    QuestionText = "What is JSX?",
                    Type = QuestionType.MultipleChoice,
                    Points = 10,
                    OrderIndex = 1,
                    CreatedAt = seedDate,
                    IsDeleted = false
                },
                new Question
                {
                    Id = 5,
                    QuizId = 2,
                    QuestionText = "React uses a Virtual DOM?",
                    Type = QuestionType.TrueFalse,
                    Points = 5,
                    OrderIndex = 2,
                    CreatedAt = seedDate,
                    IsDeleted = false
                }
            );

            // 🔟 ANSWERS
            modelBuilder.Entity<Answer>().HasData(
                // Question 1 Answers
                new Answer { Id = 1, QuestionId = 1, AnswerText = "Active Server Pages", IsCorrect = true, OrderIndex = 1, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 2, QuestionId = 1, AnswerText = "Advanced System Programming", IsCorrect = false, OrderIndex = 2, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 3, QuestionId = 1, AnswerText = "Application Service Provider", IsCorrect = false, OrderIndex = 3, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 4, QuestionId = 1, AnswerText = "Automated Server Protocol", IsCorrect = false, OrderIndex = 4, CreatedAt = seedDate, IsDeleted = false },

                // Question 2 Answers
                new Answer { Id = 5, QuestionId = 2, AnswerText = "True", IsCorrect = true, OrderIndex = 1, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 6, QuestionId = 2, AnswerText = "False", IsCorrect = false, OrderIndex = 2, CreatedAt = seedDate, IsDeleted = false },

                // Question 3 Answers
                new Answer { Id = 7, QuestionId = 3, AnswerText = "Model-View-Controller", IsCorrect = true, OrderIndex = 1, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 8, QuestionId = 3, AnswerText = "Model-View-Presenter", IsCorrect = false, OrderIndex = 2, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 9, QuestionId = 3, AnswerText = "Model-View-ViewModel", IsCorrect = false, OrderIndex = 3, CreatedAt = seedDate, IsDeleted = false },

                // Question 4 Answers
                new Answer { Id = 10, QuestionId = 4, AnswerText = "JavaScript XML - syntax extension", IsCorrect = true, OrderIndex = 1, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 11, QuestionId = 4, AnswerText = "Java Scripting Extension", IsCorrect = false, OrderIndex = 2, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 12, QuestionId = 4, AnswerText = "JavaScript Extension Module", IsCorrect = false, OrderIndex = 3, CreatedAt = seedDate, IsDeleted = false },

                // Question 5 Answers
                new Answer { Id = 13, QuestionId = 5, AnswerText = "True", IsCorrect = true, OrderIndex = 1, CreatedAt = seedDate, IsDeleted = false },
                new Answer { Id = 14, QuestionId = 5, AnswerText = "False", IsCorrect = false, OrderIndex = 2, CreatedAt = seedDate, IsDeleted = false }
            );

            // 1️⃣1️⃣ COURSE COUPONS
            modelBuilder.Entity<CourseCoupon>().HasData(
                new CourseCoupon { CourseId = 1, CouponId = 1 },
                new CourseCoupon { CourseId = 1, CouponId = 2 },
                new CourseCoupon { CourseId = 2, CouponId = 1 },
                new CourseCoupon { CourseId = 2, CouponId = 2 },
                new CourseCoupon { CourseId = 3, CouponId = 1 }
            );







        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = now;
                        entry.Entity.UpdatedAt = null;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = now;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.UpdatedAt = now;
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }


    }
}
