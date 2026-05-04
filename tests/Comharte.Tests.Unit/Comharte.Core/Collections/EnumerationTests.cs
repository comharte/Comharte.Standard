using Comharte.Core.Collections;

namespace Comharte.Tests.Unit.Comharte.Core.Collections;

public class EnumerationTests
{
    private class Colour : Enumeration
    {
        public static readonly Colour Red = new(Guid.Parse("00000000-0000-0000-0000-000000000001"), "RED");
        public static readonly Colour Green = new(Guid.Parse("00000000-0000-0000-0000-000000000002"), "GREEN");
        public static readonly Colour Blue = new(Guid.Parse("00000000-0000-0000-0000-000000000003"), "BLUE");

        private Colour(Guid globalId, string key) : base(globalId, key) { }
    }

    [Fact]
    public void GetAll_ReturnsAllMembers()
    {
        var all = Enumeration.GetAll<Colour>();

        Assert.Equal(3, all.Count);
        Assert.Contains(Colour.Red, all);
        Assert.Contains(Colour.Green, all);
        Assert.Contains(Colour.Blue, all);
    }

    [Fact]
    public void SingleOrDefault_ReturnsMatch_WhenKeyExists()
    {
        var result = Enumeration.SingleOrDefault("RED", Colour.Blue);

        Assert.Equal(Colour.Red, result);
    }

    [Fact]
    public void SingleOrDefault_ReturnsDefault_WhenKeyNotFound()
    {
        var result = Enumeration.SingleOrDefault("YELLOW", Colour.Blue);

        Assert.Equal(Colour.Blue, result);
    }

    [Fact]
    public void SingleOrDefault_ReturnsDefault_WhenKeyIsNull()
    {
        var result = Enumeration.SingleOrDefault(null, Colour.Blue);

        Assert.Equal(Colour.Blue, result);
    }

    [Fact]
    public void SingleOrDefault_IsCaseInsensitive()
    {
        var result = Enumeration.SingleOrDefault("red", Colour.Blue);

        Assert.Equal(Colour.Red, result);
    }

    [Fact]
    public void Single_ReturnsMatch_WhenGuidExists()
    {
        var result = Enumeration.Single<Colour>(Colour.Green.GlobalId);

        Assert.Equal(Colour.Green, result);
    }

    [Fact]
    public void Single_Throws_WhenGuidNotFound()
    {
        Assert.Throws<InvalidOperationException>(() =>
            Enumeration.Single<Colour>(Guid.NewGuid()));
    }

    [Fact]
    public void ImplicitOperator_ToGuid_ReturnsGlobalId()
    {
        Guid guid = Colour.Red;

        Assert.Equal(Colour.Red.GlobalId, guid);
    }

    [Fact]
    public void ImplicitOperator_ToString_ReturnsKey()
    {
        string key = Colour.Red;

        Assert.Equal("RED", key);
    }

    [Fact]
    public void ToString_ReturnsKey()
    {
        Assert.Equal("GREEN", Colour.Green.ToString());
    }

    [Fact]
    public void Equals_ReturnsTrue_ForSameInstance()
    {
        Assert.Equal(Colour.Red, Colour.Red);
    }

    [Fact]
    public void Equals_ReturnsFalse_ForDifferentMembers()
    {
        Assert.NotEqual(Colour.Red, Colour.Blue);
    }

    [Fact]
    public void GetHashCode_IsSameForSameInstance()
    {
        Assert.Equal(Colour.Red.GetHashCode(), Colour.Red.GetHashCode());
    }

    [Fact]
    public void GetHashCode_DiffersForDifferentMembers()
    {
        Assert.NotEqual(Colour.Red.GetHashCode(), Colour.Blue.GetHashCode());
    }
}
