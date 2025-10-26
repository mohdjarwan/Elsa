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
    public class SendEmailNotificationActivity : CodeActivity
    {
        public Input<Order> Order { get; set; } = default!;
        public Input<string> Subject { get; set; } = default!;
        public Input<string> Message { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            Console.WriteLine("┌──────────────┐");
            Console.WriteLine("│  Send Email  │");
            Console.WriteLine("└──────────────┘");

            var order = Order.Get(context);
            var subject = Subject.Get(context);
            var message = Message.Get(context);

            Console.WriteLine($"Send Email To: {order.CustomerEmail}");
            Console.WriteLine($"   Subject: {subject}");
            Console.WriteLine($"   Message: {message}");

            // simulate send email
            Thread.Sleep(500);

            Console.WriteLine("Email sent successfully");
        }
    }

}
