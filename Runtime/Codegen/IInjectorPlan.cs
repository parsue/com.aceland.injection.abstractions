using System;

namespace AceLand.Injection
{
    public enum DependencyKind { Constructor, Field, Property, MethodParameter, Component }

    public readonly struct InjectDependency
    {
        public readonly Type ContractType;
        public readonly object Id;
        public readonly bool Optional;
        public readonly DependencyKind Kind;
        public readonly string MemberName;
        public readonly ComponentSource ComponentSource;

        /// <summary>For component sources: include inactive objects in the search (mirrors the attribute setting).</summary>
        public readonly bool IncludeInactive;

        /// <summary>For [Parent]/[Child]: include the member's own GameObject in the search.</summary>
        public readonly bool IncludeSelf;

        public InjectDependency(Type contractType, DependencyKind kind, string memberName,
                                bool optional = false, object id = null,
                                ComponentSource componentSource = ComponentSource.Self,
                                bool includeInactive = true, bool includeSelf = false)
        {
            ContractType = contractType; Kind = kind; MemberName = memberName;
            Optional = optional; Id = id; ComponentSource = componentSource;
            IncludeInactive = includeInactive; IncludeSelf = includeSelf;
        }
    }

    /// <summary>Compiled injection plan produced by AceLand.Injection.SourceGenerator.</summary>
    public interface IInjectorPlan
    {
        Type TargetType { get; }
        bool CanCreateInstance { get; }
        bool HasMultipleConstructors { get; }
        InjectDependency[] Dependencies { get; }

        object CreateInstance(IResolver resolver, object[] extraArgs);
        void Inject(object instance, IResolver resolver);
    }
}