using UnityEngine;

public class PlayerSpawnIHope : MonoBehaviour
{
    public Transform PlayerSpawn;

    GameObject player;
    FirstPersonControler fpc;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        fpc = player.GetComponent<FirstPersonControler>();
        fpc.freeze = true;
        player.transform.position = PlayerSpawn.position;
        player.transform.rotation = PlayerSpawn.rotation;
        fpc.freeze = false;
    }
}

//bru I have no clue what am doing
//Am just a bad AI = Taking stuff that i joink from ya and rebashing it xd
