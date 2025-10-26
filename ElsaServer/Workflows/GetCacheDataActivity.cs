using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using ElsaServer.Services;
using System.Text.Json;

namespace ElsaServer.Activities
{
    /// <summary>
    /// Reads previously cached step data from Redis for a given correlation ID.
    /// </summary>
    public class GetCacheDataActivity : CodeActivity
    {
        private ICacheService? _cache;

         public GetCacheDataActivity() { }

        public Input<string> CorrelationId { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
             _cache ??= context.GetService<ICacheService>();

            if (_cache == null)
                throw new InvalidOperationException("Cache service not initialized.");

            var correlationId = CorrelationId.Get(context)!;

             var json = _cache.GetAsync($"workflow:{correlationId}:step1")
                .GetAwaiter().GetResult();

            Console.WriteLine(json);
             
        }
    }
}
