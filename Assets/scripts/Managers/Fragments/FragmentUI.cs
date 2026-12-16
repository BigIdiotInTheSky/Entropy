using TMPro;
using UnityEngine;

public class FragmentUI : MonoBehaviour
{
    private TMP_Text text;
    private Fragment fragment;

    public Fragment Fragment { get { return fragment; } set { fragment = value; } }
    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = "";
    }

    public void DisplayFragment()
    {
        text.text = fragment.FragmentName+"\n"+fragment.FragmentText;
    }

    public void CloseFragment()
    {
        text.text = "";
    }
}
