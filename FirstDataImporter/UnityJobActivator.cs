using Hangfire;
using Unity;
using Microsoft.Practices.Unity;
using System;
using Unity.Lifetime;

namespace FirstDataImporter
{
    public class MyUnityJobActivator : JobActivator
    {
        private readonly IUnityContainer _hangfireContainer;

        public MyUnityJobActivator(IUnityContainer hangfireContainer)
        {
            this._hangfireContainer = hangfireContainer;
            this._hangfireContainer.RegisterType<IJobs, MyJobActivator>(new PerResolveLifetimeManager());
        }
        public override object ActivateJob(Type type)
        {
            return _hangfireContainer.Resolve(type);
        }
    }
}