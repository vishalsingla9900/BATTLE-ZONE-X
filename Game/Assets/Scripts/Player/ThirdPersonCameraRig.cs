using UnityEngine;
namespace BattleZone.Player {
public sealed class ThirdPersonCameraRig:MonoBehaviour {
[SerializeField] private Transform target; [SerializeField] private Vector3 pivotOffset=new Vector3(0,1.5f,0); [SerializeField] private float distance=4.5f,minDistance=2f,maxDistance=6f,pitch=-12f,minPitch=-35f,maxPitch=65f,sensitivity=.18f,followSharpness=14f; [SerializeField] private LayerMask collisionMask=~0;
private float yaw;
private void Start(){if(target!=null)yaw=target.eulerAngles.y;}
private void LateUpdate(){if(target==null)return;Quaternion rotation=Quaternion.Euler(pitch,yaw,0);Vector3 pivot=target.position+pivotOffset;Vector3 desired=pivot+rotation*new Vector3(0,0,-distance);if(Physics.SphereCast(pivot,.18f,desired-pivot,out var hit,distance,collisionMask))desired=pivot+(desired-pivot).normalized*Mathf.Max(.3f,hit.distance-.12f);float t=1f-Mathf.Exp(-followSharpness*Time.deltaTime);transform.position=Vector3.Lerp(transform.position,desired,t);transform.rotation=Quaternion.Slerp(transform.rotation,rotation,t);}
public void AddLookInput(Vector2 delta){yaw+=delta.x*sensitivity;pitch=Mathf.Clamp(pitch-delta.y*sensitivity,minPitch,maxPitch);}
public void SetDistance(float value)=>distance=Mathf.Clamp(value,minDistance,maxDistance);
}}
