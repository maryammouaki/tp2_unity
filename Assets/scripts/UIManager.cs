using UnityEngine;
using TMPro;

/// <summary>
/// SCRIPT 3 : Gestionnaire d'Interface Utilisateur
/// 
/// Ce que fait ce script :
/// 1. Écoute les événements IA (résultat prêt)
/// 2. Affiche le résultat à l'écran
/// 3. Gère le texte "Pointez un objet..." au démarrage
/// </summary>

public class UIManager : MonoBehaviour
{
    // 📌 Référence au texte UI où afficher le résultat
    [SerializeField] private TextMeshProUGUI resultText;

    void Start()
    {
        // Vérifie que le texte est bien assigné
        if (!resultText)
        {
            Debug.LogError("❌ Result Text non assigné dans l'inspecteur!");
            return;
        }

        // Affiche le message d'accueil
        resultText.text = "📱 Touche l'écran pour placer un objet\n\n(et déclencher l'IA ~)";
        resultText.fontSize = 36;

        // 👂 S'abonne aux événements IA
        AIService.AiResultReady += OnAIResultReceived;

        Debug.Log("✅ UI Manager prêt");
    }

    void OnDestroy()
    {
        // Nettoyage : se désabonne des événements
        AIService.AiResultReady -= OnAIResultReceived;
    }

    /// <summary>
    /// Appelé quand l'IA envoie un résultat
    /// </summary>
    void OnAIResultReceived(string aiResult)
    {
        // 🌟 Affiche le résultat
        resultText.text = $"🤖 ANALYSE IA :\n\n{aiResult}";

        // 🎨 Colore le texte en vert pour montrer que c'est nouveau
        resultText.color = Color.green;

        // Après 5 secondes, revient au message normal
        Invoke(nameof(ResetText), 5f);
    }

    void ResetText()
    {
        resultText.text = "📱 Touche l'écran pour placer un objet\n\n(et déclencher l'IA ~)";
        resultText.color = Color.white;
    }

    // ============================================================
    // 🎮 OPTIONNEL : Ajouter des boutons interactifs
    // ============================================================

    /// <summary>
    /// Si tu veux ajouter un bouton "Scanner" au lieu de toucher n'importe où :
    /// 
    /// 1. Crée un Button UI :
    ///    - Game Object → UI → Button - TextMeshPro
    ///    - Nom : ScanButton
    /// 
    /// 2. Ajoute cette méthode à UIManager
    /// 
    /// 3. Dans l'inspecteur du Bouton → On Click → Drag UIManager → Sélectionne OnScanButtonPressed
    /// </summary>

    public void OnScanButtonPressed()
    {
        Debug.Log("🔘 Bouton Scanner pressé !");
        resultText.text = "⏳ Scan en cours...";
    }
}
