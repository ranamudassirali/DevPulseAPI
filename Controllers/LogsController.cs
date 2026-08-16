using DevPulseAPI.Data;
using DevPulseAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        // GET: api/logs
        [HttpGet]
        public ActionResult<List<DailyLog>> GetAll()
        {
            return Ok(DataStore.Logs);
        }

        // POST: api/logs
        [HttpPost]
        public ActionResult<DailyLog> Create(DailyLog log)
        {
            log.Id = DataStore.GetNextId();
            log.Date = DateTime.Today;
            DataStore.Logs.Add(log);
            return CreatedAtAction(nameof(GetById), new { id = log.Id }, log);
        }

        // GET: api/logs/{id}
        [HttpGet("{id}")]
        public ActionResult<DailyLog> GetById(int id)
        {
            var log = DataStore.Logs.FirstOrDefault(l => l.Id == id);
            if (log == null)
                return NotFound();
            return Ok(log);
        }

        // PUT: api/logs/{id}
        [HttpPut("{id}")]
        public ActionResult<DailyLog> Update(int id, DailyLog updatedLog)
        {
            var log = DataStore.Logs.FirstOrDefault(l => l.Id == id);
            if (log == null)
                return NotFound();

            log.Mood = updatedLog.Mood;
            log.ProductivityScore = updatedLog.ProductivityScore;
            log.HoursWorked = updatedLog.HoursWorked;
            log.TasksDone = updatedLog.TasksDone;
            log.Blockers = updatedLog.Blockers;

            return Ok(log);
        }

        // DELETE: api/logs/{id}
        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var log = DataStore.Logs.FirstOrDefault(l => l.Id == id);
            if (log == null)
                return NotFound();

            DataStore.Logs.Remove(log);
            return NoContent();
        }
    }
}