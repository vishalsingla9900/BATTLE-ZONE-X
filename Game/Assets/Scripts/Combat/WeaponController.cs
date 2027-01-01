using System.Collections;
using UnityEngine;
using BattleZone.Player;
namespace BattleZone.Combat {
public sealed class WeaponController:MonoBehaviour {
[SerializeField] private Camera aimCamera; [SerializeField] private float damage=24f,range=180f,roundsPerSecond=8f,reloadSeconds=1.8f; [SerializeField] private int magazineCapacity=30,reserveAmmo=120; [SerializeField] private LayerMask hitMask=~0;
private int magazine; private float nextShot; private bool reloading; public int Magazine=>magazine; public int ReserveAmmo=>reserveAmmo; public bool IsAiming{get;private set;}
private void Awake(){magazine=magazineCapacity;if(aimCamera==null)aimCamera=Camera.main;}
public void SetAiming(bool value)=>IsAiming=value;
public void Fire(){if(reloading||Time.time<nextShot||magazine<=0||aimCamera==null)return;nextShot=Time.time+1f/Mathf.Max(.1f,roundsPerSecond);magazine--;if(Physics.Raycast(aimCamera.transform.position,aimCamera.transform.forward,out var hit,range,hitMask)){var health=hit.collider.GetComponentInParent<PlayerHealth>();if(health!=null)health.ApplyDamage(damage);}}
public void Reload(){if(!reloading&&magazine<magazineCapacity&&reserveAmmo>0)StartCoroutine(ReloadRoutine());}
private IEnumerator ReloadRoutine(){reloading=true;yield return new WaitForSeconds(reloadSeconds);int needed=magazineCapacity-magazine;int loaded=Mathf.Min(needed,reserveAmmo);magazine+=loaded;reserveAmmo-=loaded;reloading=false;}
public void AddAmmo(int amount){reserveAmmo=Mathf.Max(0,reserveAmmo+amount);}
}}
