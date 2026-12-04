using System;

namespace LptopCrd.Services
{
    public interface IPaymentService
    {
        string pay(decimal amount);
    }
}
