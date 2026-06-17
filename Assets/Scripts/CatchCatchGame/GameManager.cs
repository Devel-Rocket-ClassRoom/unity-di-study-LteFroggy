using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameManager : MonoBehaviour {
	
	private CancellationTokenSource _gameCts;
	
	public event Action<int> OnGameTimeChanged;
	public event Action OnGameStart;
	public event Action OnGameEnd;
	
	private int _gameTimeLeft;
	public int GameTimeLeft {
		get => _gameTimeLeft;
		private set {
			_gameTimeLeft = value;
			OnGameTimeChanged?.Invoke(value);
		}
	}

	// 시작을 1프레임 뒤로 미뤄서 OnGameStart이벤트를 다른 객체들이 구독할 수 있게 함.
	private void Start() {
		StartAsync().Forget();
	}
	
	private async UniTask StartAsync() {
		await UniTask.Yield();
		StartGame();
	}
	
	private void StartGame() {
		OnGameStart?.Invoke();
		
		GameTimeLeft = 60;
		
		_gameCts?.Cancel();
		_gameCts?.Dispose();
		_gameCts = new CancellationTokenSource();
		
		StartGameAsync(_gameCts.Token).Forget();
	}

	private async UniTask StartGameAsync(CancellationToken ct) {
		try {
			while (GameTimeLeft > 0) {
				await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken : ct);
			
				GameTimeLeft--;
			}
		} catch (OperationCanceledException) {
			
		} finally {
			GameEndInvoke(); 
		}
	}
	
	public void GameEndInvoke() {
		OnGameEnd?.Invoke();
	}
	
	private void OnDestroy() {
		_gameCts?.Cancel();
		_gameCts?.Dispose();
	}
}
