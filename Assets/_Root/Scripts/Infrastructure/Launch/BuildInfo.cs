using UnityEngine;

namespace Core.Infrastructure.Launch
{
    public class BuildInfo
    {
        public string Version { get; }

        public BuildInfo(LaunchOptions options)
        {
            Version = string.IsNullOrWhiteSpace(options.BuildVersionOverride)
                    ? Application.version
                    : options.BuildVersionOverride.Trim();
        }
    }
}
