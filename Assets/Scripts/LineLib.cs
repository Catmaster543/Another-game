using UnityEngine;

public class LineLib : MonoBehaviour
{
    public LineObj linesObjStage2;
    public LineObj linesObjStage3;
    public LineObj linesObjStage4;
    public LineObj linesObjStage5;
    public LineObj linesObjStage6;
    public LineObj linesObjStage7;
    public LineObj linesObjStage8;
    void Awake()
    {
        GameObject.FindGameObjectWithTag("MainManager").GetComponent<StoryManager>().lineLib = this;
        GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>().lineLib = this;
    }
}
