using Il2Cpp;
using System.Collections;
using UnityEngine;

namespace VoidLib2
{
    // made this out of spite lmao

    public class ChirpList : IDictionary<string, AudioClip>
    {
        public ChirpList(DialogueManager manager) => _manager = manager;

        private readonly DialogueManager _manager;

        public AudioClip this[string speakerName]
        {
            get
            {
                ChirpData data = _manager.chirpList
                    .ToArray()
                    .FirstOrDefault(x => x.speakerName == speakerName)
                    ?? throw new KeyNotFoundException($"Key '{speakerName}' was not found.");

                return data.chirpSound;
            }
            set
            {
                for (int i = 0; i < _manager.chirpList.Count; i++)
                {
                    if (_manager.chirpList[i].speakerName == speakerName)
                    {
                        _manager.chirpList[i].chirpSound = value;
                        return;
                    }
                }

                _manager.chirpList.Add(new ChirpData
                {
                    speakerName = speakerName,
                    chirpSound = value
                });
            }
        }

        public bool TryGetValue(string speakerName, out AudioClip clip)
        {
            ChirpData data = _manager.chirpList
                .ToArray()
                .FirstOrDefault(x => x.speakerName == speakerName)!;

            if (data != null)
            {
                clip = data.chirpSound;
                return true;
            }

            clip = null!;
            return false;
        }

        public bool ContainsKey(string speakerName)
        {
            return _manager.chirpList.ToArray().Any(x => x.speakerName == speakerName);
        }

        public bool Contains(KeyValuePair<string, AudioClip> item)
        {
            return _manager.chirpList.ToArray().Any(x =>
                x.speakerName == item.Key &&
                EqualityComparer<AudioClip>.Default.Equals(x.chirpSound, item.Value));
        }

        public void CopyTo(KeyValuePair<string, AudioClip>[] array, int arrayIndex)
        {
            foreach (ChirpData chirp in _manager.chirpList)
            {
                array[arrayIndex++] = new KeyValuePair<string, AudioClip>(
                    chirp.speakerName,
                    chirp.chirpSound
                );
            }
        }

        public void Add(string speakerName, AudioClip clip)
        {
            if (ContainsKey(speakerName))
                throw new ArgumentException($"Key '{speakerName}' already exists.");

            _manager.chirpList.Add(new ChirpData
            {
                speakerName = speakerName,
                chirpSound = clip
            });
        }

        public IEnumerator<KeyValuePair<string, AudioClip>> GetEnumerator()
        {
            foreach (ChirpData chirp in _manager.chirpList)
            {
                yield return new KeyValuePair<string, AudioClip>(
                    chirp.speakerName,
                    chirp.chirpSound
                );
            }
        }

        public IEnumerable<string> Keys =>
            _manager.chirpList.ToArray().Select(x => x.speakerName);

        public IEnumerable<AudioClip> Values =>
            _manager.chirpList.ToArray().Select(x => x.chirpSound);

        ICollection<string> IDictionary<string, AudioClip>.Keys =>
            _manager.chirpList.ToArray().Select(x => x.speakerName).ToList();

        ICollection<AudioClip> IDictionary<string, AudioClip>.Values =>
            _manager.chirpList.ToArray().Select(x => x.chirpSound).ToList();

        public int Count => _manager.chirpList.Count;

        public bool IsReadOnly => false;

        AudioClip IDictionary<string, AudioClip>.this[string key]
        {
            get => this[key];
            set => this[key] = value;
        }

        public void Clear()
        {
            _manager.chirpList.Clear();
        }

        bool IDictionary<string, AudioClip>.Remove(string speakerName)
        {
            for (int i = 0; i < _manager.chirpList.Count; i++)
            {
                if (_manager.chirpList[i].speakerName == speakerName)
                {
                    _manager.chirpList.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        public void Add(KeyValuePair<string, AudioClip> item)
        {
            Add(item.Key, item.Value);
        }

        public bool Remove(KeyValuePair<string, AudioClip> item)
        {
            for (int i = 0; i < _manager.chirpList.Count; i++)
            {
                ChirpData data = _manager.chirpList[i];

                if (data.speakerName == item.Key &&
                    EqualityComparer<AudioClip>.Default.Equals(data.chirpSound, item.Value))
                {
                    _manager.chirpList.RemoveAt(i);
                    return true;
                }
            }

            return false;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
