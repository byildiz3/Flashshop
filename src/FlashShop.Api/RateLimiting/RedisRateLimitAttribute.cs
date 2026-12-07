namespace FlashShop.Api.RateLimiting
{
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public sealed class RedisRateLimitAttribute(string policy,int limit,int windowSeconds) : Attribute
    {
        public string Policy { get; } = policy;
        public int Limit { get; } = limit;
        public int WindowSeconds { get; } = windowSeconds;
    }
}
