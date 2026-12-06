using System.Collections;
using UnityEngine;

public class BarierTriggerDia : MonoBehaviour
{
    public LineLib lineLib;
    MisterDialogue misterDialogue;
    StoryManager storyManager;
    public GameObject leverObj;
    public GameObject physicalWall;

    bool playing = false;

    void Start()
    {
        leverObj.SetActive(false);
        if (GameObject.FindGameObjectWithTag("GameStateManager").GetComponent<GameStateManager>().disableInvisBarier)
        {
            Destroy(physicalWall);
            Destroy(this.gameObject);
        }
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
        leverObj.SetActive(true);
    }
}
