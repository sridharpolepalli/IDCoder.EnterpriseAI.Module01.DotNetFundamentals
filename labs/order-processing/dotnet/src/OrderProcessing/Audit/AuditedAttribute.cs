namespace OrderProcessing.Audit;

[AttributeUsage(AttributeTargets.Class)]
public sealed class AuditedAttribute : Attribute
{
    public AuditedAttribute(string operation)
    {
        Operation = operation;
    }

    public string Operation { get; }
}
