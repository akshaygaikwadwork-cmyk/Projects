namespace ExpenseTracker.API.DomainEntity.Core.UIModel.Expenses.RequestModel
{
    public class CategoryRequestUIModel
    {
        public int Id { get; set; }
        public int Currency_Id { get; set; }
        public string Title { get; set; }
        public string Category_Image { get; set; }
        public DateTime Updated_At { get; set; }
        public string Created_At { get; set; }
        public int Is_Active { get; set; }

    }
}
