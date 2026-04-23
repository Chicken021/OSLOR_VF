using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class EnemyBehaviour : MonoBehaviour {

    [Header("Sprites")]
    [SerializeField] SpriteRenderer _sprite;
    [SerializeField] Sprite[] _skins;

    [Header("Attributes")]
    [SerializeField] float _speed;
    [SerializeField] int _health;

    [Header("Reference")]
    [SerializeField] Transform _target;
    NavMeshAgent _agent;

    private void Awake() {
        _agent = GetComponent<NavMeshAgent>();

    }
    private void Start(){
        SetUpEnemy();
    }

    private void Update(){
        _agent.SetDestination(_target.position);
    }



    void SetUpEnemy(){
        if (_skins.Length > 0 && _sprite != null)
        {
            _sprite.sprite = _skins[Random.Range(0, _skins.Length)];
        }
        GameObject goal = GameObject.FindGameObjectWithTag("Goal");
        if (goal != null) _target = goal.transform;

        _agent.updateRotation = false;
        _agent.updateUpAxis = false;
        _agent.speed = _speed;
    }

    public void TakeDamage(){
        _health--;
        if (_health < 0){
            Debug.Log("Enemigo Destruido");
            Destroy(gameObject);
        }
    }

}
