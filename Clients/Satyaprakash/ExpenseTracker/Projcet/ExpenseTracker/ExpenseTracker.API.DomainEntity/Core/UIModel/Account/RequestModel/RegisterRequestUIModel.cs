namespace ExpenseTracker.API.DomainEntity.Core.UIModel.Account.RequestModel
{
    public class RegisterRequestUIModel
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public DateTime Updated_At { get; set; }
        public DateTime Created_At { get; set; }
        public int Is_Active {  get; set; }
    }
}
