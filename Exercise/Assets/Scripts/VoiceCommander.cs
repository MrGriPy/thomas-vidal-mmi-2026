using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class VoiceCommander : MonoBehaviour
{
    [Header("La Porte")]
    // MODIFICATION ICI : On veut le Script, pas l'Animator
    [SerializeField] private DoorController m_DoorController; 

    [Header("Les Plateformes")]
    [SerializeField] private Animator[] m_PlatformAnimators; 

    private KeywordRecognizer m_KeywordRecognizer;
    private Dictionary<string, System.Action> m_Keywords = new Dictionary<string, System.Action>();

    void Start()
    {
        // --- COMMANDES PORTE (Via le Controller) ---
        m_Keywords.Add("ouvre", () => 
        {
            Debug.Log("J'ai entendu : Ouvre");
            // La voix agit comme un "Passe-Partout", elle ne vérifie pas la clé !
            if(m_DoorController != null) m_DoorController.SetDoorByVoice(true);
        });

        m_Keywords.Add("ferme", () => 
        {
            Debug.Log("J'ai entendu : Ferme");
            if(m_DoorController != null) m_DoorController.SetDoorByVoice(false);
        });

        // --- COMMANDES PLATEFORMES (Reste inchangé) ---
        m_Keywords.Add("monte", () => 
        {
            Debug.Log("J'ai entendu : Monte");
            MoveAllPlatforms("Up");
        });

        m_Keywords.Add("descend", () => 
        {
            Debug.Log("J'ai entendu : Descend");
            MoveAllPlatforms("Down");
        });

        m_KeywordRecognizer = new KeywordRecognizer(m_Keywords.Keys.ToArray());
        m_KeywordRecognizer.OnPhraseRecognized += OnKeywordsRecognized;
        m_KeywordRecognizer.Start();
    }

    private void OnKeywordsRecognized(PhraseRecognizedEventArgs args)
    {
        if (m_Keywords.TryGetValue(args.text, out System.Action keywordAction))
        {
            keywordAction.Invoke();
        }
    }

    private void MoveAllPlatforms(string triggerName)
    {
        foreach (Animator platform in m_PlatformAnimators)
        {
            if (platform != null) platform.SetTrigger(triggerName);
        }
    }
}