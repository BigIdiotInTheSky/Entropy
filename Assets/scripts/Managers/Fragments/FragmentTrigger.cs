using System;
using System.ComponentModel;
using UnityEngine;

public class FragmentTrigger : MonoBehaviour
{
    [SerializeField] private Fragment fragment;
    [SerializeField] private FragmentUI fragmentUI;
    private CargoContainerManager cargoContainerManager;

    public FragmentUI FragmentUI { get { return fragmentUI; } }
    void Start()
    {
        fragment.FragmentTriggered = false;
        cargoContainerManager = GetComponent<CargoContainerManager>();
    }
    public void TriggerFragment()
    {
        ShipManager shipManager = cargoContainerManager.CargoContainerLockSystem.CargoSystemBaseType.GetComponent<ShipManager>();
        fragmentUI = shipManager.FragmentUI;
        fragmentUI.Fragment = fragment;
        if (!fragment.FragmentTriggered)
        {
            fragment.FragmentTriggered = true;
            fragmentUI.DisplayFragment();
        }
    }
}
