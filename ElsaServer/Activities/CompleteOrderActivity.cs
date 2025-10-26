using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using ElsaServer.Models;

namespace ElsaServer.Activities
{
    // Activity 6: إكمال الطلب
    public class CompleteOrderActivity : CodeActivity
    {
        public Input<Order> Order { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            Console.WriteLine("┌──────────────┐");
            Console.WriteLine("│Complete Order│");
            Console.WriteLine("└──────────────┘");
            var order = Order.Get(context);

            order.Status = OrderStatus.Completed;

            Console.WriteLine($"   Order completed: {order.OrderId}");
            Console.WriteLine($"   Customer: {order.CustomerName}");
            Console.WriteLine($"   Total Amount: {order.TotalAmount:C}");
            Console.WriteLine($"   Payment ID: {order.PaymentId}");
            Console.WriteLine($"   Shipping ID: {order.ShippingId}");
        }
    }
}
