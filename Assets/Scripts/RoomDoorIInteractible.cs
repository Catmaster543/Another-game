using UnityEngine;

public class RoomDoorIInteractible : MonoBehaviour, IInteractable
{
    public string prompt => $"{doorState} door";
    public int stageNeeded => 0;
    public void Interact(Player player)
    {
        if (doorState == "Open" && canOpen)
        {
            animator.SetTrigger("Open");
            doorState = "Close";
        }
        else if (doorState == "Open" && !canOpen)
        {
            animator.SetTrigger("PullFail");
        }
        else if (doorState == "Close" && canOpen)
        {
            animator.SetTrigger("Close");
            doorState = "Open";
        }
    }

    string doorState = "Open";
    public bool canOpen = false;
    Animator animator;

    void Start()
    {
        doorState = "Open";
        animator = GetComponent<Animator>();
        GameStateManager gameStateManager = GameObject.FindGameObjectWithTag("GameStateManager").GetComponent<GameStateManager>();
        if (gameStateManager.openRoomDoor)
        {
            canOpen = gameStateManager.openRoomDoor;
            animator.SetTrigger("Open");
            doorState = "Close";
        }
    }

    void Update()
    {
        
    }
}
