// TestQRSimulator.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TestQrSimulator : MonoBehaviour
{
    [Header("Simulación de QR")]
    [Tooltip("Activa/desactiva la simulación con teclado")]
    public bool enableKeyboardSimulation = true;
    
    [Header("UI Feedback (Opcional)")]
    public TextMeshProUGUI debugText;
    
    [Header("Instrucciones")]
    [TextArea(5, 10)]
    public string instructions = 
        "PRESIONA ESTAS TECLAS PARA SIMULAR QR:\n\n" +
        "1 = basicas\n" +
        "2 = ingenieria\n" +
        "3 = culturales\n" +
        "4 = gobierno\n" +
        "5 = pesados\n" +
        "6 = ligeros\n\n" +
        "ESC = Salir del Play Mode";

    void Start()
    {
        Debug.Log("═══════════════════════════════════════");
        Debug.Log("🎮 SIMULADOR DE QR ACTIVADO");
        Debug.Log("═══════════════════════════════════════");
        Debug.Log(instructions);
        Debug.Log("═══════════════════════════════════════");
        
        if (debugText != null)
        {
            debugText.text = "Presiona 1-6 para simular QR";
        }
    }

    void Update()
    {
        if (!enableKeyboardSimulation) return;

        // Detectar teclas numéricas
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            SimulateQRScan("basicas");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            SimulateQRScan("ingenieria");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            SimulateQRScan("culturales");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
        {
            SimulateQRScan("gobierno");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5))
        {
            SimulateQRScan("pesados");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6))
        {
            SimulateQRScan("ligeros");
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("⏹️ Saliendo del Play Mode...");
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #endif
        }
        
        // Tecla para recargar escena actual
        else if (Input.GetKeyDown(KeyCode.R))
        {
            string currentScene = SceneManager.GetActiveScene().name;
            Debug.Log($"🔄 Recargando escena: {currentScene}");
            SceneManager.LoadScene(currentScene);
        }
    }

    void SimulateQRScan(string category)
    {
        Debug.Log("═══════════════════════════════════════");
        Debug.Log($"🔍 SIMULANDO ESCANEO DE QR: {category}");
        Debug.Log("═══════════════════════════════════════");
        
        if (GameManager.Instance == null)
        {
            Debug.LogError("❌ ERROR: GameManager no encontrado");
            Debug.LogError("   Asegúrate de tener GameManager en la escena");
            
            if (debugText != null)
                debugText.text = "ERROR: GameManager no encontrado";
            
            return;
        }
        
        GameManager.Instance.SetCategory(category);
        
        if (debugText != null)
            debugText.text = $"QR detectado: {category}";
        
        // Esperar un poco para ver el feedback
        Invoke(nameof(LoadCategoryScene), 0.5f);
    }
    
    void LoadCategoryScene()
    {
        SceneManager.LoadScene("CategoryScene");
    }
}