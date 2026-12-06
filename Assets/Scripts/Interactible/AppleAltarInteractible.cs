using UnityEngine;

public class AppleAltarInteractible : MonoBehaviour, IInteractable
{
    public string prompt => "Sacrifice your held item";
    public int stageNeeded => 0;
    public void Interact(Player player)
    {
        if (player.heldObj.name == "Green_Apple")
        {
            Destroy(player.heldObj);
            player.heldObj = null;
            player.storyManager.Progress();
        }
    }
}
