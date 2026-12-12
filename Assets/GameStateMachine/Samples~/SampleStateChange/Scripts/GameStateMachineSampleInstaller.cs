using Core.GameStateMachine.Scripts;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Core.GameStateMachine.Samples
{
    public class GameStateMachineSampleInstaller : LifetimeScope
    {
        [SerializeField] private TestUI _testUI;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<StateMachine>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.RegisterInstance(_testUI).As<TestUI>();
            
            builder.Register<MainState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<TestState>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<TestStatePayload>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        }
    }
}