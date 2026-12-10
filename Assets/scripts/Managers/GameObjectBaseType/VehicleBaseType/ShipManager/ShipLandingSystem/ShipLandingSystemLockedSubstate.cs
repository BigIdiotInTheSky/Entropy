using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Animations;

public class ShipLandingSystemLockedSubstate : ShipLandingSystemBaseSubstate
{
    public ShipLandingSystemLockedSubstate(ShipLandingSystemDownState shipLandingSystemDownState) : base (shipLandingSystemDownState) {}
    public override void EnterState()
    {
        Debug.Log("Gear locked");
        Lock();
    }
    private void Lock()
    {
        shipLandingSystemDownState.ShipLandingSystem.transform.position = shipLandingSystemDownState.ShipLandingSystem.PadMarker.position;
        shipLandingSystemDownState.ShipLandingSystem.transform.rotation = shipLandingSystemDownState.ShipLandingSystem.PadMarker.rotation;
        shipLandingSystemDownState.ShipLandingSystem.Rigidbody.detectCollisions = false;
        shipLandingSystemDownState.ShipLandingSystem.Rigidbody.constraints = RigidbodyConstraints.FreezeAll;
        shipLandingSystemDownState.ShipLandingSystem.transform.SetParent(shipLandingSystemDownState.ShipLandingSystem.PadMarker);
    }
}