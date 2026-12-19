using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerStudy.Migrations
{
    /*
     * [Migration을 처음 보는 사람을 위한 핵심 구분]
     *
     * Code First: C# 모델을 먼저 작성하고 그 설계를 DB 구조로 옮기는 방식입니다.
     * Migration: 모델이 어떻게 바뀌었는지 기록한 "DB 변경 설계도"입니다.
     * Add-Migration Ranking: 설계도 파일을 생성합니다. 이때 실제 DB는 아직 바뀌지 않습니다.
     * Update-Database: 만들어 둔 설계도를 실제 DB에 적용합니다.
     *
     * GameResult.cs -> ApplicationDbContext -> 이 Migration -> Update-Database -> GameResults 테이블
     */

    // 이 클래스는 `Add-Migration Ranking` 명령으로 EF Core가 생성한 DB 변경 설계도입니다.
    // 일반 HTTP 요청에서 직접 실행되는 코드가 아니며, `Update-Database`를 실행할 때 Up()이 적용됩니다.
    // 따라서 이 파일이 존재한다는 사실만으로 실제 DB 테이블까지 생성됐다고 판단하면 안 됩니다.
    /// <inheritdoc />
    public partial class Ranking : Migration
    {
        // Migration을 앞으로 적용할 때 실행되는 변경 내용입니다.
        // 이번 Migration은 GameResult 모델에 맞는 GameResults 테이블을 새로 만듭니다.
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                // ApplicationDbContext의 DbSet 속성 이름과 연결되는 실제 테이블 이름입니다.
                name: "GameResults",
                columns: table => new
                {
                    // Id는 null을 허용하지 않는 정수 열입니다.
                    // Identity(1, 1)는 1부터 시작해 새 행마다 1씩 증가하는 번호를
                    // SQL Server가 자동으로 만들어 준다는 의미입니다.
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),

                    // 아래 열들은 GameResult 속성을 SQL Server 자료형으로 바꾼 결과입니다.
                    // nullable: false는 해당 DB 열에 SQL NULL 값을 허용하지 않는다는 뜻입니다.
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    // Id를 기본 키로 지정하여 각 GameResults 행을 고유하게 구별합니다.
                    table.PrimaryKey("PK_GameResults", x => x.Id);
                });
        }

        // Migration을 되돌릴 때 실행되는 역방향 변경 내용입니다.
        // 이번 Migration이 만든 GameResults 테이블 전체를 삭제하므로,
        // 실제 데이터가 있는 환경에서 롤백할 때는 데이터 손실 가능성을 먼저 확인해야 합니다.
        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GameResults");
        }
    }
}
