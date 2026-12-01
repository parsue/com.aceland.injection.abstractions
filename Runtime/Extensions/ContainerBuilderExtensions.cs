using System;
using JetBrains.Annotations;

namespace AceLand.Injection
{
    public static class ContainerBuilderExtensions
    {
        // The implementation type parameters below carry [MeansImplicitUse]: any type passed as the
        // concrete implementation is created by the container via reflection, so IDE inspections
        // (e.g. ReSharper/Rider "Class is never instantiated") should treat it — and its members —
        // as implicitly used. This spares users from annotating every DI-registered service.
        private const ImplicitUseKindFlags DiKind =
            ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature;

        public static IRegistrationBuilder Register<[MeansImplicitUse(DiKind, ImplicitUseTargetFlags.WithMembers)] TImpl>(
            this IContainerBuilder b, Lifetime lifetime)
            => b.Register(typeof(TImpl), lifetime).AsSelf();

        public static IRegistrationBuilder Register<TContract,
            [MeansImplicitUse(DiKind, ImplicitUseTargetFlags.WithMembers)] TImpl>(
            this IContainerBuilder b, Lifetime lifetime)
            where TImpl : TContract
            => b.Register(typeof(TImpl), lifetime).As(typeof(TContract));

        public static IRegistrationBuilder RegisterInstance<T>(this IContainerBuilder b, T instance,
                                                               bool ownsInstance = false)
            => b.RegisterInstance(typeof(T), instance, ownsInstance);

        public static IRegistrationBuilder RegisterFactory<T>(this IContainerBuilder b,
                                                              Func<IResolver, T> factory, Lifetime lifetime)
            => b.RegisterFactory(typeof(T), r => factory(r), lifetime);

        public static IRegistrationBuilder AddEntryPoint<[MeansImplicitUse(DiKind, ImplicitUseTargetFlags.WithMembers)] T>(
            this IContainerBuilder b)
        {
            b.AddEntryPoint(typeof(T));
            return b.Register(typeof(T), Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
        }

        /// <summary>Register only if nothing else already provides the contract — the polite way for packages.</summary>
        public static IRegistrationBuilder RegisterIfMissing<TContract,
            [MeansImplicitUse(DiKind, ImplicitUseTargetFlags.WithMembers)] TImpl>(
            this IContainerBuilder b, Lifetime lifetime)
            where TImpl : TContract
            => b.Contains(typeof(TContract)) ? null : b.Register(typeof(TImpl), lifetime).As(typeof(TContract));

        public static IRegistrationBuilder RegisterIfMissing<[MeansImplicitUse(DiKind, ImplicitUseTargetFlags.WithMembers)] T>(
            this IContainerBuilder b, Lifetime lifetime)
            => b.Contains(typeof(T)) ? null : b.Register(typeof(T), lifetime).AsSelf();

        // null-safe chaining (so RegisterIfMissing(...).As<X>() is legal)
        public static IRegistrationBuilder As<T>(this IRegistrationBuilder r) => r?.As(typeof(T));
        public static IRegistrationBuilder WithParameter<T>(this IRegistrationBuilder r, T value)
            => r?.WithParameter(typeof(T), value);
    }
}
