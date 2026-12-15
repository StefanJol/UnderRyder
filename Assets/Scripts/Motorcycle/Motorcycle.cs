using UnityEngine;

public class Motorcycle : MonoBehaviour
{
    public GameObject bikeSprite;
    public Transform player;
    private CharacterController controller;
    private Vector3 velocity;
    void Awake()
    {
         controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {

        Vector3 lookPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
        bikeSprite.transform.LookAt(lookPosition);
        velocity.y -= 10f * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
