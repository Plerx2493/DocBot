using System;
using System.Collections.Generic;
using DSharpPlus.Entities;

namespace OoLunar.DocBot.Interactivity
{
    public static class ExtensionMethods
    {
        public static IEnumerable<DiscordComponent> Mutate<T>(this IEnumerable<DiscordComponent> source, Predicate<T> filter, Func<T, T> mutation) where T : DiscordComponent
        {
            foreach (DiscordComponent component in source)
            {
                yield return component switch
                {
                    T target => filter(target) ? mutation(target) : target,
                    DiscordActionRowComponent actionRow => new DiscordActionRowComponent(actionRow.Components.Mutate(filter, mutation)),
                    _ => component
                };
            }
        }

        public static T AddActionRowComponents<T>(this BaseDiscordMessageBuilder<T> builder, IEnumerable<DiscordComponent> components) where T : BaseDiscordMessageBuilder<T>
        {
            // Interactivity messages don't use V2 components, so every top-level component is an action row.
            foreach (DiscordComponent component in components)
            {
                builder.AddActionRowComponent((DiscordActionRowComponent)component);
            }

            return (T)builder;
        }
    }
}
