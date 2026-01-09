namespace ExpenseTracker.API.DomainEntity.Core.UIModel.Expenses.RequestModel
{
    public class ExpensesTransaction
    {
        public int Id { get; set; }
        public int Currency_Id { get; set; }
        public int Category_Id { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public DateTime Updated_At { get; set; }
        public string Created_At { get; set; }
        public int Is_Active { get; set; }
    }
}
