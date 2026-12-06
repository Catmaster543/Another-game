using UnityEngine;

public class DoorLockedIInteractible : MonoBehaviour, IInteractable
{
    public string prompt => "Open Door";
    public int stageNeeded => 0;
    public void Interact(Player player)
    {
        StartCoroutine(player.uiManager.DisplayTipText("The door won't even budge."));
    }
}
