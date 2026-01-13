using DynamicMeshCutter;
using UnityEngine;

[RequireComponent(typeof(MeshTarget))]
[RequireComponent(typeof(CapsuleCollider))]
public class Building : MonoBehaviour, ICuttable
{
    [SerializeField] private MeshTarget _mesh;

    private void OnValidate()
    {
        _mesh ??= GetComponent<MeshTarget>();
        _mesh.enabled = false;
        _mesh.GameobjectRoot = gameObject;
    }

    public void TryActivateCut()
    {
        if (_mesh.enabled)
            return;

        _mesh.enabled = true;
        Debug.Log("Активирую епта!");
    }

    public void TryDeactivateCut()
    {
        Debug.Log("Обьект уничтожен!");
    }
}