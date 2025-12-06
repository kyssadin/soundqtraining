using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuResultsScript : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI bestResults;

    private string filePath;

    private void Awake()
    {
        filePath = Application.persistentDataPath + "/Data/Data.json";
        ResultsList results = ResultYieldScript.GetData();
        for (int i = 0; i < results.values.Length; i++)
        {
            if (results.values[i] == null)
            {
                break;
            }
            bestResults.text += $"{i + 1}. Очки: {results.values[i].score:F3} Час: {results.values[i].timeElapsed:F3}\n";
        }
    }
    public void SaveResultsToDesktop()
    {
        string desktopPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
        string fileName = Path.GetFileName(filePath);
        string destinationPath = Path.Combine(desktopPath, fileName);
        if (File.Exists(filePath))
        {
            File.Copy(filePath, destinationPath, true);
            Debug.Log("Copied the results.");
        }
        else
        {
            Debug.Log("No results file.");
        }
    }
}
