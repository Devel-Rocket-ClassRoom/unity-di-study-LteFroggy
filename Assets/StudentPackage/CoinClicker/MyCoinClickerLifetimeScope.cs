using DIStudy.CoinClicker.Student;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class MyCoinClickerLifetimeScope : LifetimeScope {
    [SerializeField] private MyGameConfig _gameConfig = new MyGameConfig();
    
    protected override void Configure(IContainerBuilder builder) {
        builder.RegisterInstance<MyGameConfig>(_gameConfig);
        
        builder.Register<IScoreService, MyScoreService>(Lifetime.Singleton);
        builder.Register<ISaveService, MyPlayerPrefsSaveService>(Lifetime.Singleton);
        
        builder.RegisterComponentInHierarchy<MyAudioManager>().As<IAudioService>();
        builder.RegisterComponentInHierarchy<MyCoinSpawner>();
        builder.RegisterComponentInHierarchy<MyGameHudController>();
        
        builder.RegisterEntryPoint<MyGameDirector>();
    }
}
