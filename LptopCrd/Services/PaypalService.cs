namespace LptopCrd.Services
{
    public class PaypalService : IPaymentService
    {
        public string pay(decimal amount)
        {
            return $" paid {amount} using stripe";
        }
    }
}
