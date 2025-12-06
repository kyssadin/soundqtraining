using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public class ResultYieldScript
{
    private static readonly string filePath = Application.persistentDataPath + "/Data/Data.json";
    private static readonly string lastFilePath = Application.persistentDataPath + "/Data/LastData.json";

    public static ResultsList GetData(bool last = false)
    {
        string currentPath = last ? lastFilePath : filePath;

        if (!Directory.Exists(Path.GetDirectoryName(currentPath)))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(currentPath));
        }
        
        if (!File.Exists(currentPath))
        {
            string jsonData = "{}";
            File.WriteAllText(currentPath, jsonData);
            return new ResultsList();
        }
        else
        {
            string json = File.ReadAllText(currentPath);
            return JsonUtility.FromJson<ResultsList>(json);
        }
    }

    public static void SaveData(ResultsList resultList, bool last = false)
    {
        string currentPath = last ? lastFilePath : filePath;
        string jsonData = JsonUtility.ToJson(resultList, true);
        File.WriteAllText(currentPath, jsonData);
    }

    public static ResultsList UpdateBestData(ResultsList resultsList, ResultsDataHolder currentResult)
    {
        ResultsDataHolder[] results = new ResultsDataHolder[10];
        if (resultsList.values == null)
        {
            results[0] = currentResult;
            for (int i = 1; i < 10; i++)
            {
                results[i] = new() { score = 0, timeElapsed = 0 };
                
            }
            return new ResultsList { values = results };
        }
        bool added = false;
        int k = 0;
        for (int i = 0; i < resultsList.values.Length && k < 10; i++)
        {
            if (added || resultsList.values[i].score > currentResult.score)
            {
                results[k] = resultsList.values[i];
            }
            else if (resultsList.values[i].score == currentResult.score && resultsList.values[i].timeElapsed <= currentResult.timeElapsed)
            {
                results[k] = resultsList.values[i];
            }
            else
            {
                results[k] = currentResult;
                added = true;
                i--;
            }
            k++;
        }
        return new ResultsList { values = results };
    }

    public static ResultsList UpdateLastData(ResultsList resultsList, ResultsDataHolder currentResult)
    {
        ResultsDataHolder[] results;
        if (resultsList.values == null)
        {
            results = new ResultsDataHolder[1];
            results[0] = currentResult;
        }
        else if (resultsList.values.Length >= 10)
        {
            results = new ResultsDataHolder[10];

            for (int i = 0; i < resultsList.values.Length-1; i++)
            {
                results[i] = resultsList.values[i+1];
            }

            results[resultsList.values.Length - 1] = currentResult;
        }
        else
        {
            results = new ResultsDataHolder[resultsList.values.Length+1];
            for (int i = 0; i < resultsList.values.Length; i++)
            {
                results[i] = resultsList.values[i];
            }
            results[resultsList.values.Length] = currentResult;
        }
        
        return new ResultsList { values = results };
    }
}
