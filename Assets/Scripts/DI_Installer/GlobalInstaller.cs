using Zenject;

public class GlobalInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        InstallAddresablles();
        InstallFactory();
    }

    private void InstallAddresablles()
    {
        Container.BindInterfacesTo<AddressablesLoader>().AsSingle();
    }

    private void InstallFactory()
    {
        Container.BindInterfacesTo<Factory>().AsSingle();
    }
}