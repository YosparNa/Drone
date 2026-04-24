using System;
using System.Collections.Generic;
using UnityEngine;

namespace GraduationProject.Training
{
    [CreateAssetMenu(fileName = "TrainingCatalog", menuName = "Graduation Project/Training Catalog")]
    public class TrainingCatalog : ScriptableObject
    {
        [Serializable]
        public class LevelEntry
        {
            public string Id;
            public string DisplayName;
            public string SceneName;
            [TextArea] public string Description;
        }

        [Serializable]
        public class DroneEntry
        {
            public string Id;
            public string DisplayName;
            public GameObject Prefab;
            [TextArea] public string Description;
        }

        [SerializeField] private List<LevelEntry> _levels = new List<LevelEntry>();
        [SerializeField] private List<DroneEntry> _drones = new List<DroneEntry>();

        public IReadOnlyList<LevelEntry> Levels
        {
            get { return _levels; }
        }

        public IReadOnlyList<DroneEntry> Drones
        {
            get { return _drones; }
        }

        public static TrainingCatalog Load()
        {
            return Resources.Load<TrainingCatalog>("TrainingCatalog");
        }

        public LevelEntry GetLevel(int index)
        {
            if (_levels.Count == 0)
            {
                return null;
            }

            index = Mathf.Clamp(index, 0, _levels.Count - 1);
            return _levels[index];
        }

        public int GetLevelIndexBySceneName(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                return -1;
            }

            for (int i = 0; i < _levels.Count; i++)
            {
                if (_levels[i] != null && _levels[i].SceneName == sceneName)
                {
                    return i;
                }
            }

            return -1;
        }

        public DroneEntry GetDrone(int index)
        {
            if (_drones.Count == 0)
            {
                return null;
            }

            index = Mathf.Clamp(index, 0, _drones.Count - 1);
            return _drones[index];
        }
    }
}
