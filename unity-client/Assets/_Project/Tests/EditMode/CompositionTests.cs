using System;
using System.Collections.Generic;
using Kindred.App;
using Kindred.Core;
using NUnit.Framework;
using UnityEngine;

namespace Kindred.Tests.EditMode
{
    public sealed class CompositionTests
    {
        [Test]
        public void Dispose_ReleasesServicesInReverseOrderOnce()
        {
            var released = new List<string>();
            var scope = new ServiceScope();
            scope.Own(new Probe(() => released.Add("first")));
            scope.Own(new Probe(() => released.Add("second")));

            scope.Dispose();
            scope.Dispose();

            Assert.That(released, Is.EqualTo(new[] { "second", "first" }));
        }

        [Test]
        public void Own_AfterDispose_Throws()
        {
            var scope = new ServiceScope();
            scope.Dispose();

            Assert.Throws<ObjectDisposedException>(() => scope.Own(new Probe(() => { })));
        }

        [Test]
        public void Bootstrap_ComposesOnceAndReleasesOnTeardown()
        {
            var gameObject = new GameObject(nameof(Bootstrap));
            try
            {
                var bootstrap = gameObject.AddComponent<Bootstrap>();
                bootstrap.Compose();
                var services = bootstrap.Services;

                bootstrap.Compose();
                var composedTwice = bootstrap.Services;
                bootstrap.Teardown();

                Assert.That(composedTwice, Is.SameAs(services));
                Assert.That(services.IsDisposed, Is.True);
                Assert.That(bootstrap.IsComposed, Is.False);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(gameObject);
            }
        }

        private sealed class Probe : IDisposable
        {
            private readonly Action _onDispose;

            public Probe(Action onDispose) => _onDispose = onDispose;

            public void Dispose() => _onDispose();
        }
    }
}
