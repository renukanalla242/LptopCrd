using LptopCrd.Services;
using Microsoft.AspNetCore.Mvc;

namespace LptopCrd.Controllers
{
    public class DonationController : Controller
   {
        private readonly IPaymentService _paymentService;
        public DonationController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        public IActionResult Index()
        {

            _paymentService.pay(1000);
            return View();
        }
    }
}
