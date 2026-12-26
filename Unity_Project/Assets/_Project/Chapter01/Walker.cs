using UnityEngine;

namespace TLW {
[RequireComponent(typeof(CharacterController))]
public sealed class Walker : MonoBehaviour {
    public Transform eye;
    CharacterController motor;
    float pitch;
    int lookSamplesToSkip;
    bool forwardHeld,backHeld,leftHeld,rightHeld;
    Collider focusCollider;
    OfficeTarget focusTarget;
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
        forwardHeld=backHeld=leftHeld=rightHeld=false;
        // Cursor lock can arrive several frames after Control. Count actual input samples.
        lookSamplesToSkip=2;
    }

    public void Place(Vector3 position,float yaw,float look){
        motor.enabled=false;
        transform.SetPositionAndRotation(position,Quaternion.Euler(0,yaw,0));
        pitch=Mathf.Clamp(look,-82,82);
        eye.localRotation=Quaternion.Euler(pitch,0,0);
        motor.enabled=true;
    }

    bool ReadDirection(KeyCode key,ref bool accepted){
        if(!Input.GetKey(key)){
            accepted=false;
            return false;
        }
        // During recovery DriveKeys must see every physical key, even opposite pairs.
        if(waitingForRelease)return true;
        // A held state restored by focus alone cannot start a new movement.
        if(!accepted)accepted=Input.GetKeyDown(key);
        return accepted;
    }

    public void Tick(float sensitivity){
        if(!HasControl || !Application.isFocused || Cursor.lockState!=CursorLockMode.Locked){
            Moving=false;
            return;
        }
        Vector2 look=new Vector2(Input.GetAxisRaw("Mouse X"),Input.GetAxisRaw("Mouse Y"));
        DriveKeys(ReadDirection(KeyCode.W,ref forwardHeld),ReadDirection(KeyCode.S,ref backHeld),
                  ReadDirection(KeyCode.A,ref leftHeld),ReadDirection(KeyCode.D,ref rightHeld),
                  look*sensitivity,Time.deltaTime);
    }

    public void DriveKeys(bool forward,bool back,bool left,bool right,Vector2 look,float dt){
        // Opposite keys cancel in the vector but neither has been released.
        if(waitingForRelease&&(forward||back||left||right)){
            Moving=false;
            if(HasControl)Look(look);
            return;
        }
        Drive(new Vector2((right?1:0)-(left?1:0),(forward?1:0)-(back?1:0)),look,dt);
    }

    void Look(Vector2 delta){
        if(lookSamplesToSkip>0){lookSamplesToSkip--;return;}
        if(delta.x!=0)transform.Rotate(0,delta.x,0);
        if(delta.y==0)return;
        float nextPitch=Mathf.Clamp(pitch-delta.y,-82,82);
        if(nextPitch==pitch)return;
        pitch=nextPitch;
        eye.localRotation=Quaternion.Euler(pitch,0,0);
    }

    // Use the same input path for deterministic frame-rate and state tests.
    public void Drive(Vector2 move,Vector2 look,float dt){
        Moving=false;
        if(!HasControl)return;
        if(waitingForRelease){
            if(move.sqrMagnitude==0)waitingForRelease=false;
            move=Vector2.zero;
        }
        Look(look);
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
        // Office targets are bound once. Still raycast every frame for distance and occlusion.
        var collider=hit.collider;
        if(collider!=focusCollider){
            focusCollider=collider;
            focusTarget=collider.GetComponentInParent<OfficeTarget>();
        }
        return focusTarget ? focusTarget.Id : null;
    }
}
}
