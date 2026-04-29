using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTimer : MonoBehaviour
{
    public float levelTime;
    public TextMeshProUGUI timerText;
    public GameObject timeOverPanel;
    private float currentTime;
    private bool ended = false;
    // Start is called before the first frame update
    void Start()
    {
        Time.timeScale = 1f;
        currentTime = levelTime;
        timeOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
