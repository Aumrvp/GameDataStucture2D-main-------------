// Assets/Scripts/NPC/NPCInteraction.cs
using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    public string interactHint = "Press E to talk";
    public System.Action OnConversationClosed;

    bool talking = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (!talking) { talking = true; /* เปิด UI สนทนา */ }
            else { talking = false; OnConversationClosed?.Invoke(); /* ปิด UI สนทนา */ }
        }
    }
}
