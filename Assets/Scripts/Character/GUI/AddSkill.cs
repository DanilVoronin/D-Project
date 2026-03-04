using UnityEngine.UI;
using UnityEngine;
using Zenject;
using Skills;

namespace Character.GUI
{
    public class AddSkill : MonoBehaviour
    {
        [SerializeField] private Button _add;
        [SerializeField] private Skill _skill;

        private ISkillManager _skillManager;

        [Inject]
        private void Construct(ISkillManager skillManager)
        {
            _skillManager = skillManager;
            _add.onClick.AddListener(() => { skillManager.AddItem(_skill); });
        }
    }
}
