using Unity.VisualScripting;
using UnityEngine;

public class CWPlayerSpawner : MonoBehaviour
{
    public Transform originPlayerSpawn;
    public Transform preAreumSpawn;

    GameObject player;
    FirstPersonControler fpc;
    GameStateManager gameStateManager;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        fpc = player.GetComponent<FirstPersonControler>();
        CharacterController characterController = player.GetComponent<CharacterController>();
        gameStateManager = player.GetComponent<Player>().gameStateManager;
        characterController.enabled = false;
        fpc.freeze = true;
        if (!gameStateManager.disableInvisBarier)
        {
            Debug.Log("Tp to default");
            player.transform.position = originPlayerSpawn.position;
            player.transform.rotation = originPlayerSpawn.rotation;
        }
        else if (gameStateManager.disableInvisBarier)
        {
            Debug.Log("Tp to other");
            player.transform.position = preAreumSpawn.position;
            player.transform.rotation = preAreumSpawn.rotation;
        }
        fpc.freeze = false;
        characterController.enabled = true;
    }
}