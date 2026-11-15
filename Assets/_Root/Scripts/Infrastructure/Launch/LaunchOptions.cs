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
    /// <c>artdock-test.exe -mode client -address 192.168.0.10 -port 7777 -name Bob</c>.
    /// Values are stored as typed; they are validated by whoever uses them, so the menu and the
    /// auto start report bad input the same way. Null means "not set".
    /// </summary>
    public sealed class LaunchOptions
    {
        public LaunchMode Mode { get; private set; } = LaunchMode.Menu;
        public string Address { get; private set; }
        public string Port { get; private set; }
        public string PlayerName { get; private set; }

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
                    case "-port":
                        options.Port = value;
                        break;
                    case "-name":
                        options.PlayerName = value;
                        break;
                }
            }

            return options;
        }

        public override string ToString() =>
            $"mode {Mode}, address {Address ?? "-"}, port {Port ?? "-"}, name {PlayerName ?? "-"}";
    }

}
