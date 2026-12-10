using System.Collections.Generic;
using UnityEngine;

public class TempQuestSystem : MonoBehaviour
{
    [SerializeField] private List<TempQuest> quests;
    
    public List<TempQuest> Quests { get { return quests; } set { quests = value; } }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
