using UnityEditor;
using jp.unisakistudio.posingsystemeditor;

namespace jp.unisakistudio.sleeptogethereditor
{
    [InitializeOnLoad]
    internal static class SleepTogetherLocalization
    {
        internal const string CatalogPath = "Packages/jp.unisakistudio.sleeptogether/Editor/Localization/translations.json";
        static SleepTogetherLocalization() => PosingSystemLocalization.RegisterProductCatalog(CatalogPath);
    }
}
