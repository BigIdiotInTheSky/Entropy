using TMPro;
using UnityEngine;

public class TempQuestUI : MonoBehaviour
{
    private TMP_Text text;
    private TempQuest tempQuest;
    
    public TempQuest TempQuest { get { return tempQuest; } set { tempQuest = value; } }
    void Start()
    {
        text = GetComponent<TMP_Text>();
    }
    void Update()
    {
        string s;
        if (!tempQuest.TempQuestSystem.ActiveQuest.Complete)
        {
            TempQuestSubobjective tempQuestSubobjective = tempQuest.QuestSubobjectives[tempQuest.SubObjectivesCompleted];
            s = "TRACKED: "+tempQuest.QuestName+"\n\nOBJECTIVE: "+tempQuest.QuestObjective+"\n\n"+tempQuestSubobjective.Subobjective+"\n\n"+tempQuestSubobjective.TasksComplete+" / "+tempQuestSubobjective.CargoContainerQuestObjectInterfaces.Count;
        }
        else { s = "OBJECTIVE COMPLETE";}
        text.text = s;
    }
}
