using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
public class PlayerScript : MonoBehaviour
{
    public GameObject Motorcycle;
    public Animator MotorcycleAnimator;
    public WeaponFire WeaponScript;
   PlayerControls controls;          // the generated class
    Vector2 move;
    CharacterController controller;
    //Movement Values
    public float moveSpeed = 3f;
    public float JumpStr = 5f;
    public float gravity = -20f;
    public float runSpeed = 6f;
    //Dash variables
    public int dashCounter = 3;
    public float dashRechargeTimer = 2f;
    private float dashTimer = 0f;
    private bool isRechargingDash = false;
    private Vector3 dashDir;
    public float dashStr = 20f;
    public float dashTime = 0.25f;
    Vector3 velocity;
    public int JumpsLeft = 1;
    private bool touchingWall = false;
    private string currentTouchedWall;
    private string lastTouchedWall;
    // motorcycle movement
    public float throttle = 0;
    public float maxThrottle = 12f;
    float minThrottle = -2f;
    float leanSpeed = 1.5f;
    float leanInput = 0f;
void Awake() {
    controller = GetComponent<CharacterController>();
    controls = new PlayerControls();
    controls.Gameplay.Jump.performed += ctx => Jump();
    controls.Gameplay.Dash.performed += ctx => Dash();
}

void OnEnable()  { controls.Gameplay.Enable(); }
void OnDisable() { controls.Gameplay.Disable(); }

void Update() {
    touchingWall = false;
    Vector3 horizontalVel = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
    bool isMoving = horizontalVel.magnitude > 0.1f;
    if (WeaponScript.currentWeapon == WeaponFire.SelectedWeapon.Motorcycle && isMoving){
                MotorcycleAnimator.SetBool("isMoving",true);
             }else{
                MotorcycleAnimator.SetBool("isMoving",false);
             }
    
    // Movement if motorcycle not equipped
    if (WeaponScript.currentWeapon != WeaponFire.SelectedWeapon.Motorcycle)
    {
    // WASD Movement
    throttle = 0f;
    leanInput = 0f;
    move = controls.Gameplay.Move.ReadValue<Vector2>();
    Vector3 moveDir = transform.right * move.x + transform.forward * move.y;
    
    
    

    // Applying Movement to Guy
     if (dashTimer > 0f)
        {
            dashTimer -= Time.deltaTime;
            controller.Move(dashDir * dashStr * Time.deltaTime);
        }
        else
        {
            
            // Gravity
            if (controller.isGrounded) {

            if (velocity.y < 0f) 
            {
                velocity.y = -2f; 
            }
    } 
    else {
        // Apply gravity when in the air
        velocity.y += gravity * Time.deltaTime;
    }
             // Normal Movement application
             
            controller.Move((moveDir * runSpeed + velocity) * Time.deltaTime);
        }
    }else {
            // Movement if motorcycle is equipped
            
            if (Keyboard.current.wKey.isPressed && throttle < maxThrottle) throttle += 0.04f;
            if (Keyboard.current.sKey.isPressed && throttle > minThrottle && throttle < 1f) throttle -= 0.1f;
            if (Keyboard.current.aKey.isPressed && leanInput > -leanSpeed && isMoving) leanInput -= 0.2f;
            if (Keyboard.current.dKey.isPressed && leanInput < leanSpeed && isMoving) leanInput += 0.2f;
            if (Keyboard.current.leftShiftKey.isPressed) {
                if (throttle > 0)
                {
                    throttle -= 0.1f;
                }
                if (throttle < 0)
                {
                    throttle += 0.02f;
                }
            }
            // Apply gravity
            velocity.y += gravity * Time.deltaTime;
            if (leanInput > 0)
            {
                leanInput-=0.05f;
            }
            if (leanInput < 0)
            {
                leanInput+=0.05f;
            }
            controller.Move((transform.forward * throttle + velocity + transform.right * leanInput) * Time.deltaTime);
            Debug.Log(throttle);
    }
}


void Jump(){

    if (controller.isGrounded && WeaponScript.currentWeapon != WeaponFire.SelectedWeapon.Motorcycle){
        velocity.y = JumpStr;
        
        JumpsLeft = 1;
    }
    if (touchingWall && JumpsLeft > 0 && WeaponScript.currentWeapon != WeaponFire.SelectedWeapon.Motorcycle)
    {
        velocity.y = JumpStr;
        JumpsLeft -= 1;
        
    }
}

void Dash(){
       if (dashTimer <= 0f && dashCounter >=1 && WeaponScript.currentWeapon != WeaponFire.SelectedWeapon.Motorcycle)
        {
            dashDir = transform.right * move.x + transform.forward * move.y;
            if (dashDir == Vector3.zero) dashDir = transform.forward; // forward direction - may change this later
            dashDir.Normalize(); // so diagonal movement isnt faster than forward n back movement

            dashTimer = dashTime; // Start Timer
            dashCounter--;
        }
        if (dashCounter <3 && !isRechargingDash){
            StartCoroutine(RechargeDash(dashRechargeTimer));
        }


}

private IEnumerator RechargeDash(float timer){
    isRechargingDash = true;

        while (dashCounter < 3)
        {
            yield return new WaitForSeconds(dashRechargeTimer);
            dashCounter = Mathf.Min(dashCounter + 1, 3);
        }

        isRechargingDash = false;

}

void OnControllerColliderHit(ControllerColliderHit hit)
{
    // Check if the surface normal is roughly horizontal
    if (Mathf.Abs(hit.normal.y) < 0.3f)
        {  
            lastTouchedWall = hit.gameObject.name;
            touchingWall = true;
        }
}

}
