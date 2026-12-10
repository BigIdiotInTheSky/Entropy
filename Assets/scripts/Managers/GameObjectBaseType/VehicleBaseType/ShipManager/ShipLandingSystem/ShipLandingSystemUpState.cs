using UnityEngine;

public class ShipLandingSystemUpState : ShipLandingSystemBaseState
{
    public ShipLandingSystemUpState (ShipLandingSystem shipLandingSystem) : base (shipLandingSystem) {}
    public override void EnterState()
    {
        ToggleGearAnims();
        ToggleGearCollision(false);
        // shipLandingSystem.ShipManager.Rigidbody.maxLinearVelocity = shipLandingSystem.ShipManager.ShipProfile.MaxLinearVelocity;

    }
    public override void InitState()
    {
        ToggleGearCollision(true);
    }
}
