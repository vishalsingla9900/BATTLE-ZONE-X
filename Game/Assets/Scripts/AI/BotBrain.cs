using UnityEngine;
using UnityEngine.AI;
using BattleZone.Player;
namespace BattleZone.AI {
[RequireComponent(typeof(NavMeshAgent))]
public sealed class BotBrain:MonoBehaviour {
[SerializeField] private float detectionRange=35f,attackRange=18f,damage=8f,shotsPerSecond=1.2f,patrolRadius=18f; [SerializeField] private LayerMask lineOfSightMask=~0;
private NavMeshAgent agent; private PlayerHealth target; private float nextAttack; private Vector3 patrolPoint; private bool hasPatrolPoint;
private void Awake(){agent=GetComponent<NavMeshAgent>();}
private void Update(){if(target==null||target.IsKnockedOut)FindTarget();if(target==null){Patrol();return;}float distance=Vector3.Distance(transform.position,target.transform.position);if(distance>detectionRange*1.5f){target=null;return;}if(distance>attackRange){agent.isStopped=false;agent.SetDestination(target.transform.position);return;}agent.isStopped=true;Vector3 look=target.transform.position-transform.position;look.y=0;if(look.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(look),8f*Time.deltaTime);if(Time.time>=nextAttack&&HasLineOfSight()){nextAttack=Time.time+1f/Mathf.Max(.1f,shotsPerSecond);target.ApplyDamage(damage);}}
private void FindTarget(){float best=detectionRange;foreach(var candidate in FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None)){if(candidate.IsKnockedOut)continue;float d=Vector3.Distance(transform.position,candidate.transform.position);if(d<best){best=d;target=candidate;}}}
private bool HasLineOfSight(){Vector3 origin=transform.position+Vector3.up*1.3f;Vector3 destination=target.transform.position+Vector3.up*1.1f;return !Physics.Linecast(origin,destination,out var hit,lineOfSightMask)||hit.collider.GetComponentInParent<PlayerHealth>()==target;}
private void Patrol(){if(agent.pathPending)return;if(!hasPatrolPoint||agent.remainingDistance<1f){Vector3 random=transform.position+Random.insideUnitSphere*patrolRadius;if(NavMesh.SamplePosition(random,out var hit,patrolRadius,NavMesh.AllAreas)){patrolPoint=hit.position;agent.SetDestination(patrolPoint);hasPatrolPoint=true;}}}
}
}
