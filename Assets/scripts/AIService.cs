using UnityEngine;
using System.Collections;

/// <summary>
/// SCRIPT 2 : Service d'Intelligence Artificielle
/// 
/// Ce que fait ce script :
/// 1. Simule un appel API à une IA
/// 2. Génère une description basée sur la position et l'heure
/// 3. Envoie le résultat à UIManager pour l'afficher
/// 
/// 💡 Pour utiliser une VRAIE IA :
/// - Remplacer AnalyzeSimulated() par un appel HTTP réel
/// - Utiliser UnityWebRequest pour appeler OpenAI / Hugging Face
/// </summary>

public class AIService : MonoBehaviour
{
    // 📌 Événement pour envoyer le résultat à l'UI
    public delegate void OnAIResultReady(string result);
    public static event OnAIResultReady AiResultReady;

    // 📌 Est-ce qu'un appel IA est en cours ?
    private bool isAnalyzing = false;

    void Start()
    {
        Debug.Log("🤖 Service IA initialisé");
    }

    /// <summary>
    /// Appelle l'IA et reçoit une analyse
    /// </summary>
    public void AnalyzeObjectAtPosition(Vector3 position)
    {
        if (isAnalyzing)
        {
            Debug.LogWarning("⏳ Analyse en cours, attends avant de cliquer...");
            return;
        }

        // Lance la coroutine d'analyse
        StartCoroutine(AnalyzeCoroutine(position));
    }

    IEnumerator AnalyzeCoroutine(Vector3 position)
    {
        isAnalyzing = true;
        Debug.Log("🔍 Analyse lancée...");

        // ⏸️ Simule le temps d'attente API (2-3 secondes)
        yield return new WaitForSeconds(Random.Range(1f, 3f));

        // Génère une réponse IA simulée
        string result = GenerateAIResponse(position);

        // 📢 Envoie le résultat à l'UI
        AiResultReady?.Invoke(result);

        Debug.Log($"✅ Résultat IA : {result}");

        isAnalyzing = false;
    }

    string GenerateAIResponse(Vector3 position)
    {
        // 🎲 6 réponses possibles (simulation IA)
        string[] responses = new string[]
        {
            "Objet détecté : Cube géométrique\n✓ Composition : Minéral\n✓ Utilité : Décoration",

            "Identification : Forme cubique\n✓ Texture : Lisse\n✓ Propriété : Réfléchissante",

            "Objet reconnu : Bloc 3D\n✓ Catégorie : Élément virtuel\n✓ Densité : Simulée",

            "💠 Volume détecté\n✓ Position : " + position.ToString("F1") + "\n✓ Type : Géométrik",

            "🎯 Cible AR identifiée\n✓ Taille : 10cm\n✓ Matière : Polymère synthétique",

            "✨ Objet scanné avec succès\n✓ Confiance : 94%\n✓ Catégorie : Objet 3D"
        };

        // Choisit une réponse aléatoire
        int randomIndex = Random.Range(0, responses.Length);
        return responses[randomIndex];
    }

    // ============================================================
    // 🔥 BONUS : VRAIE API AVEC OPENAI (code exemple)
    // ============================================================
    // Décommente pour utiliser avec OpenAI (voir explications sous)

    /*
    /// <summary>
    /// Appel RÉEL à OpenAI (remplace GenerateAIResponse)
    /// </summary>
    IEnumerator CallOpenAIAPI(Vector3 position)
    {
        // 1️⃣ Prépare la requête JSON
        string apiKey = "sk-votre-clé-openai-ici"; // À remplir !
        string prompt = $"Décris cet objet 3D placé à {position} en AR. Sois court.";
        
        string jsonData = JsonUtility.ToJson(new OpenAIRequest
        {
            model = "gpt-4",
            messages = new Message[]
            {
                new Message { role = "user", content = prompt }
            },
            max_tokens = 100
        });
        
        // 2️⃣ Lance la requête HTTP
        using (UnityWebRequest www = UnityWebRequest.Post(
            "https://api.openai.com/v1/chat/completions",
            "POST"))
        {
            www.SetRequestHeader("Authorization", "Bearer " + apiKey);
            www.SetRequestHeader("Content-Type", "application/json");
            
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            
            yield return www.SendWebRequest();
            
            if (www.result == UnityWebRequest.Result.Success)
            {
                // 3️⃣ Parse la réponse
                string response = www.downloadHandler.text;
                // Parse JSON et extrais le texte...
                Debug.Log("AI Response: " + response);
            }
            else
            {
                Debug.LogError("Erreur API: " + www.error);
            }
        }
    }
    
    // 📋 Classes pour la sérialisation JSON
    [System.Serializable]
    public class OpenAIRequest
    {
        public string model;
        public Message[] messages;
        public int max_tokens;
    }
    
    [System.Serializable]
    public class Message
    {
        public string role;
        public string content;
    }
    */
}