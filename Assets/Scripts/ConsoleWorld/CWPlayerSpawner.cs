using UnityEngine;

public class CWPlayerSpawner : MonoBehaviour
{
    public Transform originPlayerSpawn;

    GameObject player;
    FirstPersonControler fpc;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        fpc = player.GetComponent<FirstPersonControler>();
        fpc.freeze = true;
        player.transform.position = originPlayerSpawn.position;
        player.transform.rotation = originPlayerSpawn.rotation;
        fpc.freeze = false;
    }
}