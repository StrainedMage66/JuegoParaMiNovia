using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance { get; private set; }

    public bool IsPaused { get; private set; }
    public bool IsGameOver { get; private set; }

    public event Action<bool> OnPauseChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        IsPaused = false;
        IsGameOver = false;
    }

    public void TogglePause()
    {
        if (IsGameOver) return;
        SetPaused(!IsPaused);
    }

    public void SetPaused(bool paused)
    {
        if (IsGameOver || IsPaused == paused) return;
        IsPaused = paused;
        OnPauseChanged?.Invoke(IsPaused);
    }

    public void SetGameOverState()
    {
        IsGameOver = true;
        IsPaused = false;
    }

    public void FocusUIElement(GameObject firstSelected)
    {
        if (EventSystem.current == null || firstSelected == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }
}