using UnityEngine;

public class LevelInitializer : MonoBehaviour
{
    private void Start()
    {
        IGameplayManager gameplayManager = ServiceLocator.Get<IGameplayManager>();
        gameplayManager.StartLevel();
    }
}