namespace ThoughtTree.Client.App;

/// <summary>The replaceable source of new ids, faked in tests (ADR-034).</summary>
public interface IIdGenerator
{
    public Guid NewId();
}
