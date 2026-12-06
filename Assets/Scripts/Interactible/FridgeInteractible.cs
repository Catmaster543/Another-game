using System.Collections;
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
            if (!diaTriggered)
            {
                StartCoroutine(TriggerDialogue());
                diaTriggered = true;
            }
        }
        else if (doorState == "Close")
        {
            animator.SetTrigger("Close");
            doorState = "Open";
        }
    }

    string doorState = "Open";
    Animator animator;
    bool diaTriggered = false;

    void Start()
    {
        doorState = "Open";
        animator = GetComponent<Animator>();
    }

    IEnumerator TriggerDialogue()
    {
        yield return new WaitForSeconds(1);
        UIManager uIManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        uIManager.misterDialogue.StartDialogue(uIManager.lineLib.linesObjStage10.lines);
    }
}
