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
    public class SpawnSFXModuleData : SpawnModuleData
    {
        public AudioData audioData = new AudioData
        {
            volume = 1f,
            spatialBlend = 1f,
            pitch = 1f,
            minDistance = 1f,
            maxDistance = 20f
        };
    }

    [Serializable]
    public sealed class SpawnSFXModuleDefinition : ModuleDefinition
    {
        [SerializeField] private SpawnSFXModuleData Data = new SpawnSFXModuleData();

        public override ModuleRuntime Create(AbilityContext context)
        {
            return new SpawnSFXModuleRuntime(
                context,
                Data ?? new SpawnSFXModuleData());
        }
    }

    public sealed class SpawnSFXModuleRuntime : SpawnGOModuleRuntime
    {
        private readonly AudioData _data;

        public SpawnSFXModuleRuntime(AbilityContext context, SpawnSFXModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData != null
                ? spawnData.audioData
                : new AudioData
                {
                    volume = 1f,
                    spatialBlend = 1f,
                    pitch = 1f,
                    minDistance = 1f,
                    maxDistance = 20f
                };
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            if (_data.audioClip == null)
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
