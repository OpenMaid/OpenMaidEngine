using System;
using System.Threading;

namespace Ome.Engine.Natives;

/// <summary>A wait of a build whose text lies in surfaces (<see cref="Text.TextRules.DrawsIntoSurfaces"/>; AGE 0.87D's
/// run-state bits).</summary>
public enum SurfaceTextWait
{
    /// <summary>0x20000000: op 0x6e's run is shown cell by cell.</summary>
    Reveal,
    /// <summary>0x80000000 from op 0x72: the end of a page.</summary>
    Page,
    /// <summary>0x80000000 from op 0xfa: the same poll with no page.</summary>
    Poll,
    /// <summary>0x10000000: op 0x8e's choices.</summary>
    Choice,
}

// The waits of text that lies in surfaces. The interpreter serves them (VirtualMachine.SurfaceText.cs): this native
// blocks until something is due or input arrives, and hands it its turn, as the main loop of AGE 0.87D (0x405fa0) comes
// round to the service of the wait that is on.
public sealed partial class InputAndWaits
{
    /// <summary>
    /// Runs one of the surface text's waits. <paramref name="service"/> gets the engine clock's time and returns when it
    /// is due again (<see cref="long.MaxValue"/> for input alone), or null once the wait is over. A page is counted and
    /// gets its place in the page map unless <paramref name="newPage"/> is false: the wait goes on after a handler.
    /// False when the engine stops first.
    /// </summary>
    public bool WaitForSurfaceText(SurfaceTextWait wait, Func<long, long?> service, bool newPage = true)
    {
        if (wait == SurfaceTextWait.Page && newPage)
        {
            int page = _pages + 1;
            _locator.WaitReached(page);
            _pages = page;
            PostPageNotice();
        }
        Scene scene = _scene;
        scene.SurfaceWait = wait;
        scene.Waiting = wait is SurfaceTextWait.Page or SurfaceTextWait.Poll;
        _timeline?.State(wait switch
        {
            SurfaceTextWait.Reveal => "text-reveal",
            SurfaceTextWait.Page => "input-wait",
            SurfaceTextWait.Poll => "input-poll",
            _ => "choice-wait",
        }, new() { ["page"] = _pages });
        bool scriptSuspended = SuspendScriptForPresentation();
        bool served = false;
        try
        {
            _graphics.RequestPresentation();
            while (!Stopping)
            {
                // A modal loop of the front end's (an open menu or dialog) stops the main loop.
                if (!_frontendModalRelease.IsSet)
                {
                    WaitModal(_frontendModalRelease.WaitHandle, 50);
                    continue;
                }
                if (service(_clock.NowMs) is not long due)
                {
                    served = true;
                    break;
                }
                WaitAnyAndTick(_surfaceWaitHandles ??= [_inputCallbackSignal, _frameSignal],
                               due == long.MaxValue ? Timeout.Infinite : _clock.RealMillisecondsUntil(due, 50));
            }
        }
        finally
        {
            ResumeScriptAfterPresentation(scriptSuspended);
            scene.SurfaceWait = null;
            scene.Waiting = false;
        }
        _graphics.RequestPresentation();
        _timeline?.State("running", new() { ["surface_wait"] = served ? "served" : "stopped" });
        if (wait == SurfaceTextWait.Page) PostPageNotice();
        return served;
    }

    private WaitHandle[]? _surfaceWaitHandles;
}
