using System;
using TMPro;
using UnityEngine;
using VContainer;

public class HighScoreRenderer : MonoBehaviour {
	private TMP_Text _highScoreText;
	
	private HighScoreStore _highScoreStore;

	private void Awake() {
		_highScoreText = GetComponent<TMP_Text>();
	}
	
	[Inject]
	public void Construct(HighScoreStore highScoreStore) {
		_highScoreStore = highScoreStore;
	}
	
	private void SetMaxScoreText(int score) {
		_highScoreText.text = $"최고 : {score.ToString()}점";
	}

	private void Start() {
		SetMaxScoreText(_highScoreStore.HighScore);
	}
}