using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TempQuest", menuName = "Scriptable Objects/Quests/TempQuest")]
public class TempQuest : ScriptableObject
{
    [SerializeField] private string questName;
    [SerializeField] private string questObjective;
    [SerializeField] private List<TempQuestSubobjective> questSubobjectives;
    private int subObjectivesCompleted;
    private TempQuestSystem tempQuestSystem;
    private bool complete;
    // dialouge triggers on called function

    public string QuestName { get { return questName; } }
    public string QuestObjective { get { return questObjective; } }
    public List<TempQuestSubobjective> QuestSubobjectives { get { return questSubobjectives; } }
    public int SubObjectivesCompleted { get { return subObjectivesCompleted; } }
    public TempQuestSystem TempQuestSystem { get { return tempQuestSystem; } set { tempQuestSystem = value; } }
    public bool Complete { get { return complete; } }

    // called on quest activation
    public void StartQuest()
    {
        complete = false;
        subObjectivesCompleted = 0;
        if (questSubobjectives.Count != 0) 
        { 
            for (int i = 0; i < questSubobjectives.Count; i++)
            {
                questSubobjectives[i].TempQuest = this;
            }
            questSubobjectives[0].BeginSubObjective();
            Debug.Log("quest started"); 
        }
        else { throw new System.Exception("no sub objectives!"); }
    }

    // called when a subobjective is completed
    public void UpdateQuest()
    {
        subObjectivesCompleted++;
        Debug.Log("subobjective "+subObjectivesCompleted+" / "+questSubobjectives.Count+" completed");
        if (subObjectivesCompleted == questSubobjectives.Count)
        {
            CompleteQuest();
        }
    }

    // called on completion of all sub objectives
    public void CompleteQuest()
    {
        complete = true;
        Debug.Log("quest complete!");
    }
}
