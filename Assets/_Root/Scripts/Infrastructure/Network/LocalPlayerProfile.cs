using Core.Infrastructure.Launch;
using System;

namespace Core.Network
{
    public class LocalPlayerProfile
    {
        public string Name { get; set; }
        /// <summary>
        /// Lives only in runtime. New launch gives new id. Made due to limitations of local test,
        /// as PlayersPrefs shared for all instances
        /// </summary>
        public string PlayerId { get; }


        public LocalPlayerProfile(LaunchOptions options)
        {
            Name = PlayerNameValidator.TryNormalize(options.PlayerName, out string name, out _)
                 ? name
                 : $"Player{UnityEngine.Random.Range(1000, 10000)}";

            PlayerId = string.IsNullOrWhiteSpace(options.PlayerIdOverride)
                     ? Guid.NewGuid().ToString("N")
                     : options.PlayerIdOverride.Trim();
        }
    }
}
