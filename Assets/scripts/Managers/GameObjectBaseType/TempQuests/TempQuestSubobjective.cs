using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(fileName = "TempQuestObj", menuName = "Scriptable Objects/Quests/TempQuestSubObjective")]
public class TempQuestSubobjective : ScriptableObject
{
    [SerializeField] private string subobjective;
    private int tasksComplete;
    private TempQuest tempQuest;
    // list of sub objective objects, add thenselves to list on start only works for containers now but will be abstracted
    private List<CargoContainerQuestObjectInterface> cargoContainerQuestObjectInterfaces;
    public List<CargoContainerQuestObjectInterface> CargoContainerQuestObjectInterfaces { get { return cargoContainerQuestObjectInterfaces; } set { cargoContainerQuestObjectInterfaces = value; } }
    public TempQuest TempQuest { get { return tempQuest; } set { tempQuest = value; } }
    void OnEnable()
    {
        Debug.Log(cargoContainerQuestObjectInterfaces.Count);
        cargoContainerQuestObjectInterfaces.Clear();
        Debug.Log(cargoContainerQuestObjectInterfaces.Count);
    }
    public void BeginSubObjective()
    {
        tasksComplete = 0;
    }
    public void UpdateSubObjective()
    {
        tasksComplete++;
        Debug.Log("task "+tasksComplete+" / "+cargoContainerQuestObjectInterfaces.Count+" completed");
        if (cargoContainerQuestObjectInterfaces.Count == tasksComplete)
        {
            CompleteSubObjective();
        }
    }
    public void CompleteSubObjective()
    {
        tempQuest.UpdateQuest();
    }
}
