using Microsoft.AspNetCore.Mvc;

namespace ServerStudy.Controllers
{
    /*
     * [Controller를 처음 보는 사람을 위한 용어]
     *
     * Controller: 들어온 HTTP 요청을 받아 어떤 C# 코드를 실행할지 정하는 클래스입니다.
     * Route(경로): /api/Values처럼 서버 안의 기능을 구별하는 주소 부분입니다.
     * Endpoint: HTTP 메서드와 주소를 합쳐 실제로 호출할 수 있게 만든 접점입니다.
     * Response Body: 서버가 답으로 보내는 실제 내용입니다.
     * Content-Type: 응답 내용이 HTML인지 JSON인지 클라이언트에 알려 주는 표지입니다.
     * Attribute: [HttpGet]처럼 대괄호로 적어 클래스나 메서드에 추가 의미를 붙이는 C# 표시입니다.
     *
     * 이 파일의 흐름:
     * GET /api/Values -> Get() 실행 -> HTML 문자열 반환 -> 브라우저가 빨간 글자로 표시
     */

    // [ApiController]는 이 클래스가 HTTP API 요청을 처리하는 Controller라는 사실을
    // ASP.NET Core에 알려 줍니다. 모델 바인딩과 입력 검증 같은 API용 동작도 활성화됩니다.
    [ApiController]

    // [controller]는 ValuesController에서 "Controller"를 뺀 "Values"로 바뀝니다.
    // 따라서 이 Controller의 기본 주소는 /api/Values입니다.
    [Route("api/[controller]")]

    // Controller는 요청을 받고 HTTP 응답을 만드는 기본 기능을 제공합니다.
    // 이 실습에서는 Content()로 응답 본문과 Content-Type을 직접 지정합니다.
    public class ValuesController : Controller
    {
        // HTTP GET /api/Values 요청을 아래 Get() 메서드와 연결합니다.
        [HttpGet]
        public ContentResult Get()
        {
            // C# 입장에서는 HTML 태그도 단순한 문자열입니다.
            // 현재는 고정 문자열이지만, 실제 서비스에서 사용자 입력을 가공 없이
            // HTML에 넣으면 XSS 보안 문제가 생길 수 있으므로 주의해야 합니다.
            string msg = "<span style='color:red'>Test1</span>";

            // 응답 본문에는 msg를 넣고 Content-Type을 text/html로 지정합니다.
            // 브라우저는 이 정보를 보고 태그를 글자로 출력하지 않고 HTML로 해석하여
            // 빨간색 Test1을 렌더링합니다. JSON 응답과 표현 형식이 다른 지점입니다.
            return Content(msg, "text/html");
        }
    }
}
