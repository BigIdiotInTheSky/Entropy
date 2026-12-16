using System.Collections.Generic;
using UnityEngine;

public class TempQuestSystem : MonoBehaviour
{
    [SerializeField] private TempQuest activeQuest;
    [SerializeField] private TempQuestUI tempQuestUI;
    public TempQuest ActiveQuest { get { return activeQuest; } set { activeQuest = value; } }
    public TempQuestUI TempQuestUI { get { return tempQuestUI; } }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        tempQuestUI.TempQuest = activeQuest;
        ActivateQuest(activeQuest);
        activeQuest.TempQuestSystem = this;
    }
    public void ActivateQuest(TempQuest quest)
    {
        quest.StartQuest();
    }
}