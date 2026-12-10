using System;
using System.Diagnostics;
using UnityEngine;

public abstract class VehicleBaseType : GameObjectBaseType
{
    protected VehicleCargoSystem vehicleCargoSystem;
    protected VehicleCargoTransferSystem vehicleCargoTransferSystem;

    public VehicleCargoSystem VehicleCargoSystem { get { return vehicleCargoSystem; } }
    public VehicleCargoTransferSystem VehicleCargoTransferSystem { get { return vehicleCargoTransferSystem; } }

    protected void BaseAwake()
    {
        vehicleCargoSystem = gameObject.GetComponent<VehicleCargoSystem>();
        UnityEngine.Debug.Log(vehicleCargoSystem);
        vehicleCargoTransferSystem = GetComponent<VehicleCargoTransferSystem>();
    }
}
