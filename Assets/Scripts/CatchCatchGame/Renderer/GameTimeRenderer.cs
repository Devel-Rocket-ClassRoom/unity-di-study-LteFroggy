using TMPro;
using UnityEngine;
using VContainer;

public class GameTimeRenderer : MonoBehaviour {
	private TMP_Text _timeText;
	private GameManager _gameManager;
	
	[Inject]
	public void Construct(GameManager gameManager) {
		_gameManager = gameManager;
	}

	private void Awake() {
		_timeText = GetComponent<TMP_Text>();
	}

	private void Start() {
		_gameManager.OnGameTimeChanged += UpdateTimeLeft;
		_timeText.text = $"남은 시간 : {_gameManager.GameTimeLeft}초";
	}

	private void OnDestroy() {
		_gameManager.OnGameTimeChanged -= UpdateTimeLeft;
	}

	private void UpdateTimeLeft(int time) {
		_timeText.text = $"남은 시간 : {time}초";
	}
}