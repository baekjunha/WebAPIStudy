using Microsoft.EntityFrameworkCore;
using ServerStudy.Models;
using System.Collections.Generic;

namespace ServerStudy.Data
{
    /*
     * [왜 이 클래스가 필요한가?]
     *
     * GameResult는 "데이터 한 건의 모양"만 정의합니다.
     * ApplicationDbContext는 그 GameResult를 실제 SQL Server의 GameResults 테이블과
     * 연결하여 조회·추가·수정·삭제할 수 있게 해 주는 EF Core의 작업 창구입니다.
     *
     * Controller -> ApplicationDbContext -> EF Core가 SQL 생성 -> SQL Server
     * SQL Server -> 조회 결과 -> GameResult 객체 -> Controller -> JSON 응답
     */

    // 프로젝트 전용 EF Core DbContext입니다.
    // DbContext는 C# 객체를 SQL Server 테이블과 연결하고,
    // 조회 쿼리 생성·변경 추적·저장을 담당하는 DB 작업 창구입니다.
    public class ApplicationDbContext : DbContext
    {
        // GameResult 여러 건을 GameResults 테이블처럼 다루는 진입점입니다.
        // 예: 조회는 _context.GameResults.Where(...), 추가는 _context.GameResults.Add(...)로 수행합니다.
        // DbSet 선언은 매핑 대상을 알려 주는 단계이며 실제 테이블 생성에는 Migration 적용이 필요합니다.
        public DbSet<GameResult> GameResults { get; set; }

        // Program.cs의 AddDbContext에서 준비한 DB 공급자와 연결 문자열 설정을 전달받습니다.
        // DbContextOptions<ApplicationDbContext>에는 "SQL Server를 사용한다"와
        // "어느 DB에 연결한다" 같은 정보가 담깁니다.
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            // 별도 초기화 코드가 없어도 base(options)가 부모 DbContext에 설정을 전달합니다.
        }
    }
}
