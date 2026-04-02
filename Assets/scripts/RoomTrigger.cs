using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public EnemyAI[] roomEnemies;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger ENTER by: " + other.name);

        if (!other.CompareTag("player1"))
        {
            Debug.Log("Not Player, ignoring");
            return;
        }

        Debug.Log("PLAYER ENTERED ROOM: " + gameObject.name);

        foreach (EnemyAI e in roomEnemies)
        {
            if (e == null)
            {
                Debug.LogError("Room enemy NOT assigned!");
                continue;
            }

            Debug.Log("Activating enemy: " + e.name);
            e.ActivateEnemy(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        Debug.Log("Trigger EXIT by: " + other.name);

        if (!other.CompareTag("player1"))
            return;

        Debug.Log("PLAYER EXITED ROOM: " + gameObject.name);

        foreach (EnemyAI e in roomEnemies)
        {
            if (e == null)
                continue;

            Debug.Log("Deactivating enemy: " + e.name);
            e.ActivateEnemy(false);
        }
    }
}
