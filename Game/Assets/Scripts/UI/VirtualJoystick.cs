using UnityEngine;
using UnityEngine.EventSystems;
namespace BattleZone.UI {
public sealed class VirtualJoystick:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler {
[SerializeField] private RectTransform background; [SerializeField] private RectTransform handle; [SerializeField,Range(.1f,1f)] private float handleRange=.7f; [SerializeField] private BattleZone.Player.ThirdPersonPlayerController player;
public Vector2 Value{get;private set;}
private void Awake(){if(background==null)background=transform as RectTransform;}
public void OnPointerDown(PointerEventData eventData)=>OnDrag(eventData);
public void OnDrag(PointerEventData eventData){if(background==null)return;if(RectTransformUtility.ScreenPointToLocalPointInRectangle(background,eventData.position,eventData.pressEventCamera,out var local)){Vector2 half=background.rect.size*.5f;Value=new Vector2(half.x>0?local.x/half.x:0,half.y>0?local.y/half.y:0);Value=Vector2.ClampMagnitude(Value,1f);if(handle!=null)handle.anchoredPosition=Value*half*handleRange;if(player!=null)player.SetMoveInput(Value);}}
public void OnPointerUp(PointerEventData eventData){Value=Vector2.zero;if(handle!=null)handle.anchoredPosition=Vector2.zero;if(player!=null)player.SetMoveInput(Vector2.zero);}
}}
