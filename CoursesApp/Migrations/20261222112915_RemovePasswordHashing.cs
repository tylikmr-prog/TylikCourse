using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoursesApp.Migrations
{
    /// <inheritdoc />
    public partial class RemovePasswordHashing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "teachers",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "students",
                newName: "password");

            migrationBuilder.RenameColumn(
                name: "password_hash",
                table: "admins",
                newName: "password");

            // Ранее пароли демо-аккаунтов хранились как PBKDF2-хэши.
            // После отказа от хэширования им устанавливается общий пароль 123.
            migrationBuilder.Sql(@"
UPDATE [admins] SET [password] = N'123'
WHERE [login] = N'admin' AND [password] LIKE N'PBKDF2$%';

UPDATE [students] SET [password] = N'123'
WHERE [login] IN (N'student', N'student2', N'student3', N'student4', N'student5')
  AND [password] LIKE N'PBKDF2$%';

UPDATE [teachers] SET [password] = N'123'
WHERE [login] IN (N'teacher', N'teacher2')
  AND [password] LIKE N'PBKDF2$%';
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "password",
                table: "teachers",
                newName: "password_hash");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "students",
                newName: "password_hash");

            migrationBuilder.RenameColumn(
                name: "password",
                table: "admins",
                newName: "password_hash");
        }
    }
}
