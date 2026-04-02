using UnityEngine;

public class bullet : MonoBehaviour
{
    public float life = 5f;

    void Start()
    {
        Destroy(gameObject, life); // life time destroy
    }

    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject); // collider hit ayithe destroy
    }

    // If Trigger collider use chesthunte (IsTrigger ON)
    /*
    void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
    */
}
