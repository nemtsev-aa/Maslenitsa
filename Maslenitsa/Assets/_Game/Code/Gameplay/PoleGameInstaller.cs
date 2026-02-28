using UnityEngine;
using Zenject;

public sealed class PoleGameInstaller : MonoInstaller {

    [SerializeField] private PoleMechanicConfig _config;
    [SerializeField] private GameplayUI _gameplayUI;

    [Header("Music")]
    [SerializeField] private MusicManager _musicManager;
    [SerializeField] private SongConfigs _songConfigs;
    
    public override void InstallBindings() {

        Container.BindInterfacesAndSelfTo<PoleInputService>()
                 .AsSingle()
                 .NonLazy();

        Container.Bind<SongConfigs>()
                 .FromInstance(_songConfigs)
                 .AsSingle();

        Container.Bind<MusicManager>()
                 .FromInstance(_musicManager)
                 .AsSingle();

        Container.Bind<PoleMechanic>()
                 .AsSingle()
                 .WithArguments(_config)
                 .NonLazy();

        Container.Bind<GameplayUI>()
                 .FromInstance(_gameplayUI)
                 .AsSingle();

        Container.Bind<GameProcessUI>()
                 .FromInstance(_gameplayUI.GameProcessUI)
                 .AsSingle();

        Container.Bind<WinPanel>()
                 .FromInstance(_gameplayUI.WinPanel)
                 .AsSingle();

        Container.Bind<LosePanel>()
                 .FromInstance(_gameplayUI.LosePanel)
                 .AsSingle();


    }
}
