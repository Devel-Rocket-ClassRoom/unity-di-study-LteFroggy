using UnityEngine;

public static class LayerMask {
	private static readonly int ClickableLayer = UnityEngine.LayerMask.NameToLayer("Clickable");
	public static readonly int ClickableMask = 1 << ClickableLayer; 
}