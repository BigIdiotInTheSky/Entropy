using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerShipControlType : ShipControlBaseType
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference rotate;
    [SerializeField] private InputActionReference toggleThrust;
    [SerializeField] private InputActionReference toggleVTOL;
    [SerializeField] private InputActionReference toggleGear;
    [SerializeField] private InputActionReference toggleGearLock;
    [SerializeField] private InputActionReference acknowledge;
    
    //cargo actions should be abstracted to playervehiclecontroltype
    [SerializeField] private InputActionReference releaseCargo;
    [SerializeField] private InputActionReference transferCargo;
    private ShipControlSystem shipControlSystem;
    void OnEnable()
    {
        move.action.Enable();
        rotate.action.Enable();
        toggleThrust.action.Enable();
        toggleVTOL.action.Enable();
        toggleGear.action.Enable();
        toggleGearLock.action.Enable();
        releaseCargo.action.Enable();
        transferCargo.action.Enable();
        acknowledge.action.Enable();
    }
    void OnDisable()
    {
        move.action.Disable();
        rotate.action.Disable();
        toggleThrust.action.Disable();
        toggleVTOL.action.Disable();
        toggleGear.action.Disable();
        toggleGearLock.action.Disable();
        releaseCargo.action.Disable();
        transferCargo.action.Disable();
        acknowledge.action.Disable();
    }
    void Start()
    {
        toggleThrust.action.performed += ToggleThrustPerformed;
        toggleVTOL.action.performed += ToggleVTOLPerformed;
        toggleGear.action.performed += ToggleGearPerformed;
        toggleGearLock.action.performed += ToggleGearLockPerformed;
        releaseCargo.action.performed += ReleaseCargoPerformed;
        transferCargo.action.performed += TransferCargoPerformed;
        acknowledge.action.performed += AcknowledgePerformed;

        shipControlSystem = GetComponent<ShipControlSystem>();
    }
    void Update()
    {
        moveOutput = move.action.ReadValue<Vector3>();
        rotateOutput = rotate.action.ReadValue<Vector3>();
    }
    void ToggleThrustPerformed(InputAction.CallbackContext context)
    {
        shipControlSystem.ShipManager.ShipMovementSystem.SMSStateManager.ToggleOnOff();
    }
    void ToggleVTOLPerformed(InputAction.CallbackContext context)
    {
        shipControlSystem.ShipManager.ShipVTOLSystem.ShipVTOLSystemStateManager.ToggleVTOLUpDown();
    }
    void ToggleGearPerformed(InputAction.CallbackContext context)
    {
        // Debug.Log(shipControlSystem.ShipManager.ShipLandingSystem);
        shipControlSystem.ShipManager.ShipLandingSystem.ShipLandingSystemStateManager.ToggleGearUpDown();
    }
    void ToggleGearLockPerformed(InputAction.CallbackContext context)
    {
        shipControlSystem.ShipManager.ShipLandingSystem.ShipLandingSystemStateManager.ToggleGearLock();
    }
    void ReleaseCargoPerformed(InputAction.CallbackContext context)
    {
        if (shipControlSystem.ShipManager.VehicleCargoTransferSystem)
        {
            shipControlSystem.ShipManager.VehicleCargoTransferSystem.ReleaseCargo();
        }
        else { Debug.Log("transfer system required to release cargo"); }
    }
    void TransferCargoPerformed(InputAction.CallbackContext context)
    {
        if (shipControlSystem.ShipManager.VehicleCargoTransferSystem)
        {
            shipControlSystem.ShipManager.VehicleCargoTransferSystem.TransferCargo();
        }
        else { Debug.Log("transfer system required to transfer cargo"); }
    }
    void AcknowledgePerformed(InputAction.CallbackContext context)
    {
        FragmentUI fragmentUI = GetComponentInChildren<FragmentUI>();
        fragmentUI.CloseFragment();
    }
}
