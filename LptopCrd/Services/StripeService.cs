namespace LptopCrd.Services
{
    public class StripeService : IPaymentService
    {
        public string pay(decimal amount)
        {
            return $"paid  {amount} using stripe";
        }
    }
}
