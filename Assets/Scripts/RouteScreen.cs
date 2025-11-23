// RouteScreen.cs - CÓDIGO COMPLETO
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class RouteScreen : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI destinationText;
    public TextMeshProUGUI categoryText;
    public Transform stepsContainer;
    public GameObject stepPrefab;
    public Button newScanButton;
    public Button changeRoomButton;
    
    void Start()
    {
        Debug.Log("═══════════════════════════════════════");
        Debug.Log("📍 RouteScene cargada");
        Debug.Log("═══════════════════════════════════════");
        
        // Verificar GameManager
        if (GameManager.Instance == null)
        {
            Debug.LogError("❌ GameManager no encontrado");
            return;
        }
        
        DisplayRouteInfo();
        GenerateRouteSteps();
        
        if (newScanButton != null)
            newScanButton.onClick.AddListener(() => SceneManager.LoadScene("QRScannerScene"));
            
        if (changeRoomButton != null)
            changeRoomButton.onClick.AddListener(() => SceneManager.LoadScene("RoomSelectionScene"));
    }
    
    void DisplayRouteInfo()
    {
        string category = GameManager.Instance.CurrentCategory;
        string roomNumber = GameManager.Instance.CurrentRoomNumber;
        
        if (destinationText != null)
        {
            destinationText.text = $"Destino: Salón {roomNumber}";
        }
        
        if (categoryText != null)
        {
            CategoryInfo info = GameManager.Instance.GetCategoryInfo(category);
            if (info != null)
            {
                categoryText.text = $"Categoría: {info.DisplayName}";
            }
            else
            {
                categoryText.text = $"Categoría: {category}";
            }
        }
        
        Debug.Log($"✓ Mostrando ruta para: {category} - Salón {roomNumber}");
    }
    
    void GenerateRouteSteps()
    {
        string category = GameManager.Instance.CurrentCategory;
        string roomNumber = GameManager.Instance.CurrentRoomNumber;
        
        List<RouteStep> steps = GetRouteSteps(category, roomNumber);
        
        if (stepsContainer == null)
        {
            Debug.LogWarning("⚠️ stepsContainer no está asignado");
            return;
        }
        
        if (stepPrefab == null)
        {
            Debug.LogWarning("⚠️ stepPrefab no está asignado");
            Debug.Log("   Mostrando pasos en consola:");
            for (int i = 0; i < steps.Count; i++)
            {
                Debug.Log($"   {i + 1}. {steps[i].Instruction} {steps[i].Distance}");
            }
            return;
        }
        
        // Limpiar pasos anteriores
        foreach (Transform child in stepsContainer)
        {
            Destroy(child.gameObject);
        }
        
        // Crear pasos
        for (int i = 0; i < steps.Count; i++)
        {
            GameObject stepObj = Instantiate(stepPrefab, stepsContainer);
            
            // Buscar componentes en el prefab
            TextMeshProUGUI stepNumberText = stepObj.transform.Find("StepNumber")?.GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI instructionText = stepObj.transform.Find("Instruction")?.GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI distanceText = stepObj.transform.Find("Distance")?.GetComponent<TextMeshProUGUI>();
            
            // Si no encuentra por nombre, buscar por índice
            if (stepNumberText == null && stepObj.transform.childCount > 0)
                stepNumberText = stepObj.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            if (instructionText == null && stepObj.transform.childCount > 1)
                instructionText = stepObj.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
            if (distanceText == null && stepObj.transform.childCount > 2)
                distanceText = stepObj.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
            
            // Asignar textos
            if (stepNumberText != null)
                stepNumberText.text = (i + 1).ToString();
                
            if (instructionText != null)
                instructionText.text = steps[i].Instruction;
            
            if (distanceText != null)
            {
                if (!string.IsNullOrEmpty(steps[i].Distance))
                {
                    distanceText.text = steps[i].Distance;
                    distanceText.gameObject.SetActive(true);
                }
                else
                {
                    distanceText.gameObject.SetActive(false);
                }
            }
        }
        
        Debug.Log($"✓ {steps.Count} pasos de ruta generados");
    }
    
    List<RouteStep> GetRouteSteps(string category, string roomNumber)
    {
        List<RouteStep> steps = new List<RouteStep>();
        
        // Usamos ToLower() para asegurar que no haya problemas de mayúsculas/minúsculas
        switch (category.ToLower())
        {
            case "basicas":
                steps.Add(new RouteStep("Desde la entrada principal, camina recto", "50m"));
                steps.Add(new RouteStep("Gira a la izquierda en el pasillo principal", "30m"));
                steps.Add(new RouteStep("Edificio A - Planta Baja", "20m"));
                steps.Add(new RouteStep($"El salón {roomNumber} estará a tu derecha", ""));
                break;
                
            case "ingenieria":
                steps.Add(new RouteStep("Desde la entrada principal, camina recto", "50m"));
                steps.Add(new RouteStep("Sube al segundo piso por las escaleras centrales", "40m"));
                steps.Add(new RouteStep("Gira a la derecha al salir de las escaleras", "25m"));
                steps.Add(new RouteStep($"El salón {roomNumber} estará a tu izquierda", ""));
                break;
                
            case "culturales":
                steps.Add(new RouteStep("Desde la entrada principal, gira a la izquierda", "30m"));
                steps.Add(new RouteStep("Camina hacia el edificio de actividades culturales", "80m"));
                steps.Add(new RouteStep("Sube al tercer piso", "45m"));
                steps.Add(new RouteStep($"El salón {roomNumber} está al final del pasillo", ""));
                break;
                
            case "gobierno":
                steps.Add(new RouteStep("Desde la entrada principal, gira a la derecha", "40m"));
                steps.Add(new RouteStep("Dirígete al edificio administrativo", "60m"));
                steps.Add(new RouteStep("Sube al cuarto piso", "50m"));
                steps.Add(new RouteStep($"La oficina {roomNumber} está en el ala derecha", ""));
                break;

            // ---- ELEMENTOS CORREGIDOS Y AÑADIDOS ----
            case "sociales": // <--- CATEGORÍA AÑADIDA
                steps.Add(new RouteStep("Desde la entrada principal, ve al edificio B", "120m"));
                steps.Add(new RouteStep("El área de Ciencias Sociales está en la entrada", "10m"));
                steps.Add(new RouteStep($"El salón {roomNumber} está en el primer piso", ""));
                break;
                
            case "laboratorio de pesados": // <--- NOMBRE CORREGIDO
                steps.Add(new RouteStep("Desde la entrada principal, camina recto", "70m"));
                steps.Add(new RouteStep("Gira a la izquierda hacia el área de talleres", "100m"));
                steps.Add(new RouteStep("Baja al sótano por las escaleras", "35m"));
                steps.Add(new RouteStep($"El taller {roomNumber} está marcado en la puerta", ""));
                break;
                
            case "laboratorio de ligeros": // <--- NOMBRE CORREGIDO
                steps.Add(new RouteStep("Desde la entrada principal, camina hacia la derecha", "40m"));
                steps.Add(new RouteStep("Dirígete al edificio auxiliar C", "90m"));
                steps.Add(new RouteStep("El área está en planta baja", "15m"));
                steps.Add(new RouteStep($"El salón {roomNumber} tiene señalización verde", ""));
                break;
            // ---------------------------------------------
                
            default:
                steps.Add(new RouteStep("No se encontró una ruta específica.", ""));
                steps.Add(new RouteStep($"Por favor, busca el salón {roomNumber} en los directorios.", ""));
                steps.Add(new RouteStep("Pregunta al personal si necesitas ayuda.", ""));
                break;
        }
        
        return steps;
    }
}

// Clase para representar cada paso de la ruta
[System.Serializable]
public class RouteStep
{
    public string Instruction;
    public string Distance;
    
    public RouteStep(string instruction, string distance)
    {
        Instruction = instruction;
        Distance = distance;
    }
}
