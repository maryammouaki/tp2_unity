using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

/// <summary>
/// SCRIPT 1 : Gère le placement d'objets AR
/// 
/// Ce que fait ce script :
/// 1. Écoute les clics souris (ou touche écran sur téléphone)
/// 2. Envoie un rayon depuis la caméra vers la position cliquée
/// 3. Si rayon touche un plan AR → place un cube à cet endroit
/// 4. Appelle l'IA pour analyser la scène
/// </summary>

public class ARObjectPlacer : MonoBehaviour
{
    // 📌 Références à récupérer dans l'inspecteur
    [SerializeField] private ARRaycastManager raycastManager;
    private AIService aiService;

    // 📌 Paramètres du cube à placer
    [SerializeField] private Material cubeMaterial; // Couleur du cube
    [SerializeField] private float cubeSize = 0.1f; // Taille du cube

    // 📌 Stockage des résultats de raycasts
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        // Récupère le service IA attaché sur le même objet
        aiService = GetComponent<AIService>();

        if (!raycastManager)
        {
            Debug.LogError("❌ ARRaycastManager non assigné !");
        }
    }

    void Update()
    {
        // 🖱️ Écoute les clics souris ou touches écran
        if (Input.touchCount > 0)
        {
            // Sur téléphone : touche écran
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                HandleTouch(touch.position);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            // Sur PC : souris
            HandleTouch(Input.mousePosition);
        }
    }

    void HandleTouch(Vector2 touchPosition)
    {
        Debug.Log($"📍 Touche à : {touchPosition}");

        // 🔦 Lance un rayon depuis la caméra vers le point cliqué
        if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            // ✅ Rayon a touché un plan AR
            if (hits.Count > 0)
            {
                // Récupère le point d'impact
                var hitPose = hits[0].pose;

                // 🎲 Crée un cube à cet endroit
                PlaceCube(hitPose.position);

                // 🤖 Appelle l'IA pour analyser
                if (aiService)
                {
                    aiService.AnalyzeObjectAtPosition(hitPose.position);
                }
            }
        }
        else
        {
            Debug.LogWarning("⚠️ Aucun plan AR trouvé à cette position");
        }
    }

    void PlaceCube(Vector3 position)
    {
        // Crée un nouveau cube
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);

        // Place le cube au point cliqué
        cube.transform.position = position;
        cube.transform.localScale = Vector3.one * cubeSize;

        // Applique une couleur aléatoire pour fun
        Renderer renderer = cube.GetComponent<Renderer>();
        if (renderer)
        {
            Color randomColor = new Color(
                Random.value,
                Random.value,
                Random.value,
                1f
            );
            renderer.material.color = randomColor;
        }

        // Optionnel : ajoute une petite animation (monte puis redescend)
        Rigidbody rb = cube.GetComponent<Rigidbody>();
        if (rb)
        {
            rb.linearVelocity = Vector3.up * 0.5f; // Momentum vers le haut
        }

        Debug.Log($"✅ Cube placé à : {position}");
    }
}
