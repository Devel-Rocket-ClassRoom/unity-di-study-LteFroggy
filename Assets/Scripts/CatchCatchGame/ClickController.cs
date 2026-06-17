using UnityEngine;
using UnityEngine.InputSystem;

public class ClickController : MonoBehaviour {
	private InputSystem_Actions _actions;
	
	private Camera _mainCamera;

	private void Awake() {
		_mainCamera = Camera.main;
		_actions = new InputSystem_Actions();
	}

	private void OnEnable() {
		_actions.UI.Click.performed += OnClick;
		_actions.UI.Enable();
	}

	private void OnDisable() {
		_actions.UI.Click.performed -= OnClick;
		_actions.UI.Disable();
	}

	private void OnDestroy() {
		_actions.Dispose();
	}

	private void OnClick(InputAction.CallbackContext context) {
		Vector2 screenPos = _actions.UI.Point.ReadValue<Vector2>();
		
		// 클릭한 자리에서 Ray 쏘기
		Ray ray = _mainCamera.ScreenPointToRay(screenPos);
		
		if (Physics.Raycast(ray, out RaycastHit hit, 100, LayerMask.ClickableMask)) {
			Mole mole = hit.collider.GetComponent<Mole>();
			if (mole != null) {
				mole.Hit();
			}
		}
	}
}
