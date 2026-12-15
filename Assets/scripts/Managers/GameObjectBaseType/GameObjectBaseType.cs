using UnityEngine;

public abstract class GameObjectBaseType : MonoBehaviour
{
    protected TempQuestObjectDestination tempQuestObjectDestination;
    public TempQuestObjectDestination TempQuestObjectDestination { get { return tempQuestObjectDestination; } }
    
    protected void GameObjectBaseAwake()
    {
        tempQuestObjectDestination = GetComponent<TempQuestObjectDestination>();
    }

}
