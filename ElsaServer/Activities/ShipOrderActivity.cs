using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using ElsaServer.Models;

namespace ElsaServer.Activities
{
    public class ShipOrderActivity : CodeActivity
    {
        public Input<Order> Order { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            var order = Order.Get(context);

            Console.WriteLine("┌──────────────┐");
            Console.WriteLine("│  Ship Order  │");
            Console.WriteLine("└──────────────┘");
            Console.WriteLine($"Shipping order: {order.OrderId}");

            // Simulate the shipping process
            Thread.Sleep(1000);

            order.ShippingId = $"SHIP-{Guid.NewGuid().ToString()[..8]}";
            order.Status = OrderStatus.Shipped;

            Console.WriteLine($"Shipping completed - Tracking number: {order.ShippingId}");

        }
    }


}
