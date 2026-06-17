using UnityEngine;
using VContainer;
using VContainer.Unity;

public class CatchCatchLifetimeScope : LifetimeScope {
	[SerializeField] private GameConfig _config; 
	
	protected override void Configure(IContainerBuilder builder) {
		builder.RegisterInstance<GameConfig>(_config);
		builder.RegisterComponentInHierarchy<GameManager>();
		builder.RegisterComponentInHierarchy<ScoreManager>();
		
		builder.RegisterComponentInHierarchy<MolePool>();
		builder.RegisterComponentInHierarchy<MoleSpawner>();
		
		builder.RegisterComponentInHierarchy<GameTimeRenderer>();
		builder.RegisterComponentInHierarchy<HighScoreRenderer>();
		builder.RegisterComponentInHierarchy<RestartButton>();
	}
}