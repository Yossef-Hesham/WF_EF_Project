using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ITI_WF.Migrations
{
    /// <inheritdoc />
    public partial class V01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Topics",
                newName: "TopId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Students",
                newName: "StId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Instructors",
                newName: "InsId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Departments",
                newName: "DeptId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Courses",
                newName: "CrsId");

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "InsId", "DeptId", "InsDegree", "InsName", "Salary" },
                values: new object[,]
                {
                    { 1, null, "PhD", "Ali Ahmed", 5000m },
                    { 2, null, "MSc", "Sara Mohamed", 4000m }
                });

            migrationBuilder.InsertData(
                table: "Topics",
                columns: new[] { "TopId", "TopName" },
                values: new object[,]
                {
                    { 1, "Programming" },
                    { 2, "Databases" },
                    { 3, "Networking" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "CrsId", "CrsDuration", "CrsName", "TopId" },
                values: new object[,]
                {
                    { 1, 30, "C# Basics", 1 },
                    { 2, 25, "SQL Server", 2 },
                    { 3, 20, "Networking 101", 3 }
                });

            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "DeptId", "DeptDesc", "DeptLocation", "DeptManager", "DeptName", "ManagerHiredate" },
                values: new object[,]
                {
                    { 1, "Computer Science", "Building A", 1, "CS", null },
                    { 2, "Information Technology", "Building B", 2, "IT", null }
                });

            migrationBuilder.InsertData(
                table: "InsCourses",
                columns: new[] { "CrsId", "InsId", "Evaluation" },
                values: new object[,]
                {
                    { 1, 1, "Excellent" },
                    { 2, 2, "Good" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StId", "DeptId", "StAddress", "StAge", "StFname", "StLname", "StSuper" },
                values: new object[] { 1, 1, "Cairo", 22, "Mohamed", "Ali", null });

            migrationBuilder.InsertData(
                table: "StudCourses",
                columns: new[] { "CrsId", "StId", "Grade" },
                values: new object[] { 1, 1, 95 });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StId", "DeptId", "StAddress", "StAge", "StFname", "StLname", "StSuper" },
                values: new object[] { 2, 2, "Alexandria", 21, "Ahmed", "Hassan", 1 });

            migrationBuilder.InsertData(
                table: "StudCourses",
                columns: new[] { "CrsId", "StId", "Grade" },
                values: new object[] { 2, 2, 88 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CrsId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "InsCourses",
                keyColumns: new[] { "CrsId", "InsId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "InsCourses",
                keyColumns: new[] { "CrsId", "InsId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "StudCourses",
                keyColumns: new[] { "CrsId", "StId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "StudCourses",
                keyColumns: new[] { "CrsId", "StId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CrsId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "CrsId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Topics",
                keyColumn: "TopId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "StId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Topics",
                keyColumn: "TopId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Topics",
                keyColumn: "TopId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "DeptId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "InsId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "InsId",
                keyValue: 1);

            migrationBuilder.RenameColumn(
                name: "TopId",
                table: "Topics",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "StId",
                table: "Students",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "InsId",
                table: "Instructors",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "DeptId",
                table: "Departments",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "CrsId",
                table: "Courses",
                newName: "Id");
        }
    }
}
