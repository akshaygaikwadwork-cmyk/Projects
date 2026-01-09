namespace ExpenseTracker.API.DomainEntity.Common
{
    public class ErrorModel
    {
        public int Id { get; set; }
        public int Error_Code { get; set; }
        public string Error_Message { get; set; }
        public DateTime Created_At { get; set; }
    }
}
