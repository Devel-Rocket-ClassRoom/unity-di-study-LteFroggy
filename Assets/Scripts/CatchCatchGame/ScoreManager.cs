using System;
using TMPro;
using UnityEngine;
using VContainer;

public class ScoreManager : MonoBehaviour{
	[Header("=== 점수 필드 ===")]
	[SerializeField] private TMP_Text _scoreNow;
	[SerializeField] private TMP_Text _scoreMax;
	
	private event Action<int> OnScoreChanged;
	
	private GameManager _gameManager;
	private HighScoreStore _highScoreStore;
	
	private int _score;
	private int _highScore;
	
	[Inject]
	public void Construct(GameManager gameManager, HighScoreStore highScoreStore) {
		_gameManager = gameManager;
		_highScoreStore = highScoreStore;
	}

	private void Start() {
		_gameManager.OnGameStart += ResetScore;
		_gameManager.OnGameEnd += RenewHighScore;
		
		OnScoreChanged += SetScoreText;
		
		SetScoreText(_score);
	}

	private void OnDisable() {
		_gameManager.OnGameStart -= ResetScore;
		_gameManager.OnGameEnd -= RenewHighScore;
		
		OnScoreChanged -= SetScoreText;
	}

	private void ResetScore() {
		_score = 0;
	}
	
	private void RenewHighScore() {
		_highScoreStore.Renew(_score);
	}
	
	private void SetScoreText(int score) {
		_scoreNow.text = $"점수 : {score}점";
	}
	
	public void AddScore(int score) {
		_score += score;
		OnScoreChanged?.Invoke(_score);
	}
}