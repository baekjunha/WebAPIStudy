  namespace ServerStudy.Models
{
    /*
     * [Model을 처음 보는 사람을 위한 용어]
     *
     * Model: 프로그램이 다룰 데이터 한 건의 모양을 정한 설계도입니다.
     * Class: 관련된 데이터와 기능을 묶어 새 자료형을 만드는 C# 문법입니다.
     * Property: 객체가 가진 이름 있는 값입니다. { get; set; }으로 읽기와 쓰기를 허용합니다.
     * DB의 행(Row): 저장된 데이터 한 건이며, 여기서는 GameResult 객체 한 개와 대응합니다.
     * DB의 열(Column): 행 안의 각 항목이며 Id, UserName, Score 같은 속성과 대응합니다.
     * JSON: API가 GameResult를 외부 프로그램에 보낼 때 사용하는 문자 기반 데이터 형식입니다.
     * public: 다른 클래스에서도 이 클래스나 속성을 사용할 수 있다는 접근 범위입니다.
     * int: 소수점 없는 정수, string: 글자들의 묶음, DateTime: 날짜와 시각 자료형입니다.
     */

    // 랭킹 기록 "한 건"의 데이터 모양을 정의하는 모델 클래스입니다.
    // 이 클래스만 작성했다고 DB 테이블이 생기는 것은 아닙니다.
    // ApplicationDbContext 등록 -> Migration 생성 -> Update-Database 적용 과정이 더 필요합니다.
    // API 응답에서는 각 public 속성이 JSON 필드로 직렬화됩니다.
    public class GameResult
    {
        // GameResults 테이블에서 각 기록 행을 구별하는 기본 키(Primary Key)입니다.
        // Migration에서 SQL Server Identity로 설정되어 새 행을 INSERT할 때 DB가 자동 생성합니다.
        // 따라서 새 기록을 보내는 POST JSON에는 보통 Id를 직접 넣지 않습니다.
        public int Id { get; set; }

        // 이 기록을 남긴 사용자를 가리키는 번호입니다.
        // 위의 Id는 "게임 결과 행"의 번호이고, UserId는 "사용자"의 번호이므로 역할이 다릅니다.
        public int UserId { get; set; }

        // 사용자의 이메일입니다. 현재 DB 설계에서는 null을 허용하지 않습니다.
        // 초기값이 없어 컴파일러가 CS8618 nullable 경고를 표시하는 현재 수업 코드를 유지하고 있습니다.
        public string UserEmail { get; set; }

        // 랭킹 화면 등에 표시할 사용자 이름입니다.
        // UserEmail과 마찬가지로 null 불가 문자열이지만 초기값이 없어 CS8618 경고가 발생합니다.
        public string UserName { get; set; }

        // 게임 점수입니다. RankingController의 전체 조회에서 이 값을 기준으로 내림차순 정렬합니다.
        public int Score { get; set; }

        // 게임 결과가 기록된 날짜와 시각입니다.
        // 실제 서비스에서는 UTC 저장 정책 등을 별도로 정할 수 있지만,
        // 현재 수업에서는 DateTime 값을 그대로 DB의 datetime2 열에 저장합니다.
        public DateTime Date { get; set; }

    }
}
