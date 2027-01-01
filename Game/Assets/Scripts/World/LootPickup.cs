using UnityEngine;
using UnityEngine.Events;
namespace BattleZone.World {
public sealed class LootPickup:MonoBehaviour {
[SerializeField] private string itemId="medkit"; [SerializeField,Min(1)] private int quantity=1; [SerializeField] private UnityEvent<string,int> onCollected; private bool collected;
public string ItemId=>itemId; public int Quantity=>quantity;
public void Collect(){if(collected)return;collected=true;onCollected?.Invoke(itemId,quantity);gameObject.SetActive(false);}
}}
