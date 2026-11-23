using UnityEngine;

namespace Core.Player.Input
{
    public interface IPlayerInput
    {
        bool GameplayEnabled { get; set; }
        Vector2 Move { get; }
        Vector2 LookDelta { get; }
        bool JumpPressed { get; }
        bool SprintHeld { get; }
        bool PausePressed { get; }
        bool SpawnItemPressed { get; }
        bool InteractPressed { get; }
        bool ThrowPressed { get; }
        bool DeletePressed { get; }
        bool ChangeColorPressed { get; }
    }
}
