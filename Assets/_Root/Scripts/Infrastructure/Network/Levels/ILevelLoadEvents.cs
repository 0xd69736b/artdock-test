using System;

namespace Core.Network.Levels
{
    interface ILevelLoadEvents
    {
        event Action LevelReady;
    }
}
