using Microsoft.EntityFrameworkCore;
using ServerStudy.Data;

namespace ServerStudy
{
    /*
     * [이 파일을 읽기 전에 보는 전체 흐름]
     *
     * 1. 사용자가 브라우저나 Postman에서 HTTP 요청을 보냅니다.
     * 2. Program.cs가 준비한 라우팅 규칙이 알맞은 Controller 메서드를 찾습니다.
     * 3. Controller가 필요하면 ApplicationDbContext를 통해 DB에 작업을 요청합니다.
     * 4. EF Core가 C# 명령을 SQL Server가 이해할 명령으로 바꿉니다.
     * 5. Controller가 결과를 JSON 등의 HTTP 응답으로 사용자에게 돌려줍니다.
     *
     * ASP.NET Core: Microsoft가 제공하는 C# 웹 애플리케이션 제작 도구 모음입니다.
     * EF Core: C# 코드로 DB를 조회하고 저장하도록 도와주는 데이터 접근 도구입니다.
     * SQL Server: 표 형태로 데이터를 오래 저장하고 관리하는 DB 프로그램입니다.
     * appsettings.json: 서버 실행에 필요한 값을 JSON 형식으로 적어 두는 설정 파일입니다.
     *
     * Program.cs는 위 흐름이 가능하도록 서버의 부품을 "조립"하는 파일입니다.
     * 랭킹을 실제로 조회·저장하는 자세한 코드는 RankingController.cs에 있습니다.
     */

    // ServerStudy 서버의 시작점입니다.
    // 이 파일의 역할은 "서비스를 준비하고 → 요청 경로를 연결하고 → 서버를 실행"하는 것입니다.
    // 실제 랭킹 조회·수정 로직은 Controllers 폴더에 분리되어 있습니다.
    public class Program
    {
        public static void Main(string[] args)
        {
            // Builder는 서버 실행에 필요한 설정과 부품을 차례로 담는 준비 상자라고 생각하면 됩니다.
            // appsettings.json, 환경 변수, 명령줄 옵션을 읽을 수 있고,
            // 의존성 주입(DI)에 사용할 서비스 목록도 여기에 준비합니다.
            var builder = WebApplication.CreateBuilder(args);

            // appsettings.json의
            // ConnectionStrings -> DefaultConnection 값을 읽습니다.
            // 연결 문자열(Connection String)은 "어느 DB 서버의 어떤 데이터베이스에
            // 어떤 방식으로 접속할지"를 한 줄로 적은 DB 주소표입니다.
            // 이름이 없거나 값이 비어 있으면 잘못된 DB 설정으로 계속 실행하지 않고
            // 시작 단계에서 즉시 예외를 발생시켜 원인을 분명히 보여 줍니다.
            var connectionstring = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Defaultconnection missing");

            // 의존성 주입(DI)은 필요한 객체를 각 클래스가 직접 만들지 않고,
            // 서버가 미리 준비했다가 필요한 클래스에 전달해 주는 방식입니다.
            // 여기서는 ApplicationDbContext를 DI 컨테이너에 등록합니다.
            // 이후 RankingController 생성자에서 ApplicationDbContext를 요청하면
            // 프레임워크가 요청 단위로 알맞은 DbContext 객체를 만들어 전달합니다.
            // UseSqlServer는 이 DbContext가 SQL Server와 위 연결 문자열을 사용한다는 뜻입니다.
            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionstring));

            // [ApiController], [Route], [HttpGet] 같은 Controller 기능을 사용할 수 있도록
            // MVC Controller 관련 서비스를 등록합니다.
            // 여기서 서비스(Service)는 서버가 실행 중에 사용할 기능 또는 객체를 뜻합니다.
            builder.Services.AddControllers();

            // 위에서 등록한 설정과 서비스를 바탕으로 실제 웹 애플리케이션을 만듭니다.
            // Build 이후에는 서비스 등록을 추가하기보다 요청 처리 파이프라인을 구성합니다.
            var app = builder.Build();

            // Controllers 폴더의 Attribute Routing을 실제 HTTP 엔드포인트로 연결합니다.
            // 예: [Route("api/[controller]")]가 붙은 RankingController는 /api/Ranking이 됩니다.
            // 이 줄이 없다면 Controller 클래스를 작성해도 HTTP 주소와 연결되지 않습니다.
            app.MapControllers();

            // 서버를 실행하고 HTTP 요청을 계속 기다립니다.
            // 실행 주소와 포트는 Properties/launchSettings.json 또는 콘솔의
            // "Now listening on" 메시지에서 확인해야 하며, 수업 예시 포트와 다를 수 있습니다.
            app.Run();
        }
    }
}
