# WebAPIStudy

ASP.NET Core를 연습하는 .NET 8 솔루션입니다. 간단한 HTTP 응답을 확인하는 `WebAPIStudy`와, SQL Server에 게임 결과를 저장하는 `ServerStudy`가 별도 앱으로 들어 있습니다.

## 1. Hello World 앱

.NET **8 SDK**를 설치하고 저장소 폴더에서 실행합니다. 이 앱은 SQL Server 없이 시작할 수 있습니다.

~~~powershell
dotnet run --project WebAPIStudy/WebAPIStudy.csproj --no-launch-profile -- --urls http://127.0.0.1:5209
~~~

[localhost:5209](http://127.0.0.1:5209)를 열면 `Hello World!` 응답을 확인할 수 있습니다.

## 2. 게임 랭킹 API

SQL Server 또는 SQL Server Express와 EF Core 8용 `dotnet-ef`를 준비합니다. PowerShell에서 연결 문자열을 설정한 다음 마이그레이션을 적용합니다.

~~~powershell
$project = 'ServerStudy/ServerStudy.csproj'
$env:ConnectionStrings__DefaultConnection = '<SQL Server 연결 문자열>'
dotnet restore $project
dotnet ef database update --project $project
dotnet run --project $project --no-launch-profile -- --urls http://127.0.0.1:5251
~~~

[localhost:5251/api/Ranking](http://127.0.0.1:5251/api/Ranking)에서 게임 결과 목록을 확인합니다. 새 DB에서 결과가 아직 없으면 빈 목록이 정상입니다.

## 소스 위치

| 파일 | 역할 |
| --- | --- |
| [`WebAPIStudy/Program.cs`](./WebAPIStudy/Program.cs) | Hello World 엔드포인트 |
| [`ServerStudy/Program.cs`](./ServerStudy/Program.cs) | 랭킹 API와 SQL Server 연결 설정 |
| [`ServerStudy/Controllers/RankingController.cs`](./ServerStudy/Controllers/RankingController.cs) | 랭킹 결과 등록·조회·변경·삭제 |
| [`ServerStudy/Models/GameResult.cs`](./ServerStudy/Models/GameResult.cs) | 게임 결과 모델 |
