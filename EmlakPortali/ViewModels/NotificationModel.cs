namespace EmlakPortali.ViewModels
{
    public class NotificationModel : BaseModel
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Url { get; set; }
        public string Icon { get; set; } = "fa-bell";
        public string Color { get; set; } = "primary";
        public bool IsRead { get; set; }
        public string CreatedText => Created.ToString("dd.MM.yyyy HH:mm");
    }
}
