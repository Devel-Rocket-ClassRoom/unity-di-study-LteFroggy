using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

public class RestartButton : MonoBehaviour {
	private Button _restartButton;
	
	private GameManager _gameManager;
	
	[Inject]
	public void Construct(GameManager gameManager) {
		_gameManager = gameManager;
	}

	private void Awake() {
		_restartButton = GetComponent<Button>();
	}

	private void Start() {
		_restartButton.onClick.AddListener(LoadThisSceneAgain);
	}

	private void OnDestroy() {
		_restartButton.onClick.RemoveAllListeners();
	}

	private void LoadThisSceneAgain() {
		_gameManager.GameEndInvoke();
		SceneManager.LoadScene(SceneManager.GetActiveScene().name);
	}
}