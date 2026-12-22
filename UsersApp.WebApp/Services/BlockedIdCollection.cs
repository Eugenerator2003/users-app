using ConcurrentCollections;

namespace UsersApp.WebApp.Services
{
    public class BlockedIdCollection
    {
        private readonly ConcurrentHashSet<string> blocked;

        public BlockedIdCollection()
        {
            blocked = new ConcurrentHashSet<string>();
        }

        public bool IsBlocked(string id)
        {
            return blocked.Contains(id);
        }

        public void Block(string id)
        {
            blocked.Add(id);
        }

        public void Unblock(string id)
        {
            blocked.TryRemove(id);
        }
    }
}
