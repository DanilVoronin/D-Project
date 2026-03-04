using Zenject;
using UnityEngine;
using Skills;
using Equipments;

namespace Character
{
    public class PlayerInstaller : MonoInstaller
    {
        [SerializeField] GameObject _player;

        public override void InstallBindings()
        {
            Container.Bind<IPlayer>()
                .To<Player>()
                .FromComponentInNewPrefab(_player)
                .AsSingle()
                .NonLazy();

            Container.Bind<IHealth>()
                .To<Health>()
                .FromComponentInNewPrefab(_player)
                .AsSingle();

            Container.Bind<ISkillManager>()
                .To<SkillManager>()
                .FromComponentInNewPrefab(_player)
                .AsSingle();

            Container.Bind<IEquipmentManager>()
                .To<EquipmentManager>()
                .FromComponentInNewPrefab(_player)
                .AsSingle();
        }
    }
}
