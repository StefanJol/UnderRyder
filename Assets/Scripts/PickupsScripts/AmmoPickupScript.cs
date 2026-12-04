using UnityEngine;

public class AmmoPickupScript : MonoBehaviour
{
    public GameObject player;
    public GameObject pistolAmmo; // 1
    public GameObject rifleAmmo; // 2
    public GameObject shotgunAmmo; // 3
    public GameObject rocket; // 4
    public int ammo_type;
    public WeaponFire weapon;
    public float bobSpeed = 2f;
    public float bobHeight = 0.25f;
    private Vector3 startPosition;

    void Start(){
        startPosition = transform.position;
        ammo_type = UnityEngine.Random.Range(1, 5);
        
        switch (ammo_type)
        {
            case 1:
                pistolAmmo.SetActive(true);
                rifleAmmo.SetActive(false);
                shotgunAmmo.SetActive(false);
                rocket.SetActive(false);
                break;

            case 2:
                pistolAmmo.SetActive(false);
                rifleAmmo.SetActive(true);
                shotgunAmmo.SetActive(false);
                rocket.SetActive(false);
                break;

            case 3:
                pistolAmmo.SetActive(false);
                rifleAmmo.SetActive(false);
                shotgunAmmo.SetActive(true);
                rocket.SetActive(false);
                break;

            case 4:
                pistolAmmo.SetActive(false);
                rifleAmmo.SetActive(false);
                shotgunAmmo.SetActive(false);
                rocket.SetActive(true);
                break;

            default:
                Debug.Log("Invalid number");
                break;
        }
    }

    void Update(){
        Vector3 lookPosition = new Vector3(player.transform.position.x, transform.position.y, player.transform.position.z);
        transform.LookAt(lookPosition);

         float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;

            transform.position = new Vector3(
                startPosition.x,
                newY,
                startPosition.z
            );
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
             switch (ammo_type)
        {
            case 1:
                    
                    weapon.revolver_ammo += 3;
                    Destroy(gameObject);
                break;

            case 2:
                    
                    weapon.rifle_ammo += 10;
                    Destroy(gameObject);
                break;

            case 3:
                    
                    weapon.shotgun_ammo += 4;
                    Destroy(gameObject);
                break;

            case 4:
                    
                    weapon.rockets += 1;
                    Destroy(gameObject);
                break;

            default:
                Debug.Log("Invalid number");
                break;
        }

            
             
            
        }
    }
}
