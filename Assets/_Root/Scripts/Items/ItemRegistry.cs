using System.Collections.Generic;

namespace Core.Items
{
    /// <summary>All spawned items on this peer; items register themselves on spawn.</summary>
    public class ItemRegistry
    {
        private readonly List<NetworkPhysicalItem> items = new List<NetworkPhysicalItem>();

        public int Count => items.Count;

        public void Add(NetworkPhysicalItem item)
        {
            if (!items.Contains(item))
                items.Add(item);
        }

        public void Remove(NetworkPhysicalItem item)
        {
            items.Remove(item);
        }
    }
}
