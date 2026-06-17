using UnityEngine;
using VContainer.Unity;

public class GreetingEntryPoint : IStartable, ITickable {

	private readonly GreetingService _greeting;
	private int _tick = 0;
	
	public GreetingEntryPoint(GreetingService greeting) {
		_greeting = greeting;
	}
	
	public void Start() {
		_greeting.Greet();
	}

	public void Tick() {
		_tick++;
		Debug.Log($"Tick {_tick % 60}");
	}
}