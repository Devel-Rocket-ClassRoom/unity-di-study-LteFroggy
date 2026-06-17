using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

public class MoleSpawner : MonoBehaviour {
	[Header("=== 두더지 등장 가능한 포지션들 ===")]
	[SerializeField] private Transform[] _spawnPoints;
	
	private bool[] _isSpawned;
	
	private CancellationTokenSource _spawnCts;
	private MolePool _molePool;
	private GameConfig _config;
	private ScoreManager _scoreManager;
	private GameManager _gameManager;
	
	[Inject]
	public void Construct(MolePool molePool, GameConfig config, ScoreManager scoreManager, GameManager gameManager) {
		_molePool = molePool;
		_config = config;
		_scoreManager = scoreManager;
		_gameManager = gameManager;
	}

	private void OnDisable() {
		_gameManager.OnGameStart -= StartMoleSpawn;
		_gameManager.OnGameEnd -= ExpireCts;
	}

	// 일정 시간마다 두더지 등장시키기
	private void Start() {
		_gameManager.OnGameStart += StartMoleSpawn;
		_gameManager.OnGameEnd += ExpireCts;
		
		_isSpawned = new bool[_spawnPoints.Length];
	}
	
	private void StartMoleSpawn() {
		ExpireCts();
		_spawnCts = new CancellationTokenSource();
		SpawnMolesAsync(_spawnCts.Token).Forget();
	}
	
	private async UniTask SpawnMolesAsync(CancellationToken ct) {
		try {
			while (true) {
				await UniTask.Delay(TimeSpan.FromSeconds(_config.MoleSpawnDelay), cancellationToken : ct);
				
				do {
					// 랜덤한 스폰 포인트 하나 고른다.
					int selected = Random.Range(0, _spawnPoints.Length);
					
					// 이미 사용중이면, 안됨
					if (_isSpawned[selected]) { continue; }
					
					// 사용중이지 않은 스폰 포인트 골랐다면, 두더지 하나 잡아와서 초기화 후 소환
					Mole mole = _molePool.Get();
					mole.Initialize(selected, _spawnPoints[selected]);
					mole.Appear();
					
					// 사용중 처리하기
					_isSpawned[selected] = true;
					break;
					
				} while (true);
			}	
		} catch (OperationCanceledException) {
		}
	}
	
	// 두더지 되돌리기
	public void Release(Mole mole) {
		// 토큰 종료
		mole.ExpireCts();
		
		// 두더지가 잡고 있던 스폰 포인트 풀어준다
		_isSpawned[mole.SlotNum] = false;
		
		// 두더지 반환한다.
		_molePool.Release(mole);
	}
	
	// 두더지를 잡은 것.
	public void CatchCatch(Mole mole) {
		Release(mole);
		_scoreManager.AddScore(1);
	}
	
	public void ExpireCts() {
		_spawnCts?.Cancel();
		_spawnCts?.Dispose();
		_spawnCts = null;
	}

	private void OnDestroy() {
		ExpireCts();
	}
}