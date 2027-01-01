using UnityEngine;
using BattleZone.Player;
namespace BattleZone.World {
public sealed class SafeZoneController:MonoBehaviour {
[SerializeField] private Transform zoneVisual; [SerializeField] private Vector3 center; [SerializeField] private float startRadius=1200f,endRadius=20f,shrinkDuration=900f,damagePerSecond=5f,damageTick=1f;
private float elapsed,tick; public float CurrentRadius{get;private set;} public float RemainingSeconds=>Mathf.Max(0,shrinkDuration-elapsed);
private void Start(){CurrentRadius=startRadius;UpdateVisual();}
private void Update(){elapsed=Mathf.Min(shrinkDuration,elapsed+Time.deltaTime);CurrentRadius=Mathf.Lerp(startRadius,endRadius,shrinkDuration<=0?1:elapsed/shrinkDuration);UpdateVisual();tick+=Time.deltaTime;if(tick<damageTick)return;float dt=tick;tick=0;foreach(var health in FindObjectsByType<PlayerHealth>(FindObjectsSortMode.None))if(Vector3.Distance(center,health.transform.position)>CurrentRadius)health.ApplyDamage(damagePerSecond*dt);}
private void UpdateVisual(){if(zoneVisual==null)return;zoneVisual.position=center;zoneVisual.localScale=new Vector3(CurrentRadius*2,zoneVisual.localScale.y,CurrentRadius*2);}
}}
