using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CargoContainerQuestObjectInterface : MonoBehaviour
{
    [SerializeField] private TempQuest tempQuest;
    [SerializeField] private TempQuestSubobjective tempQuestSubobjective;
    [SerializeField] private TempQuestObjectDestination tempQuestObjectDestination;
    private CargoContainerManager cargoContainerManager;
    private bool delivered;

    public TempQuest TempQuest { get { return tempQuest; } }
    public TempQuestSubobjective TempQuestSubobjective { get { return  tempQuestSubobjective; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        delivered = false;
        cargoContainerManager = GetComponent<CargoContainerManager>();
        if (!cargoContainerManager) { throw new Exception("manager not found!"); }
        Debug.Log("added");
        tempQuestSubobjective.CargoContainerQuestObjectInterfaces.Add(this);
        Debug.Log(tempQuestSubobjective.CargoContainerQuestObjectInterfaces.Count);
    }
    // called when the container is locked to a grid
    public void LockTriggered()
    {
        FragmentTrigger fragmentTrigger = GetComponent<FragmentTrigger>();
        if(cargoContainerManager.CargoContainerLockSystem.CargoSystemBaseType.tag == "ship" && fragmentTrigger)
        {
            fragmentTrigger.TriggerFragment();
        } 
        if (cargoContainerManager.CargoContainerLockSystem.CargoSystemBaseType.GameObjectBaseType.TempQuestObjectDestination)
        {
            Debug.Log(cargoContainerManager.CargoContainerLockSystem.CargoSystemBaseType.GameObjectBaseType.TempQuestObjectDestination);
            Debug.Log(tempQuestObjectDestination);
            if (tempQuestObjectDestination == cargoContainerManager.CargoContainerLockSystem.CargoSystemBaseType.GameObjectBaseType.TempQuestObjectDestination && delivered == false)
            {
                delivered = true;
                tempQuestSubobjective.UpdateSubObjective();
            }
        }
    }
}
