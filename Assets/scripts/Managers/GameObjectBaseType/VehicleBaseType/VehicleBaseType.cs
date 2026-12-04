using System;
using UnityEngine;

public abstract class VehicleBaseType : GameObjectBaseType
{
    private VehicleCargoSystem vehicleCargoSystem;
    private VehicleCargoTransferSystem vehicleCargoTransferSystem;

    public VehicleCargoSystem VehicleCargoSystem { get { return vehicleCargoSystem; } }
    public VehicleCargoTransferSystem VehicleCargoTransferSystem { get { return vehicleCargoTransferSystem; } }

    void Start()
    {
        vehicleCargoSystem = GetComponent<VehicleCargoSystem>();
        vehicleCargoTransferSystem = GetComponent<VehicleCargoTransferSystem>();
    }
}
