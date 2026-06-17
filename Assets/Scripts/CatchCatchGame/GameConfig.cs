using UnityEngine;

[CreateAssetMenu(menuName = "Configs/CatchCatchGame")]
public class GameConfig : ScriptableObject {
	public float MoleSpawnDelay = 2f;
	public float MoleAppearTime = 0.5f;
	public float MoleAppearYDiff = 0.817f;
	public float MoleAppearDuration = 2f;
}