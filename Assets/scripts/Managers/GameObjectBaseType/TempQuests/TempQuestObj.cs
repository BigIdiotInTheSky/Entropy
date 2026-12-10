using System.Collections.Generic;
using UnityEngine;

public class TempQuestObj : MonoBehaviour
{
    // list of quests the game object is attached to
    [SerializeField] private List<TempQuest> tempQuests;
    // [SerializeField] private List
    public List<TempQuest> TempQuests { get { return tempQuests; } set {tempQuests = value; } }
}
