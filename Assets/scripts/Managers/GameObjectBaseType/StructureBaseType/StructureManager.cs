using Unity.VisualScripting;
using UnityEngine;

public class StructureManager : GameObjectBaseType
{
    private StaticCargoSystem staticCargoSystem;

    public StaticCargoSystem StaticCargoSystem { get { return staticCargoSystem; } }

    void Start()
    {
        GameObjectBaseAwake();
        staticCargoSystem = GetComponent<StaticCargoSystem>();
    }
}
