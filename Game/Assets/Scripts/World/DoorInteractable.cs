using UnityEngine;
namespace BattleZone.World {
public sealed class DoorInteractable:MonoBehaviour {
[SerializeField] private Transform hinge; [SerializeField] private float openAngle=100f,animationSpeed=5f; [SerializeField] private bool startsOpen;
private Quaternion closedRotation,openRotation; private bool isOpen;
public bool IsOpen=>isOpen;
private void Awake(){if(hinge==null)hinge=transform;closedRotation=hinge.localRotation;openRotation=closedRotation*Quaternion.Euler(0,openAngle,0);isOpen=startsOpen;hinge.localRotation=isOpen?openRotation:closedRotation;}
private void Update(){hinge.localRotation=Quaternion.Slerp(hinge.localRotation,isOpen?openRotation:closedRotation,animationSpeed*Time.deltaTime);}
public void Interact()=>isOpen=!isOpen; public void SetOpen(bool value)=>isOpen=value;
}}
