using Core.Infrastructure.Launch;

namespace Core.Network
{
    public class LocalPlayerProfile
    {
        public string Name { get; set; }

        public LocalPlayerProfile(LaunchOptions options)
        {
            Name = PlayerNameValidator.TryNormalize(options.PlayerName, out string name, out _)
                 ? name
                 : $"Player{UnityEngine.Random.Range(1000, 10000)}";
        }
    }
}
