using UnityEngine;
using UnityEngine.UIElements.Experimental;

[CreateAssetMenu(fileName = "Fragment", menuName = "Scriptable Objects/Fragment")]
public class Fragment : ScriptableObject
{
    [SerializeField] private string fragmentName;
    [SerializeField] private string fragmentText;
    private bool fragmentTriggered;
    public string FragmentName { get { return fragmentName; } }
    public string FragmentText { get { return fragmentText; } }
    public bool FragmentTriggered { get { return fragmentTriggered; } set { fragmentTriggered = value; } }
}
