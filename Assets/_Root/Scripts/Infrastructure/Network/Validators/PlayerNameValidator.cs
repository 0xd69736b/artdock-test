
namespace Core.Network
{
    public static class PlayerNameValidator
    {
        // 20 UTF-16 chars take at most 60 UTF-8 bytes, so the name always fits FixedString64Bytes (61 bytes)
        // in the lobby list.
        public const int MAX_LENGTH = 20;

        public static bool TryNormalize(string text, out string name, out string error)
        {
            name = text?.Trim() ?? string.Empty;

            if (name.Length == 0) { error = "Enter a player name."; return false; }
            if (name.Length > MAX_LENGTH) { error = $"Name is longer than {MAX_LENGTH} characters."; return false; }
            foreach (char c in name)
                if (char.IsControl(c)) { error = "Name contains invalid characters."; return false; }

            error = null;
            return true;
        }
    }
}