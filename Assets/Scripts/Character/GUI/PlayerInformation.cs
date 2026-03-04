using UnityEngine;
using TMPro;
using Zenject;

namespace Character.GUI
{
    public class PlayerInformation : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _nickname;
        [SerializeField] private TextMeshProUGUI _lives;

        [Inject]
        private void Construct(IPlayer player)
        {
            _nickname.text = $"Nickname: {player.Nickname}";
            _lives.text = $"Lives: {player.Lives}";
        }
    }
}
