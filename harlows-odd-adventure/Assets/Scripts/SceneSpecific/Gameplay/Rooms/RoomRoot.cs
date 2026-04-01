using UnityEngine;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public abstract class RoomRoot : MonoBehaviour {
        protected SessionModel SessionModel { get; private set; }

        [Inject]
        protected virtual void Construct(SessionModel sessionModel) {
            SessionModel = sessionModel;
        }

        public abstract void Initialize();
    }
}
