namespace DependencyLifetime;

public class TransiantOperation : IOperation
{
    public Guid OperationID { get; } = Guid.NewGuid();
}

public class ScopedOperation : IOperation
{
    public Guid OperationID { get; } = Guid.NewGuid();
}

public class SingleTonOperation : IOperation
{
    public Guid OperationID { get; } = Guid.NewGuid();
}
