using System.Collections.Generic;
using UnityEngine;

public class TempQuestSystem : MonoBehaviour
{
    [SerializeField] private TempQuest activeQuest;
    private TempQuestUI tempQuestUI;
    public TempQuest ActiveQuest { get { return activeQuest; } set { activeQuest = value; } }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        tempQuestUI = GetComponentInChildren<TempQuestUI>();
        if (activeQuest)
        {
            ActivateQuest(activeQuest);
            activeQuest.TempQuestSystem = this;
        }
    }
    public void ActivateQuest(TempQuest quest)
    {
        quest.StartQuest();
    }
    public void DeactivateQuest()
    {
        activeQuest = null;
    }
}