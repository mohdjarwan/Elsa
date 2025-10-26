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
    public class ReserveInventoryActivity : CodeActivity<bool>
    {
        public Input<Order> Order { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            Console.WriteLine("┌─────────────────┐");
            Console.WriteLine("│Reserve Inventory│");
            Console.WriteLine("└─────────────────┘");
            var order = Order.Get(context);

            Console.WriteLine($" Reserving inventory for Order: {order.OrderId}");

            bool allAvailable = true;

            foreach (var item in order.Items)
            {
                Console.WriteLine($"   - {item.ProductName} × {item.Quantity}");

                // Simulate inventory check
                Thread.Sleep(300);

                //if (new Random().Next(100) < 10)
                //{
                //    Console.WriteLine($"Not available: {item.ProductName}");
                //    allAvailable = false;
                //    break;
                //}
            }

            if (allAvailable)
            {
                order.Status = OrderStatus.InventoryReserved;
                Console.WriteLine(" All products reserved successfully");
            }
            else
            {
                order.Status = OrderStatus.Cancelled;
                Console.WriteLine(" Some products are not available");
            }

            context.SetResult(allAvailable);
        }
    }

}
