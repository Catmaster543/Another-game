using UnityEngine;

public class PlayerSpawnIHope : MonoBehaviour
{
    public Transform PlayerSpawn;

    GameObject player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        player.transform.position = PlayerSpawn.position;
        player.transform.rotation = PlayerSpawn.rotation;
    }
}
