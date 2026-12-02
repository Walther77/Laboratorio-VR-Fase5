using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Recolectable : MonoBehaviour
{
    private AudioSource audioSource;
    private XRGrabInteractable grabInteractable;
    private Rigidbody cuerpo;
    private Renderer[] renderizadores;
    private Collider[] colisionadores;

    private bool recolectado = false;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private bool guardando = false;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        grabInteractable = GetComponent<XRGrabInteractable>();
        cuerpo = GetComponent<Rigidbody>();

        renderizadores = GetComponentsInChildren<Renderer>(true);
        colisionadores = GetComponentsInChildren<Collider>(true);
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    private void OnEnable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(AlAgarrar);
        }
    }

    private void OnDisable()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(AlAgarrar);
        }
    }

    private void AlAgarrar(SelectEnterEventArgs args)
    {
        if (guardando || recolectado)
            return;

        GameManager gameManager =
            FindFirstObjectByType<GameManager>();

        if (gameManager == null)
        {
            Debug.LogWarning("No se encontró GameManager.");
            return;
        }

        if (!gameManager.IntentarGuardar(this))
            return;

        recolectado = true;
        guardando = true;

        if (audioSource != null)
            audioSource.Play();

        StartCoroutine(GuardarDespuesDeAgarrar(args));
    }

    private IEnumerator GuardarDespuesDeAgarrar(
        SelectEnterEventArgs args)
    {
        // Esperar a que XR termine de procesar el agarre.
        yield return null;

        if (grabInteractable != null &&
            grabInteractable.isSelected &&
            grabInteractable.interactionManager != null)
        {
            grabInteractable.interactionManager.SelectExit(
                args.interactorObject,
                grabInteractable
            );
        }

        if (cuerpo != null)
        {
            // Primero detenemos la física y luego fijamos el cuerpo.
            cuerpo.isKinematic = true;
        }

        if (grabInteractable != null)
            grabInteractable.enabled = false;

        foreach (Renderer r in renderizadores)
            r.enabled = false;

        foreach (Collider c in colisionadores)
            c.enabled = false;

        guardando = false;
    }


    public void SoltarEnElMundo(Vector3 posicion)
    {
        recolectado = false;
        guardando = false;

        transform.position = posicion;

        if (cuerpo != null)
        {
            // Primero desactivamos el modo cinemático.
            cuerpo.isKinematic = false;

            // Después reiniciamos las velocidades.
            cuerpo.linearVelocity = Vector3.zero;
            cuerpo.angularVelocity = Vector3.zero;
        }

        foreach (Renderer r in renderizadores)
            r.enabled = true;

        foreach (Collider c in colisionadores)
            c.enabled = true;

        if (grabInteractable != null)
            grabInteractable.enabled = true;
    }

    public void ReiniciarEsfera()
    {
        recolectado = false;
        guardando = false;

        StopAllCoroutines();

        transform.position = posicionInicial;
        transform.rotation = rotacionInicial;

        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector3.zero;
            cuerpo.angularVelocity = Vector3.zero;
            cuerpo.isKinematic = true;
        }

        foreach (Renderer r in renderizadores)
        {
            r.enabled = true;
        }

        foreach (Collider c in colisionadores)
        {
            c.enabled = true;
        }

        if (grabInteractable != null)
        {
            grabInteractable.enabled = true;
        }

        if (cuerpo != null)
        {
            cuerpo.isKinematic = false;
        }
    }

}


