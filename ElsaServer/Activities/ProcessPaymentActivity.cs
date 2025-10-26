using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using ElsaServer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElsaServer.Activities
{
    public class ProcessPaymentActivity : CodeActivity<bool>
    {
        public Input<Order> Order { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            Console.WriteLine("┌───────────────┐");
            Console.WriteLine("│Process Payment│");
            Console.WriteLine("└───────────────┘");
            var order = context.Get(Order)!;
            Console.WriteLine($"Processing payment for Order: {order.OrderId}");
            Console.WriteLine($"   Amount: {order.TotalAmount:C}");
            Thread.Sleep(1000);

            //bool paymentSuccess = new Random().Next(100) < 95;
            bool paymentSuccess = true;

            if (paymentSuccess)
            {
                order.PaymentId = $"PAY-{Guid.NewGuid().ToString()[..8]}";
                order.Status = OrderStatus.PaymentProcessed;
                Console.WriteLine($"Payment successful - Payment ID: {order.PaymentId}");
            }
            else
            {
                order.Status = OrderStatus.Failed;
                Console.WriteLine("Payment failed");
            }

            context.SetResult(paymentSuccess);
        }
    }

}
