using UnityEngine;
namespace BattleZone.Player {
[RequireComponent(typeof(Rigidbody))]
public sealed class ParachuteController:MonoBehaviour {
[SerializeField] private GameObject parachuteVisual; [SerializeField] private float terminalFallSpeed=18f,parachuteFallSpeed=5.5f,steerAcceleration=4f; private Rigidbody body; public bool IsDeployed{get;private set;}
private void Awake(){body=GetComponent<Rigidbody>();if(parachuteVisual!=null)parachuteVisual.SetActive(false);}
private void FixedUpdate(){if(!IsDeployed)return;Vector3 v=body.velocity;if(v.y< -parachuteFallSpeed){v.y=Mathf.MoveTowards(v.y,-parachuteFallSpeed,20f*Time.fixedDeltaTime);body.velocity=v;}}
public void Deploy(){if(IsDeployed)return;IsDeployed=true;if(parachuteVisual!=null)parachuteVisual.SetActive(true);body.drag=Mathf.Max(body.drag,1.5f);}
public void Steer(Vector2 input){if(!IsDeployed)return;Vector3 dir=transform.forward*input.y+transform.right*input.x;body.AddForce(dir*steerAcceleration,ForceMode.Acceleration);}
public void CutAway(){if(!IsDeployed)return;IsDeployed=false;if(parachuteVisual!=null)parachuteVisual.SetActive(false);body.drag=0.05f;}
}
}
