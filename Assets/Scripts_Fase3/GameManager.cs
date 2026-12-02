using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    [Header("Configuración del juego")]
    public int totalObjetos = 7;
    public float tiempoInicial = 120f;
    public Transform puntoPartida;

    [Header("Textos")]
    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoTemporizador;

    [Header("Paneles")]
    public GameObject panelMenuInicio;
    public GameObject panelVictoria;
    public GameObject panelGameOver;
    public GameObject panelCreditos;

    private float tiempoRestante;
    private bool juegoIniciado = false;
    private bool juegoTerminado = false;

    private Transform xrOrigin;
    private readonly List<Recolectable> objetosGuardados =
        new List<Recolectable>();

    private void Start()
    {
        // Buscar el XR Origin de la escena.
        GameObject origen = GameObject.Find("XR Origin");

        if (origen == null)
            origen = GameObject.Find("XR Origin (XR Rig)");

        if (origen != null)
            xrOrigin = origen.transform;
        else
            Debug.LogError("No se encontró XR Origin en la escena.");

        PrepararMenuInicial();
    }

    private void PrepararMenuInicial()
    {
        juegoIniciado = false;
        juegoTerminado = false;
        tiempoRestante = tiempoInicial;
        objetosGuardados.Clear();

        if (panelMenuInicio != null)
            panelMenuInicio.SetActive(true);

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        if (panelCreditos != null)
            panelCreditos.SetActive(false);

        OcultarTextosDeJuego();
        ActualizarContador();
        ActualizarTemporizador();
    }

    public void IniciarJuego()
    {
        if (juegoIniciado)
            return;

        juegoIniciado = true;
        juegoTerminado = false;
        tiempoRestante = tiempoInicial;
        objetosGuardados.Clear();

        if (panelMenuInicio != null)
            panelMenuInicio.SetActive(false);

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        if (panelCreditos != null)
            panelCreditos.SetActive(false);

        if (textoContador != null)
            textoContador.gameObject.SetActive(true);

        if (textoTemporizador != null)
            textoTemporizador.gameObject.SetActive(true);

        ActualizarContador();
        ActualizarTemporizador();
    }

    private void Update()
    {
        // ESC vuelve al menú sin soltar una esfera.
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            VolverAlMenu();
            return;
        }

        if (!juegoIniciado || juegoTerminado)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            ActualizarTemporizador();
            TerminarPorTiempo();
            return;
        }

        ActualizarTemporizador();

        // P suelta una esfera del inventario.
        if (Keyboard.current != null &&
            Keyboard.current.pKey.wasPressedThisFrame)
        {
            SoltarObjeto();
        }
    }

    public bool IntentarGuardar(Recolectable objeto)
    {
        if (!juegoIniciado || juegoTerminado || objeto == null)
            return false;

        if (objetosGuardados.Contains(objeto))
            return false;

        objetosGuardados.Add(objeto);
        ActualizarContador();

        if (objetosGuardados.Count >= totalObjetos)
            TerminarPorVictoria();

        return true;
    }

    private void TerminarPorVictoria()
    {
        juegoTerminado = true;
        juegoIniciado = false;

        OcultarTextosDeJuego();

        if (panelVictoria != null)
            panelVictoria.SetActive(true);
    }

    private void TerminarPorTiempo()
    {
        juegoTerminado = true;
        juegoIniciado = false;

        OcultarTextosDeJuego();

        if (panelGameOver != null)
            panelGameOver.SetActive(true);
    }

    private void OcultarTextosDeJuego()
    {
        if (textoContador != null)
            textoContador.gameObject.SetActive(false);

        if (textoTemporizador != null)
            textoTemporizador.gameObject.SetActive(false);
    }

    private void ActualizarContador()
    {
        if (textoContador != null)
        {
            textoContador.text =
                "Objetos recolectados: " +
                objetosGuardados.Count + " / " + totalObjetos;
        }
    }

    private void ActualizarTemporizador()
    {
        if (textoTemporizador != null)
        {
            textoTemporizador.text =
                "Tiempo restante: " +
                Mathf.CeilToInt(tiempoRestante) + " s";
        }
    }

    public void QuitarDelInventario(Recolectable objeto)
    {
        if (objeto != null && objetosGuardados.Remove(objeto))
            ActualizarContador();
    }

    public void SoltarObjeto()
    {
        if (!juegoIniciado || juegoTerminado ||
            objetosGuardados.Count == 0)
            return;

        Camera camara = Camera.main;

        if (camara == null)
        {
            Debug.LogWarning("No se encontró la cámara principal.");
            return;
        }

        int ultimoIndice = objetosGuardados.Count - 1;
        Recolectable objeto = objetosGuardados[ultimoIndice];

        Vector3 posicion =
            camara.transform.position +
            camara.transform.forward * 1.5f -
            camara.transform.up * 0.2f;

        QuitarDelInventario(objeto);
        objeto.SoltarEnElMundo(posicion);
    }

public void ReiniciarJuego()
    {
        Debug.Log("REINICIO: nueva partida.");

        // Reiniciar el estado del juego.
        juegoIniciado = false;
        juegoTerminado = false;

        // Reiniciar el cronómetro y el inventario.
        tiempoRestante = tiempoInicial;
        objetosGuardados.Clear();

        // Restaurar todas las esferas.
        Recolectable[] esferas =
            FindObjectsByType<Recolectable>(
                FindObjectsSortMode.None
            );

        foreach (Recolectable esfera in esferas)
        {
            esfera.ReiniciarEsfera();
        }

        // Ocultar los paneles de resultados y créditos.
        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        if (panelCreditos != null)
            panelCreditos.SetActive(false);

        // Ocultar el menú principal.
        if (panelMenuInicio != null)
            panelMenuInicio.SetActive(false);

        // Mostrar el contador y el cronómetro.
        if (textoContador != null)
            textoContador.gameObject.SetActive(true);

        if (textoTemporizador != null)
            textoTemporizador.gameObject.SetActive(true);

        // Actualizar la interfaz.
        ActualizarContador();
        ActualizarTemporizador();

        // Continuar jugando desde la posición actual.
        juegoIniciado = true;
    }


    public void MostrarCreditos()
    {
        if (panelMenuInicio != null)
            panelMenuInicio.SetActive(false);

        if (panelCreditos != null)
            panelCreditos.SetActive(true);
        else
            Debug.LogWarning(
                "Asigna PanelCreditos en el Inspector.");
    }

    public void VolverAlMenu()
    {
        juegoIniciado = false;

        if (panelCreditos != null)
            panelCreditos.SetActive(false);

        if (panelMenuInicio != null)
            panelMenuInicio.SetActive(true);

        OcultarTextosDeJuego();
    }

    public void CerrarJuego()
    {
        Application.Quit();

        Debug.Log(
            "CerrarJuego funciona en la aplicación compilada; " +
            "en el Editor de Unity no cerrará el Editor.");
    }


    public void ReiniciarEscenaCompleta()
    {
        Debug.Log("REINICIO: método ejecutado.");

        Debug.Log(
            "Escena actual: " +
            UnityEngine.SceneManagement.SceneManager
                .GetActiveScene().name
        );

        Debug.Log(
            "XR Origin antes de recargar: " +
            xrOrigin.position
        );

        UnityEngine.SceneManagement.SceneManager
            .LoadScene(
                UnityEngine.SceneManagement.SceneManager
                    .GetActiveScene().buildIndex
            );
    }

}





