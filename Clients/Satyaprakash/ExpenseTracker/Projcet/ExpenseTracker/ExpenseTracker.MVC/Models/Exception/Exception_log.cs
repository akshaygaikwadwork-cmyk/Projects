namespace ExpenseTracker.MVC.Models.Exception
{
    public class Exception_log
    {
        public int Id { get; set; }
        public int Error_Code { get; set; }
        public string Error_Message { get; set; }
        public DateTime Created_At { get; set; }
    }
}
