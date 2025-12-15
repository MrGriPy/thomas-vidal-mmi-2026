using System;
using UnityEngine;
using UnityEngine.Assertions;

public class ItemController : TriggerController
{
    private static readonly int INVALID_ID = 0;

    [SerializeField] private GameObject m_Item;

    public int UniqueID { get; private set; } = INVALID_ID;

    private void Awake()
    {
        Assert.IsNotNull(m_Item, "ItemController : Assigne l'objet visuel dans le champ 'm_Item' !");

        UniqueID = m_Item.GetInstanceID();
    }

    protected override void Interact()
    {
        // On appelle la méthode de ramassage
        PickItem();

        // On empêche de réagir à nouveau (déjà géré dans PickItem via DisableInteraction, mais double sécurité ici)
        CanInteract = false;
    }

    public void PickItem()
    {   
        // On stocke la clé dans l'inventaire :
        if (InventorySystem.Instance != null)
        {
            InventorySystem.Instance.StoreItem(UniqueID);
            Debug.Log($"Objet ramassé ! ID : {UniqueID}");
        }

        // On désactive l'interaction
        DisableInteraction();

        // On désactive l'objet visuel
        if (m_Item != null)
        {
            m_Item.SetActive(false);
        }
    }
}