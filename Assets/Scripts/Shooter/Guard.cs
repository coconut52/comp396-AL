using Unity.Behavior;
using UnityEngine;

[RequireComponent(typeof(BehaviorGraphAgent))]
public class Guard : MonoBehaviour
{
    [SerializeField] private BehaviorGraph _graph;
    [SerializeField] private GameObjectEventChannel _goEventChannel;
    private BehaviorGraphAgent _agent;
    private bool _subscribed;

    private void Awake()
    {
        _agent = GetComponent<BehaviorGraphAgent>();
        _graph = _agent.Graph;
        Subscribe();
    }

    private void OnEnable()
    {
        Subscribe();
    }

    private void Subscribe()
    {
        if (!_subscribed && _goEventChannel != null)
        {
            _goEventChannel.OnEventRaised += UpdateGraphReferences;
            _subscribed = true;
        }
    }

    private void OnDisable()
    {
        if (_subscribed)
        {
            _goEventChannel.OnEventRaised -= UpdateGraphReferences;
            _subscribed = false;
        }
    }

    private void UpdateGraphReferences(GameObject goRef)
    {
        // The agent applies this to its own Blackboard, including before its first update.
        _agent.SetVariableValue("EnemyReference", goRef);
        _graph = _agent.Graph;
    }
}
