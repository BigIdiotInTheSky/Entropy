using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "TempQuest", menuName = "Scriptable Objects/TempQuest")]
public class TempQuest : ScriptableObject
{
    [SerializeField] private string questName;
    [SerializeField] private List<string> questDialouge; 
    [SerializeField] private List<TempQuestObj> questObects;
    
}
