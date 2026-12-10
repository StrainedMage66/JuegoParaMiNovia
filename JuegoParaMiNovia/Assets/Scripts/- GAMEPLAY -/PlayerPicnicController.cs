using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerPicnicController : MonoBehaviour
{
    [SerializeField] private PicnicDiceDirector diceDirector;
    [SerializeField] private Transform handAnchor;
    [SerializeField] private GameObject umbrellaVisual;
    [SerializeField] private AudioClip actionSfx;
    [SerializeField] private float moveSpeed = 6f, dashSpeed = 13f, interactRadius = 1.8f;

    private Rigidbody _rb;
    private InputActionMap _inputMap;
    private InputAction _moveAction;
    private GameObject _carriedItem;
    private Vector3 _savedVel;
    private bool _canDash = true, _isDashing;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _inputMap = new InputActionMap("Gameplay");
        _moveAction = _inputMap.AddAction("Move", binding: "<Gamepad>/leftStick");
        _moveAction.AddBinding("<Gamepad>/dpad");
        _inputMap.AddAction("Interact", binding: "<Gamepad>/buttonSouth").performed += _ => Interact();
        _inputMap.AddAction("Dash", binding: "<Gamepad>/buttonEast").performed += _ => { if (_canDash && !IsPaused()) StartCoroutine(DashRoutine()); };
        var pauseAction = _inputMap.AddAction("Pause", binding: "<Gamepad>/start");
        pauseAction.AddBinding("<Keyboard>/escape");
        pauseAction.performed += _ => GameStateManager.Instance?.TogglePause();
    }

    private void OnEnable() => _inputMap.Enable();
    private void Start() { if (GameStateManager.Instance != null) GameStateManager.Instance.OnPauseChanged += OnPause; }
    private void OnDisable()
    {
        _inputMap.Disable();
        if (GameStateManager.Instance != null) GameStateManager.Instance.OnPauseChanged -= OnPause;
    }

    private bool IsPaused() => GameStateManager.Instance != null && (GameStateManager.Instance.IsPaused || GameStateManager.Instance.IsGameOver);

    private void FixedUpdate()
    {
        if (IsPaused() || _isDashing) return;
        Vector2 input = _moveAction.ReadValue<Vector2>();
        Vector3 dir = Vector3.ClampMagnitude(new Vector3(input.x, 0f, input.y), 1f);
        _rb.linearVelocity = new Vector3(dir.x * moveSpeed, _rb.linearVelocity.y, dir.z * moveSpeed);
        if (dir.sqrMagnitude > 0.01f)
            _rb.MoveRotation(Quaternion.Slerp(_rb.rotation, Quaternion.LookRotation(dir), 15f * Time.fixedDeltaTime));
    }

    private void Interact()
    {
        if (IsPaused()) return;
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius);
        Collider threat = Array.Find(hits, h => h.CompareTag("Threat"));
        if (threat != null)
        {
            StartCoroutine(FlashUmbrella());
            diceDirector.ResolveTarget(threat.gameObject);
            AudioManager.Instance?.PlaySFX(actionSfx);
            return;
        }
        if (_carriedItem != null)
        {
            if (Array.Exists(hits, h => h.CompareTag("Blanket")))
            {
                Destroy(_carriedItem);
                _carriedItem = null;
                diceDirector.ResolveTarget(null);
                AudioManager.Instance?.PlaySFX(actionSfx);
            }
            return;
        }
        Collider item = Array.Find(hits, h => h.CompareTag("Collectible"));
        if (item == null) return;
        _carriedItem = item.gameObject;
        item.enabled = false;
        if (_carriedItem.TryGetComponent<Rigidbody>(out var itemRb)) itemRb.isKinematic = true;
        _carriedItem.transform.SetParent(handAnchor);
        _carriedItem.transform.localPosition = Vector3.zero;
        AudioManager.Instance?.PlaySFX(actionSfx);
    }

    private IEnumerator DashRoutine()
    {
        _canDash = false; _isDashing = true;
        _rb.linearVelocity = transform.forward * dashSpeed;
        yield return WaitUnpaused(0.18f);
        _isDashing = false;
        yield return WaitUnpaused(1.1f);
        _canDash = true;
    }

    private IEnumerator FlashUmbrella()
    {
        if (umbrellaVisual == null) yield break;
        umbrellaVisual.SetActive(true);
        yield return WaitUnpaused(0.45f);
        umbrellaVisual.SetActive(false);
    }

    private IEnumerator WaitUnpaused(float sec)
    {
        for (float t = 0f; t < sec;) { if (!IsPaused()) t += Time.deltaTime; yield return null; }
    }

    private void OnPause(bool paused)
    {
        if (paused) { _savedVel = _rb.linearVelocity; _rb.linearVelocity = Vector3.zero; }
        else _rb.linearVelocity = _savedVel;
    }
}