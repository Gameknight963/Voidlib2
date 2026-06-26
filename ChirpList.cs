using Il2Cpp;
using UnityEngine;

namespace VoidLib2
{
    // made this out of spite lmao

    public class ChirpList
    {
        public ChirpList(DialogueManager manager) => _manager = manager;

        private readonly DialogueManager _manager;

        public AudioClip? this[string speakerName] =>
            _manager.chirpList.ToArray().FirstOrDefault(x => x.speakerName == speakerName)?.chirpSound;

        public bool TryGetValue(string speakerName, out AudioClip? clip)
        {
            clip = this[speakerName];
            return clip != null;
        }

        public void Add(string speakerName, AudioClip clip)
        {
            ChirpData? existing = _manager.chirpList.ToArray().FirstOrDefault(x => x.speakerName == speakerName);
            if (existing != null)
                existing.chirpSound = clip;
            else
                _manager.chirpList.Add(new ChirpData { speakerName = speakerName, chirpSound = clip });
        }

        public void Remove(string speakerName)
        {
            ChirpData? existing = _manager.chirpList.ToArray().FirstOrDefault(x => x.speakerName == speakerName);
            if (existing != null)
                _manager.chirpList.Remove(existing);
        }
    }
}
