using System;
using UnityEngine;

public class VehicleCargoTransferSystem : MonoBehaviour
{
    private bool inTransferZone;
    private VehicleCargoSystem vehicleCargoSystem;
    private CargoSystemBaseType targetCargoSystem;
    private Rigidbody rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        VehicleBaseType vehicleBaseType = GetComponent<VehicleBaseType>();
        rigidbody = GetComponent<Rigidbody>();
        if (!vehicleBaseType) { throw new Exception("transfer system only supports vehicles :("); }
        vehicleCargoSystem = vehicleBaseType.VehicleCargoSystem;
        if (!vehicleCargoSystem) { throw new Exception("vehicle cargo system not found :("); }
    }
    public void TransferCargo()
    {
        if (inTransferZone == true)
        {
            if (vehicleCargoSystem.CargoCapacity != vehicleCargoSystem.CargoCount)
            {
                for (int i = vehicleCargoSystem.CargoCount; i < vehicleCargoSystem.CargoCapacity && (targetCargoSystem.CargoCount != 0); i++)
                {
                    CargoContainerLockSystem cargoContainerLockSystem = targetCargoSystem.RemoveContainerFromGrid();
                    vehicleCargoSystem.AddContainerToGrid(cargoContainerLockSystem);
                }
            }
            else if (targetCargoSystem.CargoCapacity != targetCargoSystem.CargoCount)
            {
                for (int i = targetCargoSystem.CargoCount; i < targetCargoSystem.CargoCapacity && (vehicleCargoSystem.CargoCount != 0); i++)
                {
                    CargoContainerLockSystem cargoContainerLockSystem = vehicleCargoSystem.RemoveContainerFromGrid();
                    targetCargoSystem.AddContainerToGrid(cargoContainerLockSystem);
                }   
            }
            else { Debug.Log("both grids are full!"); }
        }
        else
        {
            Debug.Log("must be above cargo pad to transfer cargo!");
        }
    }

    // releases ALL cargo
    public void ReleaseCargo()
    {
        for (int i = vehicleCargoSystem.CargoCount; i > 0; i--)
        {
            vehicleCargoSystem.RemoveContainerFromGrid();
        }
    }

    void OnTriggerStay(Collider collider)
    {
        targetCargoSystem = collider.GetComponent<CargoSystemBaseType>();
        if(targetCargoSystem && Math.Round(rigidbody.linearVelocity.magnitude) < 5)
        {
            inTransferZone = true;
        }
        else
        {
            inTransferZone = false;
        }
    }
}
