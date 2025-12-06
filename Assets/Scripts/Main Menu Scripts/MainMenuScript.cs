using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    [Header("Toggles")]
    [SerializeField] Toggle difficulty1;
    [SerializeField] Toggle difficulty2;
    [SerializeField] Toggle difficulty3;
    [SerializeField] Toggle difficulty4;
    [SerializeField] Slider waveSlider;
    [SerializeField] TMP_Dropdown resolutionDropdown;
    [SerializeField] AudioMixer masterAudioMixer;
    [SerializeField] Camera camera;
    [SerializeField] WindowGraph scoreGraph;
    [SerializeField] WindowGraph timeGraph;

    Resolution[] resolutions;
    
    
    private DifficultyManager difficultyManager;

    public void Start()
    {
        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();


        difficultyManager = GameObject.FindGameObjectWithTag("Difficulty Manager").GetComponent<DifficultyManager>();
        if (difficultyManager.Difficulty == 1)
        {
            difficulty1.isOn = true;
            difficulty2.isOn = false;
            difficulty3.isOn = false;
            difficulty4.isOn = false;
        }
        else if (difficultyManager.Difficulty == 1.5)
        {
            difficulty2.isOn = true;
            difficulty1.isOn = false;
            difficulty3.isOn = false;
            difficulty4.isOn = false;
        }
        else if(difficultyManager.Difficulty == 2)
        {
            difficulty3.isOn = true;
            difficulty2.isOn = false;
            difficulty1.isOn = false;
            difficulty4.isOn = false;
        }
        else if(difficultyManager.Difficulty == 3)
        {
            difficulty1.isOn = false;
            difficulty2.isOn = false;
            difficulty3.isOn = false;
            difficulty4.isOn = true;
        }

        waveSlider.value = difficultyManager.Waves;
    }

    public void DifficultyChoice()
    {
        if (difficulty1.isOn)
        {
            difficultyManager.Difficulty = 1;
        }
        else if (difficulty2.isOn)
        {
            difficultyManager.Difficulty = 1.5f;
        }
        else if (difficulty3.isOn)
        {
            difficultyManager.Difficulty = 2;
        }
        else if (difficulty4.isOn)
        {
            difficultyManager.Difficulty = 3;
        }

    }

    public void WavesNumberChoice()
    {
        difficultyManager.Waves = Convert.ToInt32(waveSlider.value);
    }



    public void StartLevel1()
    {
        SceneManager.LoadScene("Level1");
        difficultyManager.level2 = false;
    }

    public void StartLevel2()
    {
        SceneManager.LoadScene("Level2");
        difficultyManager.level2 = true;
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void SetFullscreen (bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetResolution (int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    public void SetMasterVolume(float volume)
    {
        masterAudioMixer.SetFloat("Master", volume);
        Invoke(nameof(PlayVolumeCheck), 0.5f);
    }

    private void PlayVolumeCheck()
    {
        camera.GetComponent<AudioSource>().Play();
    }

    public void ShowGraphs()
    {
        ResultsList lastResults = ResultYieldScript.GetData(true);
        scoreGraph.ShowGraph(lastResults.values.Select(e => e.score).ToList());
        timeGraph.ShowGraph(lastResults.values.Select(e => e.timeElapsed).ToList());
    }
}
