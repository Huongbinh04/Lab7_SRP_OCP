using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class PaymentGateway
    {
        private readonly IPaymentProcessor _paymentProcessor;
        public PaymentGateway(IPaymentProcessor paymentProcessor)
        {
            _paymentProcessor = paymentProcessor;
        }
        public void MakePayment(decimal amount)
        {
            _paymentProcessor.processPayment(amount);
            // Process the payment using the provided payment processor implementation
        }
    }
}
