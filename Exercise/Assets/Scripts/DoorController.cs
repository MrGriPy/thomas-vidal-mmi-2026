using UnityEngine;

public class DoorController : TriggerController
{
    private static readonly string IS_OPEN_PARAMETER = "Knock Knock";

    [Header("Réglages")]
    [Tooltip("Si coché, la touche E ne doit PAS marcher.")]
    [SerializeField] private bool m_RequiresVoiceOnly = false;

    [Header("Références")]
    [SerializeField] private Animator m_Animator;
    [SerializeField] private ItemController m_ItemController;

    protected override void Interact()
    {
        // MOUCHARD 1 : On vérifie l'état de la case à cocher au moment du clic
        Debug.Log($"[DoorDebug] Interact pressé. La case VoiceOnly est : {m_RequiresVoiceOnly}");

        if (m_RequiresVoiceOnly)
        {            
            // Sécurité pour éviter le crash si UISystem n'est pas là
            if (UISystem.Instance != null)
            {
                UISystem.Instance.ShowPlayerWarning("Pas de poignée... Ouvre !");
            }
            return; // STOP ICI
        }

        Debug.Log("[DoorDebug] Autorisation manuelle accordée. Je vérifie la clé...");

        if (TryOpenDoorWithKey())
        {
            DisableInteraction();
        }
    }

    private bool TryOpenDoorWithKey()
    {
        // ... (Le reste du code reste identique) ...
        if (m_ItemController != null)
        {
            if (InventorySystem.Instance != null && !InventorySystem.Instance.HasItem(m_ItemController.UniqueID))
            {
                if(UISystem.Instance != null) UISystem.Instance.ShowPlayerWarning("Verrouillé. Il faut la clé.");
                return false;
            }
        }
        OpenDoorLogic();
        return true;
    }

    // ... (Garde tes méthodes SetDoorByVoice, OpenDoorLogic, etc.) ...
    public void SetDoorByVoice(bool open)
    {
        Debug.Log($"J'ai entendu : {(open ? "Ouvre" : "Ferme")}");
        if (open) OpenDoorLogic();
        else CloseDoorLogic();
    }

    private void OpenDoorLogic()
    {
        if(m_Animator) m_Animator.SetBool(IS_OPEN_PARAMETER, true);
        DisableInteraction();
    }

    private void CloseDoorLogic()
    {
        if(m_Animator) m_Animator.SetBool(IS_OPEN_PARAMETER, false);
        CanInteract = true;
    }
}