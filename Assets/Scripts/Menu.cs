using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private GameObject _startPanel;
    [SerializeField] private GameObject _gameoverPanel;
    [SerializeField] private TMP_InputField _inputField;
    [SerializeField] private Spawner _spawner;
    [SerializeField] private TMP_Text _enemyCountText;

    public static Action action;

    void Start()
    {
        _startPanel.SetActive(true);
        Time.timeScale = 0;
        action += GameOver;
    }

    public void StartGame()
    {
        Time.timeScale = 1;
        _startPanel.SetActive(false);

        _enemyCountText.text = _inputField.text;
        _spawner.GetCount(_enemyCountText);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void GameOver()
    {
        if (_gameoverPanel != null)
            _gameoverPanel.SetActive(true);
        Time.timeScale = 0;
    }
}
