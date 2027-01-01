using UnityEngine;
namespace BattleZone.Player {
[RequireComponent(typeof(CharacterController))]
public sealed class ThirdPersonPlayerController : MonoBehaviour {
[SerializeField] private Transform cameraTransform;
[SerializeField] private Animator animator;
[SerializeField] private float walkSpeed=4.2f,sprintSpeed=6.8f,crouchSpeed=2.2f,proneSpeed=1.1f,jumpHeight=1.25f,gravity=-22f,turnSmooth=.12f,standingHeight=1.8f,crouchHeight=1.15f,proneHeight=.55f;
private CharacterController controller; private Vector2 moveInput; private float verticalVelocity,turnVelocity; private bool sprinting,crouching,prone;
public bool IsGrounded=>controller!=null&&controller.isGrounded;
private void Awake(){controller=GetComponent<CharacterController>();if(cameraTransform==null&&Camera.main!=null)cameraTransform=Camera.main.transform;}
private void Update(){if(controller==null)return;if(controller.isGrounded&&verticalVelocity<0f)verticalVelocity=-2f;Vector3 f=cameraTransform!=null?cameraTransform.forward:transform.forward,r=cameraTransform!=null?cameraTransform.right:transform.right;f.y=0;r.y=0;f.Normalize();r.Normalize();Vector3 dir=Vector3.ClampMagnitude(f*moveInput.y+r*moveInput.x,1f);float speed=prone?proneSpeed:crouching?crouchSpeed:sprinting?sprintSpeed:walkSpeed;if(dir.sqrMagnitude>.001f){float target=Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg;transform.rotation=Quaternion.Euler(0,Mathf.SmoothDampAngle(transform.eulerAngles.y,target,ref turnVelocity,turnSmooth),0);}verticalVelocity+=gravity*Time.deltaTime;Vector3 v=dir*speed;v.y=verticalVelocity;controller.Move(v*Time.deltaTime);if(animator!=null){animator.SetFloat("MoveSpeed",dir.magnitude*speed);animator.SetBool("Crouch",crouching);animator.SetBool("Prone",prone);animator.SetBool("Grounded",controller.isGrounded);}}
public void SetMoveInput(Vector2 value)=>moveInput=Vector2.ClampMagnitude(value,1f);
public void SetSprint(bool value)=>sprinting=value&&!crouching&&!prone;
public void ToggleCrouch(){crouching=!crouching;if(crouching)prone=false;ApplyStance();}
public void ToggleProne(){prone=!prone;if(prone)crouching=false;ApplyStance();}
public void Jump(){if(controller.isGrounded&&!prone)verticalVelocity=Mathf.Sqrt(jumpHeight*-2f*gravity);}
private void ApplyStance(){controller.height=prone?proneHeight:crouching?crouchHeight:standingHeight;controller.center=new Vector3(0,controller.height*.5f,0);}
}}
