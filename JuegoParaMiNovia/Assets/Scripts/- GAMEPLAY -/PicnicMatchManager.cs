using System;
using System.Collections;
using UnityEngine;

public class PicnicMatchManager : MonoBehaviour
{
    [SerializeField] private float matchDuration = 300f;
    [SerializeField] private float startQuality = 50f;
    [SerializeField] private GameObject girlfriendCharacter;
    [SerializeField] private ParticleSystem celebrationParticles;
    [SerializeField] private AudioClip voucherSfx;
    [SerializeField] private AudioClip endMatchSfx;

    public event Action<float> OnClockChanged;
    public event Action<float, int> OnStatsChanged;
    public event Action<int> OnVoucherUnlocked;
    public event Action<bool, int, int, float> OnMatchFinished;

    private float _timeLeft, _quality;
    private int _score, _completedTurns, _vouchers;

    private void Start()
    {
        _timeLeft = matchDuration;
        _quality = startQuality;
        if (girlfriendCharacter != null) girlfriendCharacter.SetActive(false);
        OnClockChanged?.Invoke(_timeLeft);
        OnStatsChanged?.Invoke(_quality / 100f, _score);
        StartCoroutine(MatchClockRoutine());
    }

    private IEnumerator MatchClockRoutine()
    {
        while (_timeLeft > 0f && !GameStateManager.Instance.IsGameOver)
        {
            if (!GameStateManager.Instance.IsPaused)
            {
                _timeLeft = Mathf.Max(0f, _timeLeft - Time.deltaTime);
                OnClockChanged?.Invoke(_timeLeft);
            }
            yield return null;
        }
        if (!GameStateManager.Instance.IsGameOver) EndMatch(true);
    }

    public void ModifyStats(float qualityDelta, int scoreDelta)
    {
        if (GameStateManager.Instance.IsGameOver) return;
        _quality = Mathf.Clamp(_quality + qualityDelta, 0f, 100f);
        _score = Mathf.Max(0, _score + scoreDelta);
        OnStatsChanged?.Invoke(_quality / 100f, _score);
        if (_quality <= 0f) EndMatch(false);
    }

    public void HandleTurnEnd(bool success, float turnTimeLeft)
    {
        if (GameStateManager.Instance.IsGameOver) return;
        if (!success) { ModifyStats(-8f, 0); return; }

        int timeBonus = 300 + Mathf.RoundToInt(turnTimeLeft * 10f);
        ModifyStats(12f, timeBonus);
        _completedTurns++;
        if (_completedTurns % 2 == 0 && _vouchers < 6)
        {
            _vouchers++;
            AudioManager.Instance?.PlaySFX(voucherSfx);
            OnVoucherUnlocked?.Invoke(_vouchers);
        }
    }

    public float GetTurnDuration() => _timeLeft > 100f ? 25f : 20f;

    public float GetSpeedMultiplier() => _timeLeft > 200f ? 1f : (_timeLeft > 100f ? 1.25f : 1.4f);

    private void EndMatch(bool victory)
    {
        GameStateManager.Instance.SetGameOverState();
        AudioManager.Instance?.PlaySFX(endMatchSfx);
        if (victory && girlfriendCharacter != null) girlfriendCharacter.SetActive(true);
        if (victory && _quality >= 80f && celebrationParticles != null) celebrationParticles.Play();
        OnMatchFinished?.Invoke(victory, _score, _vouchers, _quality);
    }
}