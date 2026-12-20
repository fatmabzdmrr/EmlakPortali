namespace EmlakPortali.ViewModels
{
    // AJAX isteklerine dönen ortak JSON cevabı (hocanın ResultModel sınıfı).
    public class ResultModel
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public object? Data { get; set; }
    }
}
