using UnityEngine;
using UnityEditor;
using UnityEngine.Animations;
using System.Collections.Generic;
using System;
using System.Reflection;
public class ShipLandingSystem : MonoBehaviour
{
    [SerializeField] private List<BoxCollider> gearColliders;
    [SerializeField] private Transform padMarker;

    private Animator animator;
    private ShipLandingSystemStateManager shipLandingSystemStateManager;
    private bool padContact;
    private ShipManager shipManager;
    private Collider padCollider;
    private Rigidbody rigidbody;
    // the attached game object manager
    private GameObjectBaseType gameObjectBaseType;

    public Animator Animator { get { return animator; } }
    public bool PadContact { get { return padContact; } }
    public ShipLandingSystemStateManager ShipLandingSystemStateManager { get { return shipLandingSystemStateManager; } }
    public ShipManager ShipManager { get { return shipManager; } }
    public Collider PadCollider { get { return padCollider; } }
    public List<BoxCollider> GearColliders { get { return gearColliders; } }
    public Rigidbody Rigidbody { get { return rigidbody; } }
    public Transform PadMarker { get { return padMarker; } set { padMarker = value; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shipManager = GetComponent<ShipManager>();
        animator = GetComponent<Animator>();
        rigidbody = GetComponent<Rigidbody>();
        padContact = true;
        shipLandingSystemStateManager = new ShipLandingSystemStateManager(this);
        gameObjectBaseType = padMarker.gameObject.transform.parent.GetComponentInParent<GameObjectBaseType>();
        if (!gameObjectBaseType) { throw new Exception("manager not found!"); }
        SetPose();
    }
    private void SetPose()
    {
        AnimationClip[] animationClips = AnimationUtility.GetAnimationClips(gameObject);
        AnimationClip gearDownClip = GetClip(animationClips, "GearDown");
        AnimationClip idleClip = GetClip(animationClips, "Scene");
        AnimationUtility.SetAdditiveReferencePose(idleClip, gearDownClip, 0);

        AnimationClip gearUpClip = GetClip(animationClips, "GearUp");
        AnimationUtility.SetAdditiveReferencePose(gearUpClip, gearDownClip, 0);

        AnimationUtility.SetAdditiveReferencePose(gearDownClip, gearDownClip, 0);
    }

    private AnimationClip GetClip(AnimationClip[] animationClips, string name)
    {
        for (int i = 0; i < animationClips.Length; i++)
        {
            AnimationClip currentClip = animationClips[i];
            if (currentClip.name.Contains(name)) { return currentClip; }
            // Debug.Log(currentClip.name+" "+name);             
        }
        throw new Exception("Not found");
    }
    void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.tag == "pad collider")
        {
            gameObjectBaseType = collider.gameObject.GetComponentInParent<GameObjectBaseType>();
            if (!gameObjectBaseType) { throw new Exception("manager not found!"); }
            padMarker = collider.gameObject.transform.Find("PadMarker").transform;
            Debug.Log(padMarker);
            padContact = true;
            padCollider = collider;
            Debug.Log("(L) to lock");
        }
    }
}