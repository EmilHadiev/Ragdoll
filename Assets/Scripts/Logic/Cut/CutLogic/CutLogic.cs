using System;
using UnityEngine;
using Zenject;

public class CutLogic : IInitializable, IDisposable, ITickable
{
    private readonly ICutMouseBehaviour _mouseBehaviour;

    private readonly Camera _camera;
    private readonly RaycastHit[] _targets;

    private readonly int _maxDistance;

    private bool _isWorking;
    private int _countTargets;

    public CutLogic(ICutMouseBehaviour mouseBehaviour, PlayerData playerData)
    {
        _mouseBehaviour = mouseBehaviour;
        _camera = Camera.main;
        _maxDistance = playerData.AttackDistance;

        _targets = new RaycastHit[playerData.MaxAttackTargets];
    }

    public void Initialize()
    {
        _mouseBehaviour.CutStarted += OnCutStarted;
        _mouseBehaviour.CutEnded += OnCutEnded;
    }

    public void Dispose()
    {
        _mouseBehaviour.CutStarted -= OnCutStarted;
        _mouseBehaviour.CutEnded -= OnCutEnded;
    }

    public void Tick()
    {
        if (_isWorking == false)
            return;

        _countTargets = GetCountTargets();

        if (_countTargets == 0)
            return;

        for (int i = 0; i < _countTargets; i++)
        {
            Collider collider = _targets[i].collider;

            if (collider.TryGetComponent(out ICuttable cuttable))
            {
                cuttable.TryActivateCut();
            }
        }        
    }

    private void OnCutStarted()
    {
        _isWorking = true;
    }

    private void OnCutEnded()
    {
        _isWorking = false;
        ClearTargets();
    }

    private int GetCountTargets()
    {
        Ray ray = _camera.ScreenPointToRay(Input.mousePosition);
        return Physics.RaycastNonAlloc(ray, _targets, _maxDistance, GetLayer());
    }

    private int GetLayer()
    {
        return LayerMask.GetMask(CustomLayer.Building);
    }

    private void ClearTargets()
    {
        Array.Clear(_targets, 0, _targets.Length);

        _countTargets = 0;
    }
}