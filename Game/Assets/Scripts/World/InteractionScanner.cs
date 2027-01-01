using UnityEngine;
namespace BattleZone.World {
public sealed class InteractionScanner:MonoBehaviour {
[SerializeField] private Camera viewCamera; [SerializeField] private float interactRange=3.2f; [SerializeField] private LayerMask interactableLayers=~0;
public string CurrentAction{get;private set;} public bool CanInteract{get;private set;} private Component target;
private void Update(){target=null;CanInteract=false;CurrentAction=string.Empty;if(viewCamera==null)return;if(!Physics.Raycast(viewCamera.transform.position,viewCamera.transform.forward,out var hit,interactRange,interactableLayers))return;
target=hit.collider.GetComponentInParent<DoorInteractable>();if(target is DoorInteractable door){CanInteract=true;CurrentAction=door.IsOpen?"Close":"Open";return;}
target=hit.collider.GetComponentInParent<LootPickup>();if(target is LootPickup){CanInteract=true;CurrentAction="Loot";return;}
target=hit.collider.GetComponentInParent<VehicleSeatInteractor>();if(target is VehicleSeatInteractor seat&&!seat.IsOccupied){CanInteract=true;CurrentAction="Drive";}}
public void Interact(){if(!CanInteract||target==null)return;if(target is DoorInteractable door)door.Interact();else if(target is LootPickup loot)loot.Collect();else if(target is VehicleSeatInteractor seat)seat.EnterVehicle();}
}}
