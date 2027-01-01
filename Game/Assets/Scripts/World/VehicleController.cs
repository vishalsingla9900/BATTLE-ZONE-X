using UnityEngine;
namespace BattleZone.World {
[RequireComponent(typeof(Rigidbody))]
public sealed class VehicleController:MonoBehaviour {
[SerializeField] private Transform steeringVisual; [SerializeField] private float acceleration=28f,reverseAcceleration=12f,steeringTorque=5f,maxSpeed=32f,brakeStrength=18f;
private Rigidbody body; private float throttle,steering; private bool braking; public bool IsOccupied{get;private set;}
private void Awake(){body=GetComponent<Rigidbody>();body.centerOfMass+=Vector3.down*.35f;}
private void FixedUpdate(){if(!IsOccupied)return;float forwardSpeed=Vector3.Dot(body.velocity,transform.forward);if(throttle>0&&forwardSpeed<maxSpeed)body.AddForce(transform.forward*throttle*acceleration,ForceMode.Acceleration);if(throttle<0&&forwardSpeed>-maxSpeed*.35f)body.AddForce(transform.forward*throttle*reverseAcceleration,ForceMode.Acceleration);float factor=Mathf.Clamp01(body.velocity.magnitude/3f);body.AddTorque(Vector3.up*steering*steeringTorque*factor,ForceMode.Acceleration);if(braking)body.AddForce(-body.velocity.normalized*brakeStrength,ForceMode.Acceleration);if(steeringVisual!=null)steeringVisual.localRotation=Quaternion.Euler(0,steering*28f,0);}
public void Enter(){IsOccupied=true;body.WakeUp();} public void Exit(){IsOccupied=false;throttle=steering=0;braking=false;}
public void SetDriveInput(float drive,float turn,bool brake){throttle=Mathf.Clamp(drive,-1,1);steering=Mathf.Clamp(turn,-1,1);braking=brake;}
}}
