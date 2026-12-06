using UnityEngine;

public class LineLib : MonoBehaviour
{
    public LineObj linesObjStage2; //Main world
    public LineObj linesObjStage3; //Main world
    public LineObj linesObjStage4; //Main world
    public LineObj linesObjStage5; //Main world
    public LineObj linesObjStage6; //Console world
    public LineObj linesObjStage7; //Console world
    public LineObj linesObjStage8; //Console world
    public LineObj linesObjStage9; //Main world
    public LineObj linesObjStage10; //Main world
    void Awake()
    {
        GameObject.FindGameObjectWithTag("MainManager").GetComponent<StoryManager>().lineLib = this;
        GameObject.FindGameObjectWithTag("UIManager").GetComponent<UIManager>().lineLib = this;
    }
}
