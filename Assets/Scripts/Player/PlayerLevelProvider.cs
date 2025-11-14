// Assets/Scripts/Player/PlayerLevelProvider.cs
using UnityEngine;

public class PlayerLevelProvider : MonoBehaviour
{
    public int currentLevel = 1;
    public System.Action<int> OnLevelChanged;

    public void SetLevel(int lv)
    {
        if (lv == currentLevel) return;
        currentLevel = Mathf.Max(1, lv);
        OnLevelChanged?.Invoke(currentLevel);
    }
}
