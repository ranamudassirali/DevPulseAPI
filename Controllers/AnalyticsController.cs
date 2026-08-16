using DevPulseAPI.Data;
using Microsoft.AspNetCore.Mvc;

namespace DevPulseAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        // GET: api/analytics/weekly
        [HttpGet("weekly")]
        public ActionResult GetWeeklySummary()
        {
            var oneWeekAgo = DateTime.Today.AddDays(-7);
            var weeklyLogs = DataStore.Logs
                .Where(l => l.Date >= oneWeekAgo)
                .ToList();

            if (weeklyLogs.Count == 0)
                return NotFound(new { message = "No logs found for this week!" });

            var summary = new
            {
                totalDaysLogged = weeklyLogs.Count,
                averageProductivity = Math.Round(weeklyLogs.Average(l => l.ProductivityScore), 1),
                averageHoursWorked = Math.Round(weeklyLogs.Average(l => l.HoursWorked), 1),
                mostCommonMood = weeklyLogs
                    .GroupBy(l => l.Mood)
                    .OrderByDescending(g => g.Count())
                    .First().Key,
                bestDay = weeklyLogs
                    .OrderByDescending(l => l.ProductivityScore)
                    .First()
            };

            return Ok(summary);
        }

        // GET: api/analytics/streak
        [HttpGet("streak")]
        public ActionResult GetStreak()
        {
            if (DataStore.Logs.Count == 0)
                return NotFound(new { message = "No logs found!" });

            var streak = 0;
            var checkDate = DateTime.Today;

            while (DataStore.Logs.Any(l => l.Date.Date == checkDate))
            {
                streak++;
                checkDate = checkDate.AddDays(-1);
            }

            return Ok(new
            {
                currentStreak = streak,
                message = streak > 0 ? $"{streak} consecutive days logged! 🔥" : "No streak yet!"
            });
        }

        // GET: api/analytics/best
        [HttpGet("best")]
        public ActionResult GetBestDay()
        {
            if (DataStore.Logs.Count == 0)
                return NotFound(new { message = "No logs found!" });

            var bestDay = DataStore.Logs
                .OrderByDescending(l => l.ProductivityScore)
                .First();

            return Ok(new
            {
                date = bestDay.Date,
                productivityScore = bestDay.ProductivityScore,
                mood = bestDay.Mood,
                hoursWorked = bestDay.HoursWorked,
                tasksDone = bestDay.TasksDone
            });
        }
    }
}