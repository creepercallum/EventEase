namespace EventEase.Services
{
    public class AttendanceService
    {
        private readonly Dictionary<int, List<string>> attendance = new();

        public void Register(int eventId, string userEmail)
        {
            if (!attendance.ContainsKey(eventId))
                attendance[eventId] = new List<string>();

            if (!attendance[eventId].Contains(userEmail))
                attendance[eventId].Add(userEmail);
        }

        public List<string> GetAttendees(int eventId) =>
            attendance.ContainsKey(eventId) ? attendance[eventId] : new List<string>();
    }
}