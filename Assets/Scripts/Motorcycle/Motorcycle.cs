using UnityEngine;

public class Motorcycle : MonoBehaviour
{
    public GameObject bikeSprite;
    public Transform player;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 lookPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        bikeSprite.transform.LookAt(lookPosition);
        
    }
}
