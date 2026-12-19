using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerStudy.Data;
using ServerStudy.Models;

namespace ServerStudy.Controllers
{
    /*
     * [랭킹 API를 처음 보는 사람을 위한 전체 지도]
     *
     * API는 다른 프로그램이 정해진 주소와 형식으로 기능을 사용할 수 있게 만든 접점입니다.
     * JSON은 이름과 값을 문자로 표현하는 데이터 형식입니다.
     * DB(Database)는 서버를 껐다 켜도 남아 있어야 할 데이터를 저장하는 곳입니다.
     * EF Core는 C# 객체와 DB 테이블 사이를 연결해 주는 번역 도구입니다.
     * Request Body는 POST·PUT 요청과 함께 서버로 보내는 실제 데이터 부분입니다.
     * 상태 코드는 처리 결과를 나타내는 숫자입니다. 200은 성공, 404는 대상을 찾지 못했다는 뜻입니다.
     * null은 "객체가 존재하지 않음"을 나타내는 C# 값이고, bool은 true/false 두 값만 갖는 자료형입니다.
     *
     * 요청                                      실행되는 메서드            DB 작업
     * GET    /api/Ranking                    -> GetGameResults()       -> 전체 조회
     * GET    /api/Ranking/3                  -> GetGameResult(3)       -> Id 3 조회
     * POST   /api/Ranking + JSON Body        -> AddGameResult()        -> 새 행 추가
     * PUT    /api/Ranking + JSON Body        -> UpdateGameResult()     -> 기존 행 수정
     * DELETE /api/Ranking/3                  -> DeleteGameResult(3)    -> Id 3 삭제
     *
     * 주소가 같아도 GET·POST·PUT처럼 HTTP 메서드가 다르면 서로 다른 기능이 실행됩니다.
     */

    // 이 Controller가 담당하는 기본 주소는 /api/Ranking입니다.
    // 같은 주소라도 [HttpGet], [HttpPost], [HttpPut], [HttpDelete]에 따라
    // 조회·생성·수정·삭제 중 서로 다른 메서드가 실행됩니다.
    [Route("api/[controller]")]
    [ApiController]
    // ControllerBase는 JSON 응답, 200 OK, 404 Not Found 같은
    // API용 HTTP 응답을 쉽게 만들 수 있게 기본 기능을 제공하는 부모 클래스입니다.
    public class RankingController : ControllerBase
    {
        // DbContext는 C# 코드가 데이터베이스와 대화하는 작업 창구입니다.
        // SQL Server 자체를 담는 것이 아니라, EF Core가 DB 연결과
        // GameResult 엔터티의 변경 상태를 관리할 때 사용하는 객체입니다.
        ApplicationDbContext _context;

        // 생성자 주입(Constructor Injection): Program.cs의 AddDbContext 등록을 보고
        // ASP.NET Core가 ApplicationDbContext 객체를 만들어 이 생성자에 전달합니다.
        // 덕분에 Controller가 연결 문자열을 읽거나 DbContext를 직접 new 하지 않아도 됩니다.
        public RankingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET /api/Ranking
        // 전체 GameResults를 읽어 Score가 높은 기록부터 JSON 배열로 반환합니다.
        // JSON 배열은 여러 결과를 대괄호로 묶은 형태입니다. 예: [{...}, {...}]
        [HttpGet]
        public List<GameResult> GetGameResults()
        {
            // OrderByDescending까지는 "어떻게 조회할지" 쿼리를 구성하는 단계입니다.
            // ToList()가 호출될 때 EF Core가 SQL을 실행하고 결과를 C# 목록으로 가져옵니다.
            // 이처럼 C# 문법으로 목록을 조회·정렬하는 방식을 LINQ 쿼리라고 합니다.
            List<GameResult> results = _context.GameResults
                .OrderByDescending(Item=>Item.Score).ToList();

            // ASP.NET Core가 List<GameResult>를 JSON 배열로 직렬화해 응답합니다.
            return results;
        }

        // GET /api/Ranking/3
        // {id:int}는 URL의 마지막 구간이 정수일 때만 이 메서드와 연결하고,
        // 그 숫자를 id에 넣어 줍니다. 여기의 id는 UserId가 아니라 GameResult 행의 Id입니다.
        [HttpGet("{id:int}")]
        public ActionResult<GameResult> GetGameResult(int id)
        {
            // Id가 일치하는 첫 행을 찾습니다. 없으면 FirstOrDefault가 null을 반환하므로
            // GameResult?의 물음표로 "값이 없을 수 있음"을 타입에 표시합니다.
            GameResult? gameResult = _context.GameResults
                .FirstOrDefault(item => item.Id == id);

            if (gameResult is null)
            {
                // 데이터가 없다는 사실을 HTTP 404 Not Found 상태 코드로 전달합니다.
                return NotFound();
            }

            // 데이터가 있으면 HTTP 200 OK와 함께 GameResult 한 건을 JSON으로 반환합니다.
            return Ok(gameResult);
        }

