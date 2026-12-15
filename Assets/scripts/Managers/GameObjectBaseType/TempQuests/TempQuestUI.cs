using TMPro;
using UnityEngine;

public class TempQuestUI : MonoBehaviour
{
    private TMP_Text text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<TMP_Text>();
        text.text = "";
    }
    public void Activate(TempQuest tempQuest)
    {
        
    }
    public void UpdateQuestUI()
    {

    }
}
