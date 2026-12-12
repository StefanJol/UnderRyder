using UnityEngine;

public class KeepWorldRotation : MonoBehaviour
{
    public bool lockFlatOnFloor = true;

    void Start()
    {
        transform.SetParent(null);

        if (lockFlatOnFloor)
        {
            transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
    }
}