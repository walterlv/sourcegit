using System.Text;
using System.Threading.Tasks;

namespace SourceGit.Commands
{
    public class Remote : Command
    {
        public Remote(string repo)
        {
            WorkingDirectory = repo;
            Context = repo;
        }

        public async Task<bool> AddAsync(string name, string url)
        {
            Args = $"remote add {name.Quoted()} {url.Quoted()}";
            return await ExecAsync();
        }

        public async Task<bool> DeleteAsync(string name)
        {
            Args = $"remote remove {name.Quoted()}";
            return await ExecAsync();
        }

        public async Task<bool> RenameAsync(string name, string to)
        {
            Args = $"remote rename {name.Quoted()} {to.Quoted()}";
            return await ExecAsync();
        }

        public async Task<bool> PruneAsync(string name, string sshKey)
        {
            SSHKey = sshKey;
            Args = $"remote prune {name.Quoted()}";
            return await ExecAsync();
        }

        public async Task<bool> SetURLAsync(string name, string url, bool isDelete, bool isPush)
        {
            var builder = new StringBuilder();
            builder.Append("remote set-url ");
            if (isDelete)
                builder.Append("--delete ");
            if (isPush)
                builder.Append("--push ");
            builder.Append(name.Quoted()).Append(' ').Append(url.Quoted());

            Args = builder.ToString();
            return await ExecAsync();
        }
    }
}
