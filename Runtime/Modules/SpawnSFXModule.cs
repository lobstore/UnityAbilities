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
        [SerializeField] private SpawnSFXModuleData Data;

        public override string ValidationError
        {
            get
            {
                if (Data == null)
                    return "SFX module data is not configured.";

                string moduleError = Data.GetValidationError();
                if (!string.IsNullOrEmpty(moduleError))
                    return moduleError;

                if (Data.SpawnData == null)
                    return "Spawn transform/lifetime data is not configured.";

                string spawnError = Data.SpawnData.GetValidationError();
                if (!string.IsNullOrEmpty(spawnError))
                    return spawnError;

                AudioData audio = Data.audioData;
                if (audio.audioClip == null)
                    return "SFX audio clip is required.";
                if (!IsFinite(audio.volume) || !IsFinite(audio.spatialBlend) ||
                    !IsFinite(audio.pitch) || !IsFinite(audio.minDistance) ||
                    !IsFinite(audio.maxDistance))
                {
                    return "SFX settings must contain finite values.";
                }
                if (audio.pitch <= 0f)
                    return "SFX pitch must be greater than zero.";
                if (audio.minDistance < 0f || audio.maxDistance < audio.minDistance)
                    return "SFX distance range is invalid.";

                return null;
            }
        }

        public override ModuleRuntime Create(AbilityContext context)
        {
            if (!string.IsNullOrEmpty(ValidationError))
                throw new InvalidOperationException(ValidationError);

            return new SpawnSFXModuleRuntime(context, Data);
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }
    }

    public sealed class SpawnSFXModuleRuntime : SpawnGOModuleRuntime
    {
        private readonly AudioData _data;

        public SpawnSFXModuleRuntime(AbilityContext context, SpawnSFXModuleData spawnData)
            : base(context, spawnData)
        {
            _data = spawnData.audioData;
        }

        protected override GameObject CreateSpawnedObject(SpawnPoint point)
        {
            GameObject audioObject = new GameObject("Ability SFX - " + _data.audioClip.name);
            AudioSource source = audioObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = _data.audioClip;
            source.volume = Mathf.Clamp01(_data.volume);
            source.spatialBlend = Mathf.Clamp01(_data.spatialBlend);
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