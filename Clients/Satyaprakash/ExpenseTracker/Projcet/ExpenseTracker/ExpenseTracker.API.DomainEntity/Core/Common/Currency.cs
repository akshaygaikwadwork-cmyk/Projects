namespace ExpenseTracker.API.DomainEntity.Core.Common
{
    public class Currency
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Currency_Type { get; set; }
        public DateTime Updated_At { get; set; }
        public string Created_At { get; set; }
        public int Is_Active { get; set; }
    }
}
