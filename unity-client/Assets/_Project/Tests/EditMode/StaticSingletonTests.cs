using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;

namespace Kindred.Tests.EditMode
{
    public sealed class StaticSingletonTests
    {
        private static readonly string[] RuntimeAssemblies =
        {
            "Kindred.Core", "Kindred.Api", "Kindred.Data", "Kindred.Features", "Kindred.App"
        };

        [Test]
        public void RuntimeAssemblies_HaveNoStaticSingletons()
        {
            var types = RuntimeAssemblies.SelectMany(name => Assembly.Load(name).GetTypes());

            var singletons = types.Where(IsStaticSingleton).Select(type => type.FullName).ToArray();

            Assert.That(singletons, Is.Empty);
        }

        [TestCase(typeof(FieldSingleton))]
        [TestCase(typeof(PropertySingleton))]
        public void Detector_FlagsStaticSingletons(Type type)
        {
            Assert.That(IsStaticSingleton(type), Is.True);
        }

        private static bool IsStaticSingleton(Type type)
        {
            // Compiler generated lambda caches hold themselves in a static field.
            if (!type.IsClass || type.IsDefined(typeof(CompilerGeneratedAttribute))) return false;

            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public
                | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            IEnumerable<Type> memberTypes = type.GetFields(flags).Select(field => field.FieldType)
                .Concat(type.GetProperties(flags).Select(property => property.PropertyType));

            return memberTypes.Any(member => member != typeof(object) && member.IsAssignableFrom(type));
        }

        private sealed class FieldSingleton
        {
            public static readonly FieldSingleton Instance = new FieldSingleton();
        }

        private sealed class PropertySingleton
        {
            public static PropertySingleton Instance { get; } = new PropertySingleton();
        }
    }
}
