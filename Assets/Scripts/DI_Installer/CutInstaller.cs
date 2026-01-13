using DynamicMeshCutter;
using System;
using UnityEngine;
using Zenject;

public class CutInstaller : MonoInstaller
{
    [SerializeField] private CustomMouseBehaviour _mouseBehaviour;

    public override void InstallBindings()
    {
        BindMousePosition();
        BindCutPartContainer();
        BindMouseBehaviour();
        BindCutPartExplosion();
        BindCutLogic();
    }

    private void BindCutLogic()
    {
        Container.BindInterfacesAndSelfTo<CutLogic>().AsSingle().NonLazy();
    }

    private void BindCutPartExplosion()
    {
        Container.BindInterfacesTo<CutPartExplosion>().AsSingle();
    }

    private void BindMouseBehaviour()
    {
        Container.BindInterfacesTo<CustomMouseBehaviour>().FromInstance(_mouseBehaviour).AsSingle();
    }

    private void BindCutPartContainer()
    {
        Container.BindInterfacesTo<CutPartContainer>().AsSingle();
    }

    private void BindMousePosition()
    {
        Container.BindInterfacesTo<MousePosition>().AsSingle();
    }
}