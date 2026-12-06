using UnityEngine;

public class LivingRoomEntryDetector : MonoBehaviour
{
    UIManager uiManager;
    LineLib lineLib;
    bool triggered = false;

    void Start()
    {
        uiManager = GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>();
        lineLib = GameObject.FindGameObjectWithTag("LineLib").GetComponent<LineLib>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && !triggered)
        {
            uiManager.misterDialogue.StartDialogue(lineLib.linesObjStage9.lines);
            triggered = true;
        }
    }
}
