using Elsa;
using Elsa.ActivityResults;
using Elsa.Services;
using Elsa.Services.Models;
using Elsa.Workflows;
using ElsaServer.Services;

namespace ElsaServer.Activities
{
    public class CacheResultActivity : CodeActivity
    {
        private ICacheService? _cache;

        // constructor فارغ ضروري لـ Elsa
        public CacheResultActivity() { }

        // الحصول على الخدمة وقت التنفيذ
        protected override void Execute(Elsa.Workflows.ActivityExecutionContext context)
        {
            // الحقن من ServiceProvider
            _cache ??= context.GetService<ICacheService>();

            if (_cache == null)
                throw new InvalidOperationException("Cache service not available.");

            var key = $"workflow_{context.Id}";
            var value = DateTime.UtcNow.ToString("O");

            // نستخدم SetAsync مع GetAwaiter().GetResult() لأن Execute synchronous
            _cache.SetAsync(key, value, TimeSpan.FromSeconds(15)).GetAwaiter().GetResult();
        }
    }
}
