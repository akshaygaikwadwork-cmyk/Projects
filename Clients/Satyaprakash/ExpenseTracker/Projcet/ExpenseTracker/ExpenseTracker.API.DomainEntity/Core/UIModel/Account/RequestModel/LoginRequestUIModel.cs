namespace ExpenseTracker.API.DomainEntity.Core.UIModel.Account.RequestModel
{
    public class LoginRequestUIModel
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime Login_At { get; set; }
        public DateTime Login_Out { get; set; }
    }
}
