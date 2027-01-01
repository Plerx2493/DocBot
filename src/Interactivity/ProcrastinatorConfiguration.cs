using System;
using System.Collections.Generic;
using OoLunar.DocBot.Interactivity.Moments.Pagination;

namespace OoLunar.DocBot.Interactivity
{
    public sealed record ProcrastinatorConfiguration
    {
        public TimeSpan DefaultTimeout { get; init; } = TimeSpan.FromSeconds(30);
        public Dictionary<Type, IComponentCreator> ComponentCreators { get; init; } = new()
        {
            { typeof(IPaginationComponentCreator), new PaginationDefaultComponentCreator() }
        };

        public TComponentCreator GetComponentCreatorOrDefault<TComponentCreator, TDefaultComponentCreator>()
            where TComponentCreator : IComponentCreator
            where TDefaultComponentCreator : TComponentCreator, new()
                => ComponentCreators.TryGetValue(typeof(TComponentCreator), out IComponentCreator? creator)
                    ? (TComponentCreator)creator
                    : new TDefaultComponentCreator();
    }
}
