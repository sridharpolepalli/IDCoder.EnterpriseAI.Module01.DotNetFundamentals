using OrderProcessing.Audit;

namespace OrderProcessing.Services;

[Audited("ProcessOrder")]
public sealed class AuditedOrderProcessor
{
    public static string Describe()
    {
        AuditedAttribute? attribute = typeof(AuditedOrderProcessor)
            .GetCustomAttributes(typeof(AuditedAttribute), inherit: false)
            .OfType<AuditedAttribute>()
            .SingleOrDefault();

        return attribute is null ? "Unaudited" : $"Audited:{attribute.Operation}";
    }
}
