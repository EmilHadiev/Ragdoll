using System;

public interface ICutMouseBehaviour
{
    event Action CutEnded;
    event Action CutStarted;
}