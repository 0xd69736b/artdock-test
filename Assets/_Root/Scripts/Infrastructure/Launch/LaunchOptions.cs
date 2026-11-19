using System;

namespace Core.Infrastructure.Launch
{

    public enum LaunchMode
    {
        Menu,
        Host,
        Client
    }

    /// <summary>
    /// Settings passed on the command line, e.g.
    /// <c>artdock-test.exe -mode client -address 192.168.0.10:7777 -name Bob</c>.
    /// The address is in the active transport's format and is validated by the transport adapter.
    /// Test-only: <c>-loadDelay 10</c> makes this instance hang for 10 s while loading the Game scene.
    /// </summary>
    public sealed class LaunchOptions
    {
        // Must stay below the transport's disconnect timeout (30 s), otherwise the host drops the sleeping client.
        private const int MAX_LOAD_DELAY_SECONDS = 25;

        public LaunchMode Mode { get; private set; } = LaunchMode.Menu;
        public string Address { get; private set; }
        public string PlayerName { get; private set; }
        public int LoadDelaySeconds { get; private set; }

        public static LaunchOptions FromCommandLine() => Parse(Environment.GetCommandLineArgs());

        public static LaunchOptions Parse(string[] args)
        {
            var options = new LaunchOptions();
            if (args == null)
                return options;

            for (int i = 0; i < args.Length; i++)
            {
                string value = i + 1 < args.Length ? args[i + 1] : null;

                switch (args[i].ToLowerInvariant())
                {
                    case "-mode":
                        if (Enum.TryParse(value, true, out LaunchMode mode))
                            options.Mode = mode;
                        break;
                    case "-address":
                        options.Address = value;
                        break;
                    case "-name":
                        options.PlayerName = value;
                        break;
                    case "-loaddelay":
                        if (int.TryParse(value, out int delay))
                            options.LoadDelaySeconds = Math.Clamp(delay, 0, MAX_LOAD_DELAY_SECONDS);
                        break;
                }
            }

            return options;
        }

        public override string ToString() =>
            $"mode {Mode}, address {Address ?? "-"}, name {PlayerName ?? "-"}, loadDelay {LoadDelaySeconds}";
    }

}
