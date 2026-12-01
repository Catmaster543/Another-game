using System.Collections;
using UnityEngine;

public class BarierTriggerDia : MonoBehaviour
{
    public LineLib lineLib;
    MisterDialogue misterDialogue;
    StoryManager storyManager;
    public GameObject leverObj;

    bool playing = false;

    void Start()
    {
        leverObj.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player" && !playing)
        {
            playing = true;
            misterDialogue = GameObject.FindGameObjectWithTag("MainManager").GetComponent<MisterDialogue>();
            storyManager = GameObject.FindGameObjectWithTag("MainManager").GetComponent<StoryManager>();
            StartCoroutine(showDialog());
        }
    }

    IEnumerator showDialog()
    {
        yield return new WaitForSeconds(6);
        misterDialogue.StartDialogue(lineLib.linesObjStage7.lines);
        storyManager.Progress();
        leverObj.SetActive(true);
    }
}
