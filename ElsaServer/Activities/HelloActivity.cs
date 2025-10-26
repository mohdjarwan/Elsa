using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using Elsa.Workflows.Attributes;

namespace ElsaServer.Activities
{

    //[Activity("MyCompany", "Custome", "Print a message to the console")]
    public class HelloActivity : CodeActivity
    {
        public Input<string> Message { get; set; } = default!;
        public Output<string> Result { get; set; } = default!;
        protected override void Execute(ActivityExecutionContext context)
        {
            var message = Message.Get(context);
            Console.WriteLine(message);
            var messageWithPadding = "=====" + message + "=====";
            Result.Set(context, messageWithPadding);
        }
    }
}
