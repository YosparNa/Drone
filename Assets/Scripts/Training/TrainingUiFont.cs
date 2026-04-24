using UnityEngine;

namespace GraduationProject.Training
{
    public static class TrainingUiFont
    {
        private static Font _cachedFont;

        public static Font Get()
        {
            if (_cachedFont == null)
            {
                _cachedFont = Font.CreateDynamicFontFromOSFont(
                    new string[] { "Microsoft YaHei", "SimHei", "DengXian", "SimSun", "Arial" },
                    16);
            }

            if (_cachedFont == null)
            {
                _cachedFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return _cachedFont;
        }
    }
}
