using System;
using UnityEngine;

namespace LOGIYGames.Abilities
{
    [Serializable]
    public struct AudioData
    {
        public AudioClip audioClip;
        [Range(0f, 1f)] public float volume;
        [Range(0f, 1f)] public float spatialBlend;
        [Min(0.01f)] public float pitch;
        [Min(0f)] public float minDistance;
        [Min(0f)] public float maxDistance;
    }
    [Serializable]
    public class AbilityStateStrategySFXSpawnModuleData : AbilityStateStrategySpawnModuleData
    {
        public AudioData audioData = new()
        {
            volume = 1,
            spatialBlend = 1,
            pitch = 1,
            minDistance = 1,
            maxDistance = 20
        };
    }
    [Serializable]
    public sealed class SpawnSFXModuleDefinition : AbilityStateStrategyModuleDefinition
    {

        [SerializeField]
        private AbilityStateStrategySFXSpawnModuleData Data;

        public override AbilityStateStrategyModuleRuntime Create(AbilityContext context)
        {
            return new SpawnSFXModuleRuntime(context, Data);
        }
    }

    public sealed class SpawnSFXModuleRuntime : AbilitySpawnStateStrategyModuleRuntime
    {
        AudioData _data;

        public SpawnSFXModuleRuntime(  AbilityContext context, AbilityStateStrategySFXSpawnModuleData spawnData) : base(context, spawnData)
        {
            _data = spawnData.audioData;
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            if (_data.audioClip== null)
                return null;

            GameObject audioObject = new GameObject("Ability SFX - " + _data.audioClip.name);
            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = _data.audioClip;
            source.volume = _data.volume;
            source.spatialBlend = _data.spatialBlend;
            source.pitch = _data.pitch;
            source.maxDistance = _data.maxDistance;
            source.minDistance = _data.minDistance;
            source.loop = false;
            return audioObject;
        }

        protected override void OnSpawned(GameObject instance, SpawnPoint point)
        {
            AudioSource source = instance.GetComponent<AudioSource>();
            if (source != null)
                source.Play();
        }
    }
}
