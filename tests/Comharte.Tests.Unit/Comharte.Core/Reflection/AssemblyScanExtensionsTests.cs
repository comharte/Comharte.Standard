using Comharte.Core.Reflection;
using System.Reflection;

namespace Comharte.Tests.Unit.Comharte.Core.Reflection;

public class AssemblyScanExtensionsTests
{
    private interface ITestInterface { }
    private interface ITestGenericInterface<T> { }
    private abstract class AbstractTestClass : ITestInterface { }
    private class ConcreteTestClass : ITestInterface { }
    private class ConcreteGenericTestClass : ITestGenericInterface<string> { }
    private class UnrelatedClass { }

    private static readonly Assembly TestAssembly = typeof(AssemblyScanExtensionsTests).Assembly;

    [Fact]
    public void GetNonAbstractClassTypes_FromAssembly_ExcludesAbstractAndInterfaces()
    {
        var types = TestAssembly.GetNonAbstractClassTypes();

        Assert.DoesNotContain(typeof(AbstractTestClass), types);
        Assert.DoesNotContain(typeof(ITestInterface), types);
        Assert.Contains(typeof(ConcreteTestClass), types);
    }

    [Fact]
    public void GetNonAbstractClassTypes_FromAssemblies_ReturnsAcrossAll()
    {
        var assemblies = new[] { TestAssembly };
        var types = assemblies.GetNonAbstractClassTypes();

        Assert.Contains(typeof(ConcreteTestClass), types);
    }

    [Fact]
    public void ImplementsInterface_ReturnsTrue_WhenTypeImplementsInterface()
    {
        Assert.True(typeof(ConcreteTestClass).ImplementsInterface<ITestInterface>());
    }

    [Fact]
    public void ImplementsInterface_ReturnsFalse_WhenTypeDoesNotImplementInterface()
    {
        Assert.False(typeof(UnrelatedClass).ImplementsInterface<ITestInterface>());
    }

    [Fact]
    public void ImplementsInterface_Throws_WhenTypeIsNotInterface()
    {
        Assert.Throws<InternalServiceCriticalException>(() =>
            typeof(ConcreteTestClass).ImplementsInterface(typeof(ConcreteTestClass)));
    }

    [Fact]
    public void ImplementsGenericInterface_ReturnsTrue_WhenTypeImplementsOpenGeneric()
    {
        Assert.True(typeof(ConcreteGenericTestClass).ImplementsGenericInterface(typeof(ITestGenericInterface<>)));
    }

    [Fact]
    public void ImplementsGenericInterface_ReturnsFalse_WhenTypeDoesNotImplementOpenGeneric()
    {
        Assert.False(typeof(UnrelatedClass).ImplementsGenericInterface(typeof(ITestGenericInterface<>)));
    }

    [Fact]
    public void GetTypesWithInterfaceImplementation_ReturnsImplementors()
    {
        var assemblies = new[] { TestAssembly };
        var types = assemblies.GetTypesWithInterfaceImplementation<ITestInterface>();

        Assert.Contains(typeof(ConcreteTestClass), types);
        Assert.DoesNotContain(typeof(UnrelatedClass), types);
    }
}

public class ObjectPropertyAndFieldExtensionsTests
{
    private class TestType
    {
        public static string PublicStaticProperty => "prop-value";
        public static string PublicStaticField = "field-value";
#pragma warning disable CS0414
        private static string PrivateStaticField = "private-value";
#pragma warning restore CS0414
        public string InstanceProperty => "instance";
    }

    [Fact]
    public void TryGetStaticValue_ReturnsTrue_ForPublicStaticProperty()
    {
        var found = typeof(TestType).TryGetStaticValue(nameof(TestType.PublicStaticProperty), out var value);

        Assert.True(found);
        Assert.Equal("prop-value", value);
    }

    [Fact]
    public void TryGetStaticValue_ReturnsTrue_ForPublicStaticField()
    {
        var found = typeof(TestType).TryGetStaticValue(nameof(TestType.PublicStaticField), out var value);

        Assert.True(found);
        Assert.Equal("field-value", value);
    }

    [Fact]
    public void TryGetStaticValue_ReturnsTrue_ForPrivateStaticField()
    {
        var found = typeof(TestType).TryGetStaticValue("PrivateStaticField", out var value);

        Assert.True(found);
        Assert.Equal("private-value", value);
    }

    [Fact]
    public void TryGetStaticValue_ReturnsFalse_WhenMemberNotFound()
    {
        var found = typeof(TestType).TryGetStaticValue("NonExistent", out var value);

        Assert.False(found);
        Assert.Null(value);
    }

    [Fact]
    public void TryGetStaticValue_ReturnsFalse_ForInstanceProperty()
    {
        var found = typeof(TestType).TryGetStaticValue(nameof(TestType.InstanceProperty), out var value);

        Assert.False(found);
    }
}
