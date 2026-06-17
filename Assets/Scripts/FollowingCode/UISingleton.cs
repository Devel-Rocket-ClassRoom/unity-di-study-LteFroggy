using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VContainer;

public class UISingleton : MonoBehaviour {

	[Header("=== UI 상의 버튼 등록 ===")]
	[SerializeField] private Button _addButton;
	[SerializeField] private Button _sceneChangeButton;
	[SerializeField] private TMP_Text _infoText;

	[Header("=== 클릭 시에 바꿀 씬 이름 ===")] 
	[SerializeField] private string _targetSceneName;
	
	private GlobalCounterService _counterService;

	private void Start() {
		_infoText.text = $"{_counterService.Id} : {_counterService.Count}";
		
		_addButton.onClick.AddListener(OnAddButtonClicked);
		_sceneChangeButton.onClick.AddListener(OnSceneChangeButtonClicked);
	}

	[Inject]
	public void Construct(GlobalCounterService counterService) {
		_counterService = counterService;
	}
	
	public void OnAddButtonClicked() {
		_counterService.Add(1);
		_infoText.text = $"{_counterService.Id} : {_counterService.Count}";
	}
	
	public void OnSceneChangeButtonClicked() {
		SceneManager.LoadScene(_targetSceneName);
	}
}
