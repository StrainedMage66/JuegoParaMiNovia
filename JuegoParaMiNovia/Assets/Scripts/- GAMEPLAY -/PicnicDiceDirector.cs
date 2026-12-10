using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PicnicDiceDirector : MonoBehaviour
{
    [SerializeField] private PicnicMatchManager matchManager;
    [SerializeField] private DiceFaceData[] diceFaces;
    [SerializeField] private Transform diceTransform, blanketCenter;
    [SerializeField] private Transform[] faceSpawnGroups;
    [SerializeField] private GameObject[] blanketProps;
    [SerializeField] private AudioClip diceRollSfx;

    public event Action<DiceFaceData, float> OnDiceTurnStarted;
    public event Action<float> OnTurnTimerTick;

    private readonly List<GameObject> _spawned = new List<GameObject>();
    private DiceFaceData _currentFace;
    private int _remainingTargets, _lastIndex = -1;
    private bool _turnActive;

    private void Start()
    {
        if (GameStateManager.Instance != null) GameStateManager.Instance.OnPauseChanged += OnPause;
        StartCoroutine(DiceLoopRoutine());
    }
    private void OnDisable() { if (GameStateManager.Instance != null) GameStateManager.Instance.OnPauseChanged -= OnPause; }
    private bool IsPaused() => GameStateManager.Instance != null && (GameStateManager.Instance.IsPaused || GameStateManager.Instance.IsGameOver);

    private IEnumerator DiceLoopRoutine()
    {
        while (GameStateManager.Instance == null || !GameStateManager.Instance.IsGameOver)
        {
            int idx;
            do { idx = UnityEngine.Random.Range(0, diceFaces.Length); } while (idx == _lastIndex && diceFaces.Length > 1);
            _lastIndex = idx;
            _currentFace = diceFaces[idx];
            AudioManager.Instance?.PlaySFX(diceRollSfx);
            yield return RollDiceVisual(_currentFace.targetEulerAngles, 2.2f);

            SpawnEntities(_currentFace, idx);
            float timer = matchManager.GetTurnDuration();
            _turnActive = true;
            OnDiceTurnStarted?.Invoke(_currentFace, timer);

            while (timer > 0f && _remainingTargets > 0 && !GameStateManager.Instance.IsGameOver)
            {
                if (!IsPaused()) { timer -= Time.deltaTime; OnTurnTimerTick?.Invoke(Mathf.Max(0f, timer)); }
                yield return null;
            }
            _turnActive = false;
            ClearSpawned();
            if (GameStateManager.Instance.IsGameOver) yield break;

            bool success = _remainingTargets <= 0;
            if (success && idx < blanketProps.Length && blanketProps[idx] != null) blanketProps[idx].SetActive(true);
            matchManager.HandleTurnEnd(success, timer);
        }
    }

    private IEnumerator RollDiceVisual(Vector3 targetEuler, float duration)
    {
        Quaternion startRot = diceTransform.rotation, endRot = Quaternion.Euler(targetEuler);
        for (float t = 0f; t < duration;)
        {
            if (!IsPaused())
            {
                t += Time.deltaTime;
                float spin = (1f - Mathf.Clamp01(t / duration)) * 720f;
                diceTransform.rotation = Quaternion.Slerp(startRot, endRot, t / duration) * Quaternion.Euler(spin, spin * 0.5f, 0f);
            }
            yield return null;
        }
        diceTransform.rotation = endRot;
    }

    private void SpawnEntities(DiceFaceData face, int faceIndex)
    {
        ClearSpawned();
        Transform group = faceSpawnGroups[faceIndex % faceSpawnGroups.Length];
        int count = Mathf.Max(1, group.childCount);
        _remainingTargets = face.baseTargetCount + (face.bonusPrefab != null ? face.bonusTargetCount : 0);

        for (int i = 0; i < _remainingTargets; i++)
        {
            GameObject prefab = (i < face.baseTargetCount) ? face.spawnPrefab : face.bonusPrefab;
            Transform pt = group.childCount > 0 ? group.GetChild(i % count) : group;
            GameObject obj = Instantiate(prefab, pt.position, Quaternion.identity);
            _spawned.Add(obj);
            if (obj.TryGetComponent<Rigidbody>(out var rb) && face.moveSpeed > 0f)
            {
                Vector3 dir = face.isThreat ? (blanketCenter.position - pt.position) : UnityEngine.Random.insideUnitSphere;
                dir.y = 0f;
                rb.linearVelocity = dir.normalized * face.moveSpeed * matchManager.GetSpeedMultiplier();
            }
        }
    }

    public void ResolveTarget(GameObject target)
    {
        if (!_turnActive || _currentFace == null) return;
        if (target != null) { _spawned.Remove(target); Destroy(target); }
        _remainingTargets--;
        matchManager.ModifyStats(2f, _currentFace.pointsPerTarget);
    }

    private void ClearSpawned() { foreach (var obj in _spawned) if (obj != null) Destroy(obj); _spawned.Clear(); }

    private void OnTriggerStay(Collider other)
    {
        if (_turnActive && !IsPaused() && other.CompareTag("Threat")) matchManager.ModifyStats(-4f * Time.fixedDeltaTime, 0);
    }
    private void OnPause(bool paused)
    {
        foreach (var obj in _spawned)
            if (obj != null && obj.TryGetComponent<Rigidbody>(out var rb))
                rb.constraints = paused ? RigidbodyConstraints.FreezeAll : (RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY);
    }
}