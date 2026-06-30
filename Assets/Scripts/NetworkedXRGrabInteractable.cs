using UnityEngine;
using Unity.Netcode;

public class NetworkedXRGrabInteractable : NetworkBehaviour
{
    private Material myMaterial;
    private Color originalColor;

    void Start()
    {
        // On sauvegarde la couleur de base du cube au démarrage
        myMaterial = GetComponent<Renderer>().material;
        originalColor = myMaterial.color;
    }

    // --- 1. MÉTHODES LOCALES (Déclenchées par les événements XR) ---

    public void LocalShowCatchable() { ShowCatchableRpc(); }
    public void LocalHideCatchable() { HideCatchableRpc(); }

    public void LocalCatch() 
    { 
        // Si on utilise la Distributed Authority (Unity 6), on réclame l'ownership
        if (!IsOwner) {
            NetworkObject.RequestOwnership(); 
        }
        ShowCaughtRpc(); 
    }

    public void LocalRelease() { ShowReleasedRpc(); }


    // --- 2. MÉTHODES RÉSEAU (Les RPCs exécutés sur TOUS les PC) ---

    [Rpc(SendTo.Everyone)]
    public void ShowCatchableRpc() { myMaterial.color = Color.cyan; }

    [Rpc(SendTo.Everyone)]
    public void HideCatchableRpc() { myMaterial.color = originalColor; }

    [Rpc(SendTo.Everyone)]
    public void ShowCaughtRpc() { myMaterial.color = Color.yellow; }

    [Rpc(SendTo.Everyone)]
    public void ShowReleasedRpc() { myMaterial.color = originalColor; }
}