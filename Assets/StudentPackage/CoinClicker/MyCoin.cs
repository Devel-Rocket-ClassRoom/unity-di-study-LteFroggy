using System;
using UnityEngine;
using VContainer;

namespace DIStudy.CoinClicker.Student
{
    public class MyCoin : MonoBehaviour
    {
        [SerializeField]
        private AudioClip _collectClip;

        private IScoreService _score;
        private IAudioService _audio;
        private MyGameConfig _config;
        private bool _collected;

        public event Action<MyCoin> Collected;

        [Inject]
        public void Construct(IScoreService score, IAudioService audio, MyGameConfig config) {
            _score = score;
            _audio = audio;
            _config = config;
        }

        public void Collect()
        {
            if (_collected)
                return;

            if (_score == null)
            {
                Debug.LogWarning("[Coin] 주입되지 않았습니다 — IObjectResolver.Instantiate로 생성했는지 확인하세요.");
                return;
            }

            _collected = true;
            _score.Add(_config.CoinValue);
            _audio.PlaySoundEffect(_collectClip);
            Collected?.Invoke(this);
            Destroy(gameObject);
        }
    }
}
