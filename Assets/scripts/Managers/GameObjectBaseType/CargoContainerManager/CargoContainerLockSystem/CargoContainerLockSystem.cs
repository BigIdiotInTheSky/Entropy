using UnityEngine;

public class CargoContainerLockSystem : MonoBehaviour
{
    private CargoContainerLockSystemStateManager cargoContainerLockSystemStateManager;
    private CargoSystemBaseType cargoSystemBaseType;
    private BoxCollider containerCollider;
    private Rigidbody rigidbody;
    private CargoContainerManager cargoContainerManager;
    
    public CargoContainerLockSystemStateManager CargoContainerLockSystemStateManager { get { return cargoContainerLockSystemStateManager; } }
    public CargoSystemBaseType CargoSystemBaseType { get { return cargoSystemBaseType; } set { cargoSystemBaseType = value; } }
    public BoxCollider ContainerCollider { get { return containerCollider; } }
    public Rigidbody Rigidbody { get { return rigidbody; } }
    public CargoContainerManager CargoContainerManager { get { return cargoContainerManager; } }

    void Awake()
    {
        cargoContainerManager = GetComponent<CargoContainerManager>();
        rigidbody = GetComponent<Rigidbody>();
        containerCollider = GetComponent<BoxCollider>();
        if (!containerCollider) { throw new System.Exception("collider not found"); }
        cargoContainerLockSystemStateManager = new CargoContainerLockSystemStateManager(this);
    }
}
