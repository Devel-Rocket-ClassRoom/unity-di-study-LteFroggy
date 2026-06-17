using System.Collections;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace DIStudy.CoinClicker.Student
{
    public class MyCoinSpawner : MonoBehaviour
    {
        [SerializeField]
        private MyCoin _coinPrefab;

        [SerializeField]
        private Vector3 _areaCenter = new Vector3(0f, 1.5f, 0f);

        [SerializeField]
        private Vector3 _areaSize = new Vector3(8f, 3f, 2f);

        private IObjectResolver _resolver;
        private MyGameConfig _config;

        [Inject]
        public void Construct(IObjectResolver resolver, MyGameConfig config) { }

        private void Start()
        {
            if (_coinPrefab == null)
            {
                Debug.LogWarning("[CoinSpawner] Coin 프리팹이 연결되지 않았습니다.");
                return;
            }

            if (_resolver == null)
            {
                Debug.LogWarning("[CoinSpawner] 주입되지 않았습니다 — LifetimeScope 등록을 확인하세요.");
                return;
            }

            for (int i = 0; i < _config.CoinCount; i++)
                Spawn();
        }

        private void Spawn()
        {
            Vector3 position =
                _areaCenter
                + new Vector3(
                    Random.Range(-_areaSize.x, _areaSize.x) * 0.5f,
                    Random.Range(-_areaSize.y, _areaSize.y) * 0.5f,
                    Random.Range(-_areaSize.z, _areaSize.z) * 0.5f
                );

            MyCoin coin = _resolver.Instantiate(_coinPrefab, position, _coinPrefab.transform.rotation);
            coin.Collected += OnCoinCollected;
        }

        private void OnCoinCollected(MyCoin coin)
        {
            coin.Collected -= OnCoinCollected;
            StartCoroutine(RespawnAfterDelay());
        }

        private IEnumerator RespawnAfterDelay()
        {
            yield return new WaitForSeconds(_config.RespawnDelay);
            Spawn();
        }
    }
}
