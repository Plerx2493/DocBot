using System;
using System.Threading;
using System.Threading.Tasks;
using DSharpPlus.Entities;

namespace OoLunar.DocBot.Interactivity.Moments.Idle
{
    public abstract record IdleMoment
    {
        public required Ulid Id { get; init; }
        public required ulong AuthorId { get; init; }
        public required CancellationToken CancellationToken { get; set; }
        public DiscordMessage? Message { get; set; }

        public abstract ValueTask HandleAsync(Procrastinator procrastinator, DiscordInteraction interaction);
        public abstract ValueTask TimedOutAsync(Procrastinator procrastinator);
    }
}
