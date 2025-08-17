namespace EventEase.Services
{
    public class UserSessionService
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public bool IsRegistered => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Email);
    }
}
