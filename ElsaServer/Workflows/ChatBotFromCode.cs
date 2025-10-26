using Elsa.Http;
using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Runtime;
using System.Text.Json;

namespace ElsaServer.Workflows;

public class ChatBotFromCode : WorkflowBase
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
                    Path = new("/first"),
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
                        {
                            return cidValue.ToString()!;
                        }
                        
                        return Guid.NewGuid().ToString();
                    })
                },

                new WriteLine(context =>
                    $"[First Request] Correlation ID: {correlationId.Get(context)}"
                ),

                new WriteHttpResponse
                {
                    Content = new(context => new
                    {
                        message = "First request received successfully",
                        correlationId = correlationId.Get(context),
                        nextEndpoint = "/second?cid=" + correlationId.Get(context),
                        instructions = "Send second request with same cid in query string"
                    }),
                    StatusCode = new(System.Net.HttpStatusCode.OK)
                },
                
                new Correlate
                {   
                    CorrelationId = new(correlationId),
                    //Value = new(correlationId)
                },
                
                // ========== الـ Endpoint الثاني ==========
                new HttpEndpoint
                {
                    Path = new("/second"),
                    SupportedMethods = new(new[] { HttpMethods.Post }),
                    CanStartWorkflow = false, // ⚠️ مهم: لا يبدأ workflow جديد
                    QueryStringData = new(queryStringsVariable2)
                },
                
                // التحقق من الـ Correlation ID
                new SetVariable
                {
                    Variable = correlationId,
                    Value = new(context =>
                    {
                        var queryStrings = queryStringsVariable2.Get(context)!;
                        
                        // قراءة الـ cid من الـ query string
                        if (queryStrings.TryGetValue("cid", out var cidValue))
                        {
                            return cidValue.ToString()!;
                        }

                        return correlationId.Get(context) ?? "unknown";
                    })
                },

                new WriteLine(context =>
                    $"[Second Request] Correlation ID: {correlationId.Get(context)}"
                ),

                new WriteHttpResponse
                {
                    Content = new(context => new
                    {
                        message = "✅ Workflow completed successfully!",
                        correlationId = correlationId.Get(context),
                        status = "finished"
                    }),
                    StatusCode = new(System.Net.HttpStatusCode.OK)
                },

                new WriteLine(context =>
                    $"✅✅✅ Workflow Completed! CID: {correlationId.Get(context)}"
                )
            }
        };
    }
}