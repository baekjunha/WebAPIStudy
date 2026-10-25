using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ServerStudy.Data;
using ServerStudy.Models;

namespace ServerStudy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RankingController : ControllerBase
    {
        ApplicationDbContext _context;
        public RankingController(ApplicationDbContext context)
        {
            _context = context;
        }
    

    [HttpGet]
    public List<GameResult> GetGameResults()
        {
            List<GameResult> results = _context.GameResults
                .OrderByDescending(Item=>Item.Score).ToList();

            return results;
        }



   
        [HttpGet("{id:int}")]
        public ActionResult<GameResult> GetGameResult(int id)
        {
            GameResult? gameResult = _context.GameResults
                .FirstOrDefault(item => item.Id == id);

            if (gameResult is null)
            {
                return NotFound();
            }

            return Ok(gameResult);
        }

        // Delete (DELETE)
        // 자원 삭제. 보통 별도의 Body 없이 URL의 ID 만으로 삭제 대상을 지정.
        // DELETE => localhost:9999/api/ranking/5
        [HttpDelete("{id}")]
        public bool DeleteGameResult(int id)
        {
            GameResult findResult = _context.GameResults.Where(item => item.Id == id).FirstOrDefault();
            if (findResult == null)
                return false;

            _context.GameResults.Remove(findResult);
            _context.SaveChanges();
            return true;
        }


        // 자원 수정. 변경할 데이터를 Body에 담아서 전송
        // PUT => localhost:9999/api/ranking  |  body : {"userName" : "김영훈", "Score" : "888"}
        [HttpPut]
        public bool UpdateGameResult([FromBody] GameResult gameResult)
        {
            GameResult findResult = _context.GameResults.Where(item => item.Id == gameResult.Id).FirstOrDefault();
            if (findResult == null)
                return false;

            findResult.UserName = gameResult.UserName;
            findResult.UserEmail = gameResult.UserEmail;
            findResult.Score = gameResult.Score;
            findResult.Date = gameResult.Date;

            _context.SaveChanges();
            return true;
        }

        // Create (POST)
        // 새로운 자원 생성. 데이터를 Body 부분에 담아서 전송
        // POST => localhost:9999/api/ranking  |  body : {"userName" : "김영훈", "Score" : "999"}
        [HttpPost]
        public bool AddGameResult([FromBody] GameResult gameResult)
        {
            _context.GameResults.Add(gameResult);
            if (_context.SaveChanges() > 0)
                return true;
            else
                return false;
        }
    }


}
