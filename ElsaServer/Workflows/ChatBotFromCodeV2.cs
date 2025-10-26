using Elsa.Http;
using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Runtime;
using ElsaServer.Activities;
using ElsaServer.Services;
using MassTransit.SagaStateMachine;
using System.Text.Json;

namespace ElsaServer.Workflows;

public class ChatBotFromCodeV2 : WorkflowBase
{
    protected override void Build(IWorkflowBuilder builder)
    {
        var correlationId = builder.WithVariable<string>("CorrelationId");
        var queryStringsVariable1 = builder.WithVariable<IDictionary<string, object>>();
        var queryStringsVariable2 = builder.WithVariable<IDictionary<string, object>>();

        builder.Root = new Sequence
        {
            Activities =
            {
                new HttpEndpoint
                {
                    Path = new("/first1"),
                    SupportedMethods = new(new[] { HttpMethods.Post }),
                    CanStartWorkflow = true,
                    QueryStringData = new(queryStringsVariable1),
                },

                new SetVariable
                {
                    Variable = correlationId,
                    Value = new(context =>
                    {
                        var queryStrings = queryStringsVariable1.Get(context)!;

                        if (queryStrings.TryGetValue("cid", out var cidValue) && !string.IsNullOrEmpty(cidValue?.ToString()))
                            return cidValue.ToString()!;

                        return Guid.NewGuid().ToString();
                    })
                },

                 new CacheStepDataActivity
                 {
                     
                        CorrelationId = new(correlationId),
                        QueryData = new(queryStringsVariable1),
                 },

                new WriteHttpResponse
                {
                    Content = new(context => new
                    {
                        message = "First request received successfully",
                        correlationId = correlationId.Get(context),
                        nextEndpoint = "/second?cid=" + correlationId.Get(context),
                        instructions = "Send second request with same cid"
                    }),
                    StatusCode = new(System.Net.HttpStatusCode.OK)
                },

                new Correlate { CorrelationId = new(correlationId),
                },

                new HttpEndpoint
                {
                    Path = new("/second2"),
                    SupportedMethods = new(new[] { HttpMethods.Post }),
                    CanStartWorkflow = false,
                    QueryStringData = new(queryStringsVariable2)

                },

                new GetCacheDataActivity
                {
                        CorrelationId = new(context => correlationId.Get(context)!)
                },

                new WriteHttpResponse
                {
                    Content = new(context => new
                    {
                        message = "✅ Workflow completed successfully!",
                        correlationId = correlationId.Get(context),
                        status = "finished"
                    }),
                    StatusCode = new(System.Net.HttpStatusCode.OK)
                }
            }
        };
    }
}
