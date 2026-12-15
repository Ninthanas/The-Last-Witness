using UnityEngine;
namespace TLW {
[RequireComponent(typeof(CharacterController))]
public class Walker:MonoBehaviour {
 public Transform eye;
 float pitch;
 public void Tick(float sensitivity){
 transform.Rotate(0,Input.GetAxis("Mouse X")*sensitivity,0);
 pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*sensitivity,-80,80);
 eye.localRotation=Quaternion.Euler(pitch,0,0);
 GetComponent<CharacterController>().SimpleMove(transform.TransformDirection(Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical")),1))*3);
 }
 public string Focus()=>Physics.Raycast(eye.position,eye.forward,out var hit,3f)?hit.collider.name:"";
}
}
