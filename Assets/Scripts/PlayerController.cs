using UnityEngine;
using Unity.Netcode; // N'oublie pas ça !

public class PlayerController : NetworkBehaviour // Hérite de NetworkBehaviour !
{
    public Vector3 cameraPositionOffset = new Vector3(0, 1.6f, 0);
    public Quaternion cameraOrientationOffset = new Quaternion();
    protected Transform cameraTransform;
    protected Camera theCamera;
    public Transform leCurseur;

    void Start()
    {
        CatchCamera();
    }

    public void CatchCamera() 
    {
        if (IsSpawned && IsOwner) 
        {
            // On attrape la caméra et on la place
            theCamera = (Camera)GameObject.FindFirstObjectByType(typeof(Camera));
            theCamera.enabled = true;
            cameraTransform = theCamera.transform;
            cameraTransform.SetParent(transform);
            cameraTransform.localPosition = cameraPositionOffset;
            cameraTransform.localRotation = cameraOrientationOffset;

            // On attache le curseur à la caméra (s'il est bien renseigné dans l'inspecteur)
            if (leCurseur != null)
            {
                leCurseur.SetParent(cameraTransform);
                leCurseur.localRotation = Quaternion.identity;
            }
        }
    }

    void Update()
    {
        // On ne bouge que NOTRE propre joueur
        if (!IsSpawned || !IsOwner) return;

        var x = Input.GetAxis("Horizontal") * Time.deltaTime * 150.0f;
        var z = Input.GetAxis("Vertical") * Time.deltaTime * 3.0f;
        
        transform.Rotate(0, x, 0);
        transform.Translate(0, 0, z);
    }
}