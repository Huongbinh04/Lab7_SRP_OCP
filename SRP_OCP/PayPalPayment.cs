using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRP_OCP
{
    public class PayPalPayment:IPaymentProcessor
    {
        public string PaymentMethod => "PayPal";
        public void processPayment(decimal amount)
        {
            // Process the payment using PayPal API
            Console.WriteLine($"Processing {amount} payment through PayPal.");
        }
    }
}
