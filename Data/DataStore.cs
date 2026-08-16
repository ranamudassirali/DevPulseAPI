using DevPulseAPI.Models;

namespace DevPulseAPI.Data
{
    public static class DataStore
    {
        public static List<DailyLog> Logs { get; set; } = new List<DailyLog>();
        private static int _nextId = 1;

        public static int GetNextId()
        {
            return _nextId++;
        }
    }
}