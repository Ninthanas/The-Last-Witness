using UnityEngine;

namespace TLW {
[RequireComponent(typeof(CharacterController))]
public sealed class Walker : MonoBehaviour {
    public Transform eye;
    CharacterController motor;
    float pitch;
    int unlockFrame;
    bool waitingForRelease;
    public bool HasControl {get; private set;}
    public bool Moving {get; private set;}
    public float Pitch => pitch;

    void Awake(){
        motor=GetComponent<CharacterController>();
        motor.radius=.29f;
        motor.height=1.8f;
        motor.center=new Vector3(0,-.15f,0);
        motor.skinWidth=.025f;
        motor.stepOffset=.12f;
        motor.minMoveDistance=0;
    }

    public void Control(bool active){
        HasControl=active;
        Moving=false;
        waitingForRelease=true;
        unlockFrame=Time.frameCount+2;
    }

    public void Place(Vector3 position,float yaw,float look){
        motor.enabled=false;
        transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));
        pitch=Mathf.Clamp(look,-82,82);
        eye.localRotation=Quaternion.Euler(pitch,0,0);
        motor.enabled=true;
    }

    public void Tick(float sensitivity){
        if(!HasControl || !Application.isFocused || Cursor.lockState!=CursorLockMode.Locked){
            Moving=false;
            return;
        }
        Vector2 move=new Vector2((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0),
                                 (Input.GetKey(KeyCode.W)?1:0)-(Input.GetKey(KeyCode.S)?1:0));
        Vector2 look=new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"));
        Drive(move,look*sensitivity,Time.deltaTime);
    }

    // Use the same input path for deterministic frame-rate and state tests.
    public void Drive(Vector2 move,Vector2 look,float dt){
        Moving=false;
        if(!HasControl)return;
        if(waitingForRelease){
            if(move.sqrMagnitude==0)waitingForRelease=false;
            move=Vector2.zero;
        }
        if(Time.frameCount>=unlockFrame){
            transform.Rotate(0,look.x,0);
            pitch=Mathf.Clamp(pitch-look.y,-82,82);
            eye.localRotation=Quaternion.Euler(pitch,0,0);
        }
        // Flat office floor. No gravity integration against decorative seams while idle.
        if(move.sqrMagnitude==0)return;
        var before=transform.position;
        var direction=Vector2.ClampMagnitude(move,1f);
        motor.Move(transform.TransformDirection(new Vector3(direction.x,0,direction.y))*2.35f*Mathf.Clamp(dt,0,.05f));
        Moving=(transform.position-before).sqrMagnitude>0.0000001f;
    }

    public string Focus(){
        if(!HasControl)return null;
        // The closest solid surface owns the ray, including non-interactive occluders.
        if(!Physics.Raycast(eye.position,eye.forward,out var hit,2.5f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))return null;
        var target=hit.collider.GetComponentInParent<OfficeTarget>();
        return target ? target.Id : null;
    }
}
}
