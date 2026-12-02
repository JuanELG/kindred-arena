using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using NUnit.Framework;
using UnityEngine.Assemblies;

namespace Kindred.Tests.EditMode
{
    /// <summary>Guards the "no static singletons" rule: composition happens in <c>Bootstrap</c>.</summary>
    public sealed class StaticSingletonTests
    {
        [Test]
        public void RuntimeAssemblies_HaveNoStaticSingletons()
        {
            var singletons = CurrentAssemblies.GetLoadedAssemblies()
                .Where(assembly => IsRuntimeAssembly(assembly.GetName().Name))
                .SelectMany(assembly => assembly.GetTypes())
                .Where(HoldsStaticInstanceOfItself)
                .Select(type => type.FullName)
                .ToArray();

            Assert.That(singletons, Is.Empty);
        }

        private static bool IsRuntimeAssembly(string name) =>
            name.StartsWith("Kindred.") && !name.StartsWith("Kindred.Tests");

        // A static field or property of its own type is the shape of a singleton.
        private static bool HoldsStaticInstanceOfItself(Type type)
        {
            // The compiler caches lambdas in a static field of a generated class: not a singleton.
            if (type.IsDefined(typeof(CompilerGeneratedAttribute))) return false;
            // Enum members are static fields of the enum type: not a singleton either.
            if (type.IsEnum) return false;

            const BindingFlags flags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic
                | BindingFlags.DeclaredOnly;
            return type.GetFields(flags).Any(field => field.FieldType == type)
                || type.GetProperties(flags).Any(property => property.PropertyType == type);
        }
    }
}
