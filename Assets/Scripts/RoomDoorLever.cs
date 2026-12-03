using System.Collections;
using TMPro;
using UnityEngine;

public class RoomDoorLever : MonoBehaviour, IInteractable
{
    public UIManager uiManager;
    TextMeshProUGUI tipText;
    public bool leverOn = false;

    Animator Animator;
    void Start()
    {
        Animator = gameObject.GetComponent<Animator>();
        uiManager = GameObject.FindGameObjectWithTag("MainManager").GetComponent<UIManager>();
        tipText = uiManager.tipText;
    }
    #region Interacteable stuff
    public string prompt => "Pull lever";
    public void Interact(Player player)
    {
        LeverInteract();
    }
    public int stageNeeded => 0;
    #endregion
    void LeverInteract()
    {
        if (!leverOn)
        {
            uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
            tipText = uiManager.tipText;
            Animator.SetTrigger("Interact");
            StartCoroutine(uiManager.DisplayTipText("Something has happened.", 3));
            StartCoroutine(WaitForDialog());
            leverOn = true;
        }
    }
    
    IEnumerator WaitForDialog()
    {
        yield return new WaitForSeconds(5);
        uiManager.misterDialogue.StartDialogue(uiManager.lineLib.linesObjStage8.lines);
    }
}
