using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using ElsaServer.Models;

namespace ElsaServer.Activities
{
    public class ValidateOrderActivity : CodeActivity<bool>
    {
        public Input<Order> Order { get; set; } = default!;
        public Output<Order> Order2 { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            var order = context.Get(Order)!;

            Console.WriteLine("┌──────────────┐");
            Console.WriteLine("│Validate Order│");
            Console.WriteLine("└──────────────┘");

            Console.WriteLine($"Validating Order: {order.OrderId}");
            Console.WriteLine(order.CustomerName);
            Console.WriteLine(order.CustomerEmail);
            Console.WriteLine(order.TotalAmount);


            bool isValid = true;

            if (string.IsNullOrEmpty(order.CustomerName))
            {
                Console.WriteLine("Customer name is required.");
                isValid = false;
            }

            if (string.IsNullOrEmpty(order.CustomerEmail) || !order.CustomerEmail.Contains("@"))
            {
                Console.WriteLine("Invalid customer email format.");
                isValid = false;
            }

            if (order.Items == null || order.Items.Count == 0)
            {
                Console.WriteLine("Order must contain at least one item.");
                isValid = false;
            }

            if (order.TotalAmount <= 0)
            {
                Console.WriteLine("Total amount must be greater than zero.");
                isValid = false;
            }

            if (isValid)
            {
                Console.WriteLine("Order validation passed.");
                order.Status = OrderStatus.Validated;
            }
            else
            {
                Console.WriteLine("Order validation failed.");
                order.Status = OrderStatus.Failed;
            }

            context.SetResult(isValid);
            Order2.Set(context, order);

        }
    }
}
