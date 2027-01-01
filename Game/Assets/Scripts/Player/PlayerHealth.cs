using UnityEngine;
namespace BattleZone.Player {
public sealed class PlayerHealth:MonoBehaviour {
[SerializeField,Min(1f)] private float maxHealth=200f; [SerializeField,Min(0f)] private float maxEnergy=200f;
public float Health{get;private set;} public float Energy{get;private set;} public bool IsKnockedOut=>Health<=0f;
public System.Action<float,float> HealthChanged;
private void Awake(){Health=maxHealth;Energy=maxEnergy;}
public void ApplyDamage(float amount){if(amount<=0||IsKnockedOut)return;Health=Mathf.Max(0,Health-amount);HealthChanged?.Invoke(Health,Energy);}
public void Heal(float amount){if(amount<=0||IsKnockedOut)return;Health=Mathf.Min(maxHealth,Health+amount);HealthChanged?.Invoke(Health,Energy);}
public void AddEnergy(float amount){Energy=Mathf.Clamp(Energy+amount,0,maxEnergy);HealthChanged?.Invoke(Health,Energy);}
}}
