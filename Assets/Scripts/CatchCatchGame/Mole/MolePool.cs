using System;
using UnityEngine;
using UnityEngine.Pool;
using VContainer;
using VContainer.Unity;

public class MolePool : MonoBehaviour {
	[Header("=== 뜌땨지 Prefab ===")]
	[SerializeField] private Mole _molePrefab;
	
	private IObjectResolver _resolver;
	private ObjectPool<Mole> _molePool;
	
	[Inject]
	public void Construct(IObjectResolver resolver) {
		_resolver = resolver;
	}

	private void Start() {
		_molePool = new ObjectPool<Mole>(
			CreateFunc,
			ActionOnGet,
			ActionOnRelease,
			ActionOnDestroy
		);
	}
	
	public Mole Get() { return _molePool.Get(); }
	public void Release(Mole mole) { _molePool.Release(mole); }
	
	private Mole CreateFunc() {
		Mole mole = _resolver.Instantiate(_molePrefab);
		return mole;
	}
	
	private void ActionOnGet(Mole obj) {
		obj.gameObject.SetActive(true);
	}
	
	private void ActionOnRelease(Mole obj) {
		obj.gameObject.SetActive(false);
	}

	private void ActionOnDestroy(Mole obj) { }
}