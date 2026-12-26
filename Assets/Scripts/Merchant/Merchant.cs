using UnityEngine;

public class Merchant : MonoBehaviour
{
    public Transform player;
    private CharacterController controller;
    public GameObject ClosedSprite;
    public GameObject OpenSprite;
    public GameObject SpriteParent;
    public bool playerInRange = false;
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
        OpenSprite.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        SpriteParent.transform.LookAt(lookPosition);
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ClosedSprite.SetActive(false);
            OpenSprite.SetActive(true);
            playerInRange = true;
        }
    }
    private void OnTriggerExit(Collider other){
        if (other.CompareTag("Player"))
        {
            ClosedSprite.SetActive(true);
            OpenSprite.SetActive(false);
            playerInRange = false;
        }
    }
}
