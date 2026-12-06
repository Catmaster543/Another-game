using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class StoryManager : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Stage[] stages;
    [SerializeField] private Player player;
    [SerializeField] private UIManager uiManager;
    [SerializeField] private MisterDialogue misterDialogue;
    [SerializeField] public LineLib lineLib;

    [Header("Shared References")]
    public int progress { get; private set; } = -1;
    public static StoryManager Instance { get; private set; }

    public GameObject playerPrefab;
    public Transform playerSpawn;

    [System.Serializable]
    public class Stage
    {
        public string name;
        public UnityEvent method;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        player = Instantiate(playerPrefab, playerSpawn.transform.position, Quaternion.identity).GetComponent<Player>();
        player.uiManager = uiManager;
    }

    public void ReBindReferences()
    {
        uiManager.uniAnimator = GameObject.FindGameObjectWithTag("UniCanvas").GetComponent<Animator>();
        uiManager.objectiveText = GameObject.FindGameObjectWithTag("ObjectiveText").GetComponent<TextMeshProUGUI>();
        uiManager.objectiveAnimator = GameObject.FindGameObjectWithTag("ObjectiveText").GetComponent<Animator>();
    }

    public void Progress()
    {
        Debug.Log("Progressing..");
        progress++;
        player.stage = progress;
        if (progress <= stages.Length)
        {
            stages[progress].method.Invoke();
        }
    }

    public IEnumerator UpdateObjective(string text)
    {
        yield return new WaitForSeconds(0.1f);
        uiManager.objectiveAnimator.SetTrigger("Highlight");
        yield return new WaitForSeconds(0.2f);
        uiManager.objectiveText.text = $"● {text}";
    }

    #region Story specific voids
    public void Stage1()
    {
        uiManager.uniAnimator.SetTrigger("ExitML");
        StartCoroutine(UpdateObjective("Take a look around."));
        StartCoroutine(WaitForLookingAround());
    }

    public IEnumerator WaitForLookingAround()
    {
        yield return new WaitForSeconds(15);
        misterDialogue.StartDialogue(lineLib.linesObjStage2.lines);
    }

    public IEnumerator WaitForStage3()
    {
        yield return new WaitForSeconds(2f);
        misterDialogue.StartDialogue(lineLib.linesObjStage3.lines);
    }

    public void Stage2()
    {
        StartCoroutine(UpdateObjective("Try to use the PC while holding something blue"));
    }


    public void Stage3()
    {
        StartCoroutine(WaitForStage3());
    }

    public void Stage3_1()
    {
        StartCoroutine(UpdateObjective("Clean up the marbles to the bin."));
    }

    public void Stage4()
    {
        misterDialogue.StartDialogue(lineLib.linesObjStage4.lines);
    }

    public void Stage4_1()
    {
        StartCoroutine(UpdateObjective("Pick up the strange device."));
    }

    public void Stage5()
    {
        misterDialogue.StartDialogue(lineLib.linesObjStage5.lines);
    }

    public void Stage5_1()
    {
        StartCoroutine(UpdateObjective("Press F to enter the Console World."));
    }

    public void Stage6()
    {
        StartCoroutine(UpdateObjective("Find a way out of this place."));
    }

    public void Stage7()
    {
        StartCoroutine(UpdateObjective("Walk back and see what you might have missed."));
    }

    public void Stage8()
    {
        player.consoleUnlocked = true;
        StartCoroutine(UpdateObjective("Try to return using the console device."));
    }

    public void Stage9()
    {
        StartCoroutine(UpdateObjective("Look around for things to break."));
    }

    public void Stage10()
    {
        StartCoroutine(UpdateObjective("Grab the apple and try to travel to the other world."));
        player.gameStateManager.disableInvisBarier = true;
        player.consoleUnlocked = true;
    }

    public void Stage11()
    {
        StartCoroutine(UpdateObjective("End of the game so far, congrats!"));
    }
    #endregion
}
