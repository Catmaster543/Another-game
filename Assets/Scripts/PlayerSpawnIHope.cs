using UnityEngine;

public class PlayerSpawnIHope : MonoBehaviour
{
    public Transform PlayerSpawn;

    GameObject player;
    FirstPersonControler fpc;
    CharacterController characterController;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        fpc = player.GetComponent<FirstPersonControler>();
        characterController = player.GetComponent<CharacterController>();
        characterController.enabled = false;
        fpc.freeze = true;
        player.transform.position = PlayerSpawn.position;
        player.transform.rotation = PlayerSpawn.rotation;
        fpc.freeze = false;
        characterController.enabled = true;
    }
}

//bru I have no clue what am doing
//Am just a bad AI = Taking stuff that i joink from ya and rebashing it xd
