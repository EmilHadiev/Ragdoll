using System;

namespace DynamicMeshCutter
{
    public interface ICustomMouseBehaviour
    {
        event Action CutEnded;
        event Action CutStarted;
    }
}