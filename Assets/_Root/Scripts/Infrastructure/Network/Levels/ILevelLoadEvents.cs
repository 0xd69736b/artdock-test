using System;

namespace Core.Network.Levels
{
    public interface ILevelLoadEvents
    {
        event Action LevelReady;
    }
}
