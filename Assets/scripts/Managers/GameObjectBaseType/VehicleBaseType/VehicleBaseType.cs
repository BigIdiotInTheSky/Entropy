using System;
using System.Diagnostics;
using UnityEngine;

public abstract class VehicleBaseType : GameObjectBaseType
{
    protected VehicleCargoSystem vehicleCargoSystem;
    protected VehicleCargoTransferSystem vehicleCargoTransferSystem;

    public VehicleCargoSystem VehicleCargoSystem { get { return vehicleCargoSystem; } }
    public VehicleCargoTransferSystem VehicleCargoTransferSystem { get { return vehicleCargoTransferSystem; } }

    protected void VehicleBaseAwake()
    {
        GameObjectBaseAwake();
        vehicleCargoSystem = GetComponent<VehicleCargoSystem>();
        vehicleCargoTransferSystem = GetComponent<VehicleCargoTransferSystem>();
    }
}
