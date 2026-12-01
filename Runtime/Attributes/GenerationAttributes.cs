// GenerationAttributes.cs
using System;
using JetBrains.Annotations;

namespace AceLand.Injection
{
    // DI-created types are instantiated by the container via reflection, never with
    // a fixed constructor signature. Decorating these marker attributes with
    // [MeansImplicitUse] tells ReSharper/Rider that any annotated type (and its
    // members) is used implicitly, suppressing the "Class is never instantiated" /
    // "Class cannot be instantiated" inspections on services with private constructors.

    /// <summary>Generate an injector plan even when the type has no [Inject] members
    /// (e.g. plain constructor injection). Also marks the type as DI-instantiated.</summary>
    [MeansImplicitUse(ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature,
                      ImplicitUseTargetFlags.WithMembers)]
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    public sealed class InjectableAttribute : Attribute { }

    /// <summary>Marks a type as a DI-provided service. Pure documentation/analysis marker:
    /// it does not change code generation, but tells the IDE the type is instantiated by
    /// the container so private-constructor services do not raise instantiation warnings.</summary>
    [MeansImplicitUse(ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature,
                      ImplicitUseTargetFlags.WithMembers)]
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    public sealed class ServiceAttribute : Attribute { }

    /// <summary>Skip code generation for this type (always use reflection).</summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
    public sealed class NoInjectorAttribute : Attribute { }

    /// <summary>[assembly: GenerateInjectorFor(typeof(SomeTypeInThisAssembly))]</summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public sealed class GenerateInjectorForAttribute : Attribute
    {
        public Type Type { get; }
        public GenerateInjectorForAttribute(Type type) => Type = type;
    }
}
