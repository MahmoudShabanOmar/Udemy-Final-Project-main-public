using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Udemy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedCoursesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "InstructorId", "IsDeleted", "IsPublished", "Language", "LastUpdatedDate", "Level", "PreviewVideoUrl", "Price", "ShortDescription", "ThumbnailUrl", "Title", "TopicId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Master ASP.NET Core from basics to advanced. Build real-world web applications with Entity Framework, Identity, and Web APIs. Learn MVC architecture, dependency injection, middleware, authentication, authorization, and deployment to Azure.", "instructor-1", false, true, "Arabic", new DateTime(2024, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "https://sample-videos.com/video321/mp4/720/big_buck_bunny_720p_1mb.mp4", 599.99m, "Learn ASP.NET Core, EF Core, and Web APIs", "https://img-c.udemycdn.com/course/750x422/1363070_b1a1_3.jpg", "Complete ASP.NET Core Developer Guide", 1, null, null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Learn React from scratch! Includes Hooks, Redux, React Router, Next.js, TypeScript integration, testing with Jest, performance optimization, and modern best practices. Build 5+ real-world projects.", "instructor-1", false, true, "English", new DateTime(2024, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "https://sample-videos.com/video321/mp4/720/big_buck_bunny_720p_2mb.mp4", 499.99m, "Master React with hands-on projects", "https://img-c.udemycdn.com/course/750x422/1362070_b9a1_2.jpg", "React - The Complete Guide 2024", 2, null, null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Build iOS and Android apps with Flutter and Dart. Learn widgets, state management (Provider, Riverpod, BLoC), navigation, API integration, Firebase, local storage, animations, and publish apps to Play Store and App Store.", "instructor-2", false, true, "Arabic", new DateTime(2024, 1, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "https://sample-videos.com/video321/mp4/720/big_buck_bunny_720p_5mb.mp4", 699.99m, "Create cross-platform mobile apps", "https://img-c.udemycdn.com/course/750x422/2776760_f176_10.jpg", "Flutter & Dart - Complete Development Bootcamp", 3, null, null }
                });

            migrationBuilder.InsertData(
                table: "CourseCoupons",
                columns: new[] { "CouponId", "CourseId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 1, 2 },
                    { 2, 2 },
                    { 1, 3 }
                });

            migrationBuilder.InsertData(
                table: "Sections",
                columns: new[] { "Id", "CourseId", "CreatedAt", "CreatedBy", "IsDeleted", "OrderIndex", "Title", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 1, "Introduction to ASP.NET Core", null, null },
                    { 2, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 2, "Entity Framework Core", null, null },
                    { 3, 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 3, "Building Web APIs", null, null },
                    { 4, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 1, "React Fundamentals", null, null },
                    { 5, 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 2, "React Hooks Deep Dive", null, null },
                    { 6, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 1, "Dart Programming Basics", null, null },
                    { 7, 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 2, "Flutter Widgets", null, null }
                });

            migrationBuilder.InsertData(
                table: "Lectures",
                columns: new[] { "Id", "ContentType", "CreatedAt", "CreatedBy", "Description", "Duration", "IsDeleted", "IsFree", "OrderIndex", "SectionId", "Title", "UpdatedAt", "UpdatedBy", "VideoUrl" },
                values: new object[,]
                {
                    { 1, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Introduction to the framework and its features", 600, false, true, 1, 1, "What is ASP.NET Core?", null, null, "https://sample-videos.com/video321/mp4/720/lecture1.mp4" },
                    { 2, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Install Visual Studio and .NET SDK", 900, false, true, 2, 1, "Setting Up Development Environment", null, null, "https://sample-videos.com/video321/mp4/720/lecture2.mp4" },
                    { 3, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Build a simple Hello World application", 1200, false, false, 3, 1, "Your First ASP.NET Core App", null, null, "https://sample-videos.com/video321/mp4/720/lecture3.mp4" },
                    { 4, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "What is Entity Framework Core", 800, false, false, 1, 2, "Introduction to EF Core", null, null, "https://sample-videos.com/video321/mp4/720/lecture4.mp4" },
                    { 5, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Create database using code first", 1500, false, false, 2, 2, "Code First Approach", null, null, "https://sample-videos.com/video321/mp4/720/lecture5.mp4" },
                    { 6, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Understanding RESTful services", 1000, false, false, 1, 3, "REST API Fundamentals", null, null, "https://sample-videos.com/video321/mp4/720/lecture6.mp4" },
                    { 7, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Introduction to React library", 500, false, true, 1, 4, "What is React?", null, null, "https://sample-videos.com/video321/mp4/720/react1.mp4" },
                    { 8, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Understanding JSX syntax", 700, false, true, 2, 4, "JSX Basics", null, null, "https://sample-videos.com/video321/mp4/720/react2.mp4" },
                    { 9, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Building reusable components", 1200, false, false, 3, 4, "Components and Props", null, null, "https://sample-videos.com/video321/mp4/720/react3.mp4" },
                    { 10, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Managing component state", 900, false, false, 1, 5, "useState Hook", null, null, "https://sample-videos.com/video321/mp4/720/react4.mp4" },
                    { 11, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Side effects in React", 1100, false, false, 2, 5, "useEffect Hook", null, null, "https://sample-videos.com/video321/mp4/720/react5.mp4" },
                    { 12, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Variables and data types", 800, false, true, 1, 6, "Dart Basics", null, null, "https://sample-videos.com/video321/mp4/720/flutter1.mp4" },
                    { 13, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Creating and using functions", 950, false, false, 2, 6, "Functions in Dart", null, null, "https://sample-videos.com/video321/mp4/720/flutter2.mp4" },
                    { 14, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Understanding widget types", 1100, false, false, 1, 7, "Stateless vs Stateful Widgets", null, null, "https://sample-videos.com/video321/mp4/720/flutter3.mp4" },
                    { 15, "Video", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Container, Row, Column, Stack", 1300, false, false, 2, 7, "Layout Widgets", null, null, "https://sample-videos.com/video321/mp4/720/flutter4.mp4" }
                });

            migrationBuilder.InsertData(
                table: "Quizzes",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "Description", "IsDeleted", "LectureId", "OrderIndex", "PassingScore", "SectionId", "Title", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Test your knowledge of ASP.NET Core fundamentals", false, null, 1, 70, 1, "ASP.NET Core Basics Quiz", null, null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "Assess your React fundamentals", false, null, 1, 70, 4, "React Fundamentals Assessment", null, null }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "IsDeleted", "OrderIndex", "Points", "QuestionText", "QuizId", "Type", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 1, 10, "What does ASP stand for in ASP.NET Core?", 1, 0, null, null },
                    { 2, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 2, 5, "Is ASP.NET Core cross-platform?", 1, 1, null, null },
                    { 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 3, 10, "Which pattern does ASP.NET Core MVC use?", 1, 0, null, null },
                    { 4, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 1, 10, "What is JSX?", 2, 0, null, null },
                    { 5, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, 2, 5, "React uses a Virtual DOM?", 2, 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "Answers",
                columns: new[] { "Id", "AnswerText", "CreatedAt", "CreatedBy", "IsCorrect", "IsDeleted", "OrderIndex", "QuestionId", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "Active Server Pages", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, false, 1, 1, null, null },
                    { 2, "Advanced System Programming", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 2, 1, null, null },
                    { 3, "Application Service Provider", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 3, 1, null, null },
                    { 4, "Automated Server Protocol", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 4, 1, null, null },
                    { 5, "True", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, false, 1, 2, null, null },
                    { 6, "False", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 2, 2, null, null },
                    { 7, "Model-View-Controller", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, false, 1, 3, null, null },
                    { 8, "Model-View-Presenter", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 2, 3, null, null },
                    { 9, "Model-View-ViewModel", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 3, 3, null, null },
                    { 10, "JavaScript XML - syntax extension", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, false, 1, 4, null, null },
                    { 11, "Java Scripting Extension", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 2, 4, null, null },
                    { 12, "JavaScript Extension Module", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 3, 4, null, null },
                    { 13, "True", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, true, false, 1, 5, null, null },
                    { 14, "False", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, false, false, 2, 5, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Answers",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CourseCoupons",
                keyColumns: new[] { "CouponId", "CourseId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "CourseCoupons",
                keyColumns: new[] { "CouponId", "CourseId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "CourseCoupons",
                keyColumns: new[] { "CouponId", "CourseId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "CourseCoupons",
                keyColumns: new[] { "CouponId", "CourseId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "CourseCoupons",
                keyColumns: new[] { "CouponId", "CourseId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Lectures",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Questions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Quizzes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Quizzes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Sections",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
