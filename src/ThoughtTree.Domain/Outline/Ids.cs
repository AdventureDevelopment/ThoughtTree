namespace ThoughtTree.Domain.Outline;

public readonly record struct ItemId(string Value)
{
    public override string ToString() => this.Value;
}

public readonly record struct EventId(string Value)
{
    public override string ToString() => this.Value;
}

public readonly record struct DeviceId(string Value)
{
    public override string ToString() => this.Value;
}

public readonly record struct ActionId(string Value)
{
    public override string ToString() => this.Value;
}
