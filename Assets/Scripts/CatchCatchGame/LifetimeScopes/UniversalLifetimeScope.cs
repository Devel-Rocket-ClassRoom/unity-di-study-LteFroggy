using VContainer;
using VContainer.Unity;

public class UniversalLifetimeScope : LifetimeScope {
	protected override void Configure(IContainerBuilder builder) {
		builder.Register<HighScoreStore>(Lifetime.Singleton);
	}
}