using UnityEngine;

public class CargoContainerManager : GameObjectBaseType
{
    private CargoContainerLockSystem cargoContainerLockSystem;
    private CargoContainerQuestObjectInterface cargoContainerQuestObjectInterface;
    public CargoContainerLockSystem CargoContainerLockSystem { get { return cargoContainerLockSystem; } }
    public CargoContainerQuestObjectInterface CargoContainerQuestObjectInterface { get { return cargoContainerQuestObjectInterface; } }
    void Awake()
    {
        cargoContainerLockSystem = GetComponent<CargoContainerLockSystem>();
        cargoContainerQuestObjectInterface = GetComponent<CargoContainerQuestObjectInterface>();
    }
}