        // DELETE /api/Ranking/5
        // 삭제할 대상을 요청 Body가 아니라 URL의 Id로 지정하는 실습입니다.
        // 실제 포트는 9999로 고정된 것이 아니라 실행 콘솔이나 launchSettings.json에서 확인합니다.
        [HttpDelete("{id}")]
        public bool DeleteGameResult(int id)
        {
            // 먼저 삭제 대상이 실제로 존재하는지 찾습니다.
            // FirstOrDefault()는 못 찾으면 null을 반환할 수 있지만 수업 원문 선언을 유지했기 때문에
            // 현재 프로젝트에서는 이 줄에 nullable 경고(CS8600)가 발생합니다.
            GameResult findResult = _context.GameResults.Where(item => item.Id == id).FirstOrDefault();
            if (findResult == null)
                // 주의: false는 HTTP 404가 아니라 HTTP 응답 본문에 담기는 Boolean 값입니다.
                return false;

            // Remove()는 곧바로 SQL DELETE를 실행하지 않고
            // EF Core에게 이 엔터티를 "삭제 예정"으로 표시합니다.
            _context.GameResults.Remove(findResult);

            // SaveChanges()가 호출되는 이 시점에 실제 DB 삭제가 실행됩니다.
            _context.SaveChanges();
            return true;
        }

        // PUT /api/Ranking
        // 수정할 Id와 새 값을 JSON Body에 담아 보내는 수업 방식입니다.
        // PUT /api/Ranking/5처럼 URL에 Id를 넣는 방식도 흔하지만 현재 코드는 Body의 Id를 사용합니다.
        // 요청 Body 예시: { "id": 7, "userName": "홍길동", "score": 888, ... }
        [HttpPut]
        public bool UpdateGameResult([FromBody] GameResult gameResult)
        {
            // [FromBody]는 요청 본문의 JSON을 GameResult 객체로 바꾸도록 지시합니다.
            // 문자 형식의 JSON을 C# 객체로 바꾸는 과정을 "역직렬화"라고 부릅니다.
            // JSON 안의 Id와 같은 기존 행을 찾아 수정 대상을 결정합니다.
            GameResult findResult = _context.GameResults.Where(item => item.Id == gameResult.Id).FirstOrDefault();
            if (findResult == null)
                // 이 false도 HTTP 404 상태 코드가 아니라 Boolean 응답 본문입니다.
                return false;

            // 조회한 findResult는 현재 DbContext가 추적하고 있습니다.
            // 속성 값을 바꾸면 EF Core가 원래 값과 새 값의 차이를 기억합니다.
            // 현재 수업 코드는 UserId는 수정하지 않고 아래 네 속성만 갱신합니다.
            findResult.UserName = gameResult.UserName;
            findResult.UserEmail = gameResult.UserEmail;
            findResult.Score = gameResult.Score;
            findResult.Date = gameResult.Date;

            // 추적된 속성 변경을 SQL UPDATE로 변환하여 실제 DB에 반영합니다.
            _context.SaveChanges();
            return true;
        }

        // POST /api/Ranking
        // 새로운 GameResult 한 건을 JSON Body로 받아 생성합니다.
        // 요청 Body 예시:
        // { "userId": 1, "userEmail": "test@example.com", "userName": "홍길동",
        //   "score": 900, "date": "2026-10-21T10:00:00" }
        // 새 행의 Id는 DB가 만들기 때문에 위 JSON에는 id가 없습니다.
        [HttpPost]
        public bool AddGameResult([FromBody] GameResult gameResult)
        {
            // Add()는 객체를 즉시 DB에 저장하지 않고
            // EF Core 변경 추적기에 "새로 추가할 엔터티"로 등록합니다.
            // Id는 SQL Server의 Identity 열이 자동 생성하므로 POST JSON에서는 보통 제외합니다.
            _context.GameResults.Add(gameResult);

            // SaveChanges()에서 실제 SQL INSERT가 실행됩니다.
            // 반환값은 DB에 반영된 상태 항목 수이며, 0보다 크면 true를 응답합니다.
            if (_context.SaveChanges() > 0)
                return true;
            else
                return false;
        }
    }
}
