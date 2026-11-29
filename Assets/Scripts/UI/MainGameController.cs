using UnityEngine;
using TMPro;
using Unity.Cinemachine;

public class MainGameController : MonoBehaviour
{
    [SerializeField] private GameObjectEventChannel _goEvent;
    [SerializeField] private BoolEventChannel _boolEvent;
    [SerializeField] private PlayerDataSO _playerData;
    [SerializeField] private TMP_Text _uiText;

    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private GameObject _playerFollowCam;
    [SerializeField] private GameObject _mainCam;

    [SerializeField] private AudioClip _dyingAudioClip;
    [SerializeField] private ParticleSystem _enemyHitParticle;

    private GameObject _playerBody;

    private float timer = 0f;
    private bool _chasePlayer = false;

    private void OnEnable()
    {
        _goEvent.OnEventTypeRaised += HandleGameObjectEvent;
        if (_playerBody != null)
        {
            _goEvent.RaiseEvent(_playerBody);
        }
    }

    private void Start()
    {
        // Every scene guard has subscribed in Awake before Start publishes the player.
        Instantiate(_mainCam, Vector3.zero, Quaternion.identity);
        _playerBody = Instantiate(_playerPrefab, Vector3.zero, Quaternion.identity);
        GameObject playerFollowCam =  Instantiate(_playerFollowCam, Vector3.zero, Quaternion.identity);
        playerFollowCam.GetComponent<CinemachineCamera>().Target = new CameraTarget
        {
            TrackingTarget = _playerBody.transform.GetChild(0)
        };
        _goEvent.RaiseEvent(_playerBody);
    }
    private void OnDisable()
    {
        _goEvent.OnEventTypeRaised -= HandleGameObjectEvent;
    }

    private void HandleGameObjectEvent(GameObject go, GameObjectEventType eventType)
    {
        switch (eventType)
        {
            case GameObjectEventType.Death:
                AudioSource.PlayClipAtPoint(_dyingAudioClip, go.transform.position);
                break;
            case GameObjectEventType.SpawnParticle:
                Debug.Log($"[GameObjectEventType] - {go.name} at {go.transform.position} on a event of {eventType}");
                if (_enemyHitParticle != null)
                {
                    Instantiate(_enemyHitParticle, go.transform.position, Quaternion.identity);
                }
                break;
            case GameObjectEventType.None:
            default:
                break;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer > 15f)
        {
            _chasePlayer = !_chasePlayer;
            _boolEvent?.RaiseEvent(_chasePlayer);
            UpdateUiText(_chasePlayer);
            timer = 0f;
        }
    }

    private void UpdateUiText(bool status)
    {
        if (_uiText != null && _playerData != null)
        {
            _uiText.text = _playerData.Status.ToString();
        }
    }
}
