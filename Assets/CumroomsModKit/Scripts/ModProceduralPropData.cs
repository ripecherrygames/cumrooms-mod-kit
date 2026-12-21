using UnityEngine;

namespace Mods
{
    [CreateAssetMenu(menuName = "Cumrooms Mod Kit/Procedural Prop", fileName = "Procedural Prop")]
    public sealed class ModProceduralPropData : ScriptableObject
    {
        public ModProceduralPropDefinition definition = new ModProceduralPropDefinition();
    }
}
