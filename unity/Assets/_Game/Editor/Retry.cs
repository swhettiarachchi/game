using System;
using System.Threading;

namespace Game.EditorTools
{
    /// <summary>Repeats a file write while Windows, a virus scan or a file viewer holds the file for a moment.</summary>
    public static class Retry
    {
        public static void Write(Action work)
        {
            for (int attempt = 1; ; attempt++)
            {
                try { work(); return; }
                catch (Exception problem) when (attempt < 12 && (problem is System.IO.IOException || problem is UnityEngine.UnityException))
                {
                    Thread.Sleep(400);
                }
            }
        }
    }
}
