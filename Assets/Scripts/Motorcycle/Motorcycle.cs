using UnityEngine;
using UnityEngine.InputSystem;
public class Motorcycle : MonoBehaviour
{
    public GameObject bikeSprite;
    public Transform player;
    public WeaponFire weaponFire;
    private CharacterController controller;
    private Vector3 velocity;
    
    void Awake()
    {
         controller = GetComponent<CharacterController>();

    }

    void Start(){
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }
        if (weaponFire == null)
        {
            GameObject bulletPointer = GameObject.Find("BulletPointer");
           weaponFire = bulletPointer.GetComponentInParent<WeaponFire>();
        }

    }

    // Update is called once per frame
    void Update()
    {

        Vector3 lookPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        bikeSprite.transform.LookAt(lookPosition);
        velocity.y -= 10f * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        

    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            weaponFire.SwitchToMotorCycle();
            Destroy(gameObject);
        }
    }

}
