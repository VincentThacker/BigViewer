using System.Runtime.CompilerServices;

using BigViewer.Core;

namespace BigViewer.Parser
{
    public static class CoreExtensions
    {
        // Enables attaching a SpriteGlu table to each self-consistent ResourceFile. This does not automatically update if any modification is made to the ResourceFile that affects its SpriteGlu data.
        private static readonly ConditionalWeakTable<ResourceFile, SpriteGlu> spriteGlus = new ConditionalWeakTable<ResourceFile, SpriteGlu>();

        public static SpriteGlu GetSpriteGlu(this ResourceFile resourceFile)
        {
            return spriteGlus.GetOrAdd(resourceFile, CreateSpriteGlu);
        }

        public static void RefreshSpriteGlu(this ResourceFile resourceFile)
        {
            spriteGlus.AddOrUpdate(resourceFile, CreateSpriteGlu(resourceFile));
        }

        private static SpriteGlu CreateSpriteGlu(ResourceFile resourceFile) => new SpriteGlu(resourceFile);
    }
}
