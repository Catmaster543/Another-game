using UnityEngine;

public class FridgeInteractible : MonoBehaviour, IInteractable
{
    public string prompt => $"{doorState} fridge";
    public int stageNeeded => 0;
    public void Interact(Player player)
    {
        if (doorState == "Open")
        {
            animator.SetTrigger("Open");
            doorState = "Close";
        }
        else if (doorState == "Close")
        {
            animator.SetTrigger("Close");
            doorState = "Open";
        }
    }

    string doorState = "Open";
    Animator animator;

    void Start()
    {
        doorState = "Open";
        animator = GetComponent<Animator>();
    }
}
