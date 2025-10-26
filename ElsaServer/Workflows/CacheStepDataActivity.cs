using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using ElsaServer.Services;
using System.Text.Json;

namespace ElsaServer.Activities
{
    public class CacheStepDataActivity : CodeActivity
    {
        private ICacheService? _cache;
        public CacheStepDataActivity() { }
        public Input<string> CorrelationId { get; set; } = default!;
        public Input<object> QueryData { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            _cache ??= context.GetService<ICacheService>();

            if (_cache == null)
                throw new InvalidOperationException("Cache service not initialized.");

            var correlationId = CorrelationId.Get(context)!;
            var query = QueryData.Get(context)!;

            var data = new
            {
                StartedAt = DateTime.UtcNow,
                Query = query
            };

            var json = JsonSerializer.Serialize(data);

            _cache.SetAsync($"workflow:{correlationId}:step1", json, TimeSpan.FromMinutes(30))
                .GetAwaiter().GetResult();
        }
    }
}