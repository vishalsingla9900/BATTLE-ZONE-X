using UnityEngine;
namespace BattleZone.Boot {
public sealed class LobbyPreviewRotator:MonoBehaviour {
[SerializeField] private float rotationSpeed=24f;
private void Update(){transform.Rotate(Vector3.up,rotationSpeed*Time.deltaTime,Space.World);}
}
}
