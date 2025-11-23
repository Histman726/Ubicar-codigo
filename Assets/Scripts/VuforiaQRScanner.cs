// VuforiaQRScanner.cs - VERSIÓN PARA MÚLTIPLES QR (CORREGIDO)

using UnityEngine;
using UnityEngine.SceneManagement;
using Vuforia;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;

public class VuforiaQrScanner : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI statusText;
    public UnityEngine.UI.Button rescanButton;

    [Header("Vuforia Settings")]
    public string vuforiaLicenseKey = "TU_LICENCIA_AQUI";

    [Header("Test Mode")]
    public bool testMode = false;

    private bool hasScanned = false;
    private List<string> validCategories = new()
    {
        "basicas", "culturales", "ingenieria", "sociales",
        "gobierno", "laboratorio de pesados", "laboratorio de ligeros"
    };

    void Start()
    {
        if (!testMode)
        {
            InitializeVuforia();
        }
        else
        {
            Debug.Log("⚠️ MODO TEST - Vuforia deshabilitado");
        }

        if (rescanButton != null)
        {
            rescanButton.onClick.AddListener(() => ResetScanner());
            rescanButton.gameObject.SetActive(false);
        }

        if (instructionText != null)
            instructionText.text = "Apunta la cámara al código QR";

        if (statusText != null)
            statusText.text = "Escaneando...";
    }

    void InitializeVuforia()
    {
        VuforiaConfiguration.Instance.Vuforia.LicenseKey = vuforiaLicenseKey;

        // Suscribirse al evento global de Vuforia
        VuforiaApplication.Instance.OnVuforiaStarted += OnVuforiaStarted;
    }

    void OnVuforiaStarted()
    {
        Debug.Log("✓ Vuforia iniciado correctamente");

        // Registrar observadores para todos los targets
        var observerBehaviours = FindObjectsByType<ObserverBehaviour>(FindObjectsSortMode.None);

        foreach (var observer in observerBehaviours)
        {
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
            Debug.Log($"✓ Observer registrado: {observer.TargetName}");
        }

        // Configurar cámara con la API moderna
        VuforiaBehaviour.Instance.CameraDevice.SetFocusMode(FocusMode.FOCUS_MODE_CONTINUOUSAUTO);
    }

    void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        bool isTracking = (targetStatus.Status == Status.TRACKED ||
                          targetStatus.Status == Status.EXTENDED_TRACKED);

        if (isTracking && !hasScanned)
        {
            string qrData = behaviour.TargetName;
            Debug.Log($"🔍 QR detectado: {qrData}");
            ProcessQRCode(qrData);
        }
    }

    void ProcessQRCode(string qrData)
    {
        string category = qrData.ToLower();

        if (validCategories.Contains(category))
        {
            hasScanned = true;

            Debug.Log($"✓ Categoría válida: {category}");

            if (statusText != null)
            {
                statusText.text = "✓ QR Válido";
                statusText.color = Color.green;
            }

            if (instructionText != null)
                instructionText.text = $"Categoría: {category}";

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetCategory(category);
                Invoke(nameof(LoadCategoryScene), 1.5f);
            }
        }
        else
        {
            Debug.LogWarning($"QR inválido: {qrData}");
            ShowError($"Código inválido: '{qrData}'");

            if (rescanButton != null)
                rescanButton.gameObject.SetActive(true);
        }
    }

    void LoadCategoryScene()
    {
        SceneManager.LoadScene("CategoryScene");
    }

    void ShowError(string message)
    {
        if (instructionText != null)
        {
            instructionText.text = message;
            instructionText.color = Color.red;
        }

        if (statusText != null)
        {
            statusText.text = "✗ Error";
            statusText.color = Color.red;
        }

        Invoke(nameof(ResetScanner), 3f);
    }

    void ResetScanner()
    {
        hasScanned = false;

        if (instructionText != null)
        {
            instructionText.text = "Apunta la cámara al código QR";
            instructionText.color = Color.white;
        }

        if (statusText != null)
        {
            statusText.text = "Escaneando...";
            statusText.color = Color.white;
        }

        if (rescanButton != null)
            rescanButton.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        // Es una buena práctica desuscribirse de todos los eventos para evitar errores.
        if (VuforiaApplication.Instance != null)
        {
            VuforiaApplication.Instance.OnVuforiaStarted -= OnVuforiaStarted;
        }

        var observerBehaviours = FindObjectsByType<ObserverBehaviour>(FindObjectsSortMode.None);
        foreach (var observer in observerBehaviours)
        {
            if (observer != null)
            {
                observer.OnTargetStatusChanged -= OnTargetStatusChanged;
            }
        }
    }
}