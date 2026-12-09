// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Screens.Play.HUD.HitErrorMeters;
using osu.Game.Skinning;

namespace osu.Game.Rulesets.Doosu.Skinning
{
    /// <summary>
    /// Takes the hit error meters out of the HUD: doosu! has no timing, so they would only stand there empty.
    /// </summary>
    public class DoosuSkinTransformer : SkinTransformer
    {
        public DoosuSkinTransformer(ISkin skin)
            : base(skin)
        {
        }

        public override Drawable? GetDrawableComponent(ISkinComponentLookup lookup)
        {
            var drawable = base.GetDrawableComponent(lookup);

            if (lookup is GlobalSkinnableContainerLookup && drawable is Container container)
            {
                removeHitErrorMeters(container);
                // A default layout is only filled in when it loads.
                container.OnLoadComplete += _ => removeHitErrorMeters(container);
            }

            return drawable;
        }

        private static void removeHitErrorMeters(Container container)
        {
            foreach (var meter in container.Children.OfType<HitErrorMeter>().ToArray())
                container.Remove(meter, true);
        }
    }
}
