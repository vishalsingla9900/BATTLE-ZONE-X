using UnityEngine;
using BattleZone.Player;
namespace BattleZone.World {
public sealed class VehicleSeatInteractor:MonoBehaviour {
[SerializeField] private ThirdPersonPlayerController playerController; [SerializeField] private Transform seat; [SerializeField] private Transform exitPoint; [SerializeField] private VehicleController vehicle;
private bool seated; public bool IsOccupied=>seated;
public void EnterVehicle(){if(seated||vehicle==null||seat==null||playerController==null||vehicle.IsOccupied)return;vehicle.Enter();playerController.enabled=false;playerController.GetComponent<CharacterController>().enabled=false;playerController.transform.SetPositionAndRotation(seat.position,seat.rotation);playerController.transform.SetParent(seat,true);seated=true;}
public void SetDriveInput(float throttle,float steering,bool brake){if(seated&&vehicle!=null)vehicle.SetDriveInput(throttle,steering,brake);}
public void ExitVehicle(){if(!seated)return;playerController.transform.SetParent(null,true);Transform point=exitPoint!=null?exitPoint:transform;playerController.transform.SetPositionAndRotation(point.position,point.rotation);playerController.GetComponent<CharacterController>().enabled=true;playerController.enabled=true;vehicle.Exit();seated=false;}
}
}
