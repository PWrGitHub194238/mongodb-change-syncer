namespace MongoDbChangeSyncer.Common.Types;

public readonly struct Optional<T>
    where T : class
{
    private readonly T? value;

    private Optional(T? value)
    {
        this.value = value;
    }

    public static Optional<T> None => new(null);

    public bool IsSome => this.value is not null;

    public bool IsNone => this.value is null;

    public T Value => this.value ?? throw new InvalidOperationException("Optional has no value.");

    public static implicit operator Optional<T>(T? value) => value is not null ? Some(value) : None;

    public static Optional<T> Some(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Optional<T>(value);
    }
}
