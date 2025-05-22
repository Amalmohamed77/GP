using Microsoft.Extensions.DependencyInjection;

namespace HealthSync.Core.extentions;

public class Lazier<T> : Lazy<T> where T : class
{
    public Lazier(IServiceProvider provider)
        : base(() => provider.GetRequiredService<T>())
    {
    }
}