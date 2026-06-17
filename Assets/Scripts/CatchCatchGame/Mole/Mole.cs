using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

public class Mole : MonoBehaviour {
	
	private Transform _appearTransform;
	private MoleSpawner _moleSpawner;
	
	private CancellationTokenSource _moleCts;
	private GameConfig _config;
	
	// 사용하는 슬롯 번호
	public int SlotNum { get; private set; }
	
	[Inject]
	public void Construct(MoleSpawner moleSpawner, GameConfig config) {
		_moleSpawner = moleSpawner;
		_config = config;
	}
	
	public void Initialize(int slotNum, Transform appearTransform) {
		SlotNum = slotNum;
		_appearTransform = appearTransform;
	}
	
	public void Appear() {
		ExpireCts();
		_moleCts = new CancellationTokenSource();
		SpawnAsync(_appearTransform, _moleCts.Token).Forget();
	}
	
	private async UniTask SpawnAsync(Transform appearLocation, CancellationToken ct) {
		try {
			float elapsed = 0f;
		
			Vector3 initialLocation = appearLocation.position;
			initialLocation.y -= _config.MoleAppearYDiff;
			
			// 등장
			while (elapsed < _config.MoleAppearTime) {
				elapsed += Time.deltaTime;
				transform.position = Vector3.Lerp(initialLocation, appearLocation.position, elapsed / _config.MoleAppearTime);
			 
				await UniTask.Yield(cancellationToken : ct);
			}
			
			// 2초 대기
			await UniTask.Delay(TimeSpan.FromSeconds(_config.MoleAppearDuration), cancellationToken : ct);
			
			// 사라지기 
			elapsed = 0f;
			while  (elapsed < _config.MoleAppearTime) {
				elapsed += Time.deltaTime;
				transform.position = Vector3.Lerp(appearLocation.position, initialLocation, elapsed / _config.MoleAppearTime);
				
				await UniTask.Yield(cancellationToken : ct);
			}
			
			// 이때까지 클릭된 바 없다면, 셀프 반환처리
			_moleSpawner.Release(this);
		} catch (OperationCanceledException) {
		}
	}
	
	public void Hit() {
		// 애니메이션 중지
		ExpireCts();
		
		// 점수 증가 처리
		_moleSpawner.CatchCatch(this);
	}
	
	public void ExpireCts() {
		_moleCts?.Cancel();
		_moleCts?.Dispose();
		_moleCts = null;
	}
}