using System;

namespace Mods
{
    public enum ModRunMode
    {
        SinglePlayer,
        Host,
        Client
    }

    /// <summary>One instance per loaded mod. Implement at most one concrete plugin with a public parameterless constructor.</summary>
    public abstract class ModPlugin
    {
        public virtual void OnModLoad(ModContext context) { }
        public virtual void OnLevelLoad(ModContext context) { }
        public virtual void OnProceduralGenerationComplete(ModContext context, int seed) { }
        public virtual void OnLevelUnload(ModContext context) { }
        public virtual void OnModUnload(ModContext context) { }
    }

    public sealed class ModContext
    {
        private Action<ModProceduralPropDefinition> registerProp;

        internal ModContext(string modId)
        {
            ModId = modId;
        }

        public string ModId { get; }
        public string LevelName { get; internal set; }
        public ModRunMode RunMode { get; internal set; }

        /// <summary>Registers a prop for this mod. Call from OnModLoad.</summary>
        public void RegisterProceduralProp(ModProceduralPropDefinition definition)
        {
            if (registerProp == null)
                throw new InvalidOperationException("Procedural props must be registered during OnModLoad.");
            registerProp(definition);
        }

        internal void SetRegistration(Action<ModProceduralPropDefinition> register)
        {
            registerProp = register;
        }
    }
}
