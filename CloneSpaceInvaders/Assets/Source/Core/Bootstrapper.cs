using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [Header("World")]
    [SerializeField] private LoseZone loseZone;
    [Header("Player")]
    [SerializeField] private PlayerMovment playerMovment;
    [SerializeField] private PlayerShoot playerShoot;
    [SerializeField] private PlayerHealth playerHealth;
    [Header("Enemy")]
    [SerializeField] private SpawnEnemies spawnEnemies;
    [SerializeField] private EnemiesMovement enemiesMovement;
    private EnemiesShootController _enemiesShootController;
    private ListEnemy _listEnemy;

    private GameUi _gameUi;
    private GameEndController _gameEndController;
    private ScoreManager _scoreManager;
    private RestartGame _restartGame;

    private InputController _inputController;


    private void Awake()
    {
        _enemiesShootController = GetComponentInChildren<EnemiesShootController>();
        _listEnemy = GetComponentInChildren<ListEnemy>();
        _gameUi = GetComponentInChildren<GameUi>();
        _gameEndController = GetComponentInChildren<GameEndController>();
        _scoreManager = GetComponentInChildren<ScoreManager>();
        _restartGame = GetComponentInChildren<RestartGame>();
        _inputController = GetComponentInChildren<InputController>();
        InitializeUiSystem();
        InitializePlaerSystem();
        InitializeEnemySystem();
        InitializeWorldSystem();
    }

    private void InitializePlaerSystem()
    {
        playerHealth.Initialize(_gameUi, _gameEndController);
        playerMovment.Initialize(_inputController);
        playerShoot.Initialize(_inputController);
    }

    private void InitializeEnemySystem()
    {
        _listEnemy.Initialize(_gameEndController);
        spawnEnemies.Initialize(_enemiesShootController, _listEnemy, _scoreManager);
        enemiesMovement.Initialize();
        _enemiesShootController.Initialize(_listEnemy);
    }
    private void InitializeWorldSystem()
    {
        loseZone.Initialize(_gameEndController);
    }

    private void InitializeUiSystem()
    {
        _scoreManager.Initialize(_gameUi);
        _gameEndController.Initialize(_scoreManager);
        _restartGame.Initialize(_inputController);
    }
}