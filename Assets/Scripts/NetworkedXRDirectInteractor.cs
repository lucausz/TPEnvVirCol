using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// On hérite de XRDirectInteractor au lieu de MonoBehaviour !
public class NetworkedXRDirectInteractor : UnityEngine.XR.Interaction.Toolkit.Interactors.XRDirectInteractor
{
    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        base.OnSelectEntering(args);
        
        // On déplace le point d'attache de notre main virtuelle 
        // exactement à l'endroit où se trouve l'objet au moment du clic
        attachTransform.position = args.interactableObject.transform.position;
        attachTransform.rotation = args.interactableObject.transform.rotation;
    }
}