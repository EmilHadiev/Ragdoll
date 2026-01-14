using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

public class BuldingSpawner : MonoBehaviour
{
    [Inject] private readonly IFactory _factory;

    private void Start()
    {
        SpawnBulding().Forget();
    }

    private async UniTask SpawnBulding()
    {
        var prefab = await _factory.CreateAsync(AssetProvider.Building);
    }
}
