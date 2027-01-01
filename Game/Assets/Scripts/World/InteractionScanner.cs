using UnityEngine;
namespace BattleZone.World {
public sealed class InteractionScanner:MonoBehaviour {
[SerializeField] private Camera viewCamera; [SerializeField] private float interactRange=3.2f; [SerializeField] private LayerMask interactableLayers=~0;
public string CurrentAction{get;private set;} public bool CanInteract{get;private set;} private Component target;
private void Update(){target=null;CanInteract=false;CurrentAction=string.Empty;if(viewCamera==null)return;if(Physics.Raycast(viewCamera.transform.position,viewCamera.transform.forward,out var hit,interactRange,interactableLayers)){target=hit.collider.GetComponentInParent<DoorInteractable>();if(target!=null){CanInteract=true;CurrentAction=((DoorInteractable)target).IsOpen?"Close":"Open";return;}target=hit.collider.GetComponentInParent<LootPickup>();if(target!=null){CanInteract=true;CurrentAction="Loot";return;}target=hit.collider.GetComponentInParent<VehicleController>();if(target!=null&&!((VehicleController)target).IsOccupied){CanInteract=true;CurrentAction="Drive";}}}
public void Interact(){if(!CanInteract||target==null)return;if(target is DoorInteractable door)door.Interact();else if(target is LootPickup loot)loot.Collect();}
}
}
