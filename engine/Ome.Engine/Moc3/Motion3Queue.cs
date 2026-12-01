namespace Ome.Engine.Moc3;

/// <summary>
/// A motion as it plays (the Framework's motion object, <c>cubism_CubismMotion_create</c>; docs/engine-re.md, "4.85Q's
/// Live2D", "The motions"): the parsed file and what a load sets on it. AGE 4.85Q's op 0x34e makes one for each load
/// (<c>age_live2d_model_load_motion@0x4a8d40</c>), op 0x352 changes the fades of the ones a slot holds, and a queue
/// entry plays it by reference, so a change reaches the entry that plays it.
/// </summary>
public sealed class Motion3Playback(Motion3 data)
{
    public Motion3 Data { get; } = data;
    /// <summary>The fade-in and fade-out in seconds (<c>+0x4</c>, <c>+0x8</c>): the file's until a load sets them.
    /// </summary>
    public float FadeInTime = data.FadeInTime, FadeOutTime = data.FadeOutTime;
    /// <summary>The weight (<c>+0xc</c>, 1) and the offset the start is taken back by (<c>+0x10</c>, 0).</summary>
    public float Weight = 1f, Offset;
    /// <summary>Whether it loops (<c>+0x30</c>, which AGE's load sets) and whether a loop starts its fade-in again
    /// (<c>+0x31</c>, set when made).</summary>
    public bool Loop, LoopFadeIn = true;

    /// <summary><c>cubism_CubismMotion_get_duration@0x570360</c>: -1 while it loops, else the file's.</summary>
    public float Duration => Loop ? -1f : Data.Duration;
}

/// <summary>
/// The motions a model plays (<c>cubism_CubismMotionManager</c> and its queue; docs/engine-re.md, "4.85Q's Live2D",
/// "The motion queue"): entries oldest first, each with its start, fade-in start and end, set at its first update, and
/// a time of its own in seconds that each update advances by the step it is given. Every value is a float computed in
/// the instructions' order. The parameters are written through the pose's setter, which clamps them.
/// </summary>
public sealed class Motion3Queue
{
    private sealed class Entry(Motion3Playback motion)
    {
        public readonly Motion3Playback Motion = motion;
        // cubism_queue_entry_ctor@0x57d3a0: available, not started or finished, the start and end -1.
        public bool Started, Finished;
        public float Start = -1f, FadeInStart, End = -1f, FadeOutSeconds;
        public bool FadeOutRequested;
    }

    private readonly List<Entry> _entries = new();

    /// <summary>The queue's own time in seconds (the manager's <c>+0x4</c>).</summary>
    public float Time { get; private set; }

    /// <summary>The entries queued, finished or not.</summary>
    public int Count => _entries.Count;

    /// <summary><c>cubism_CubismMotionQueueManager_is_finished@0x567d10</c>: no entry left unfinished.</summary>
    public bool IsFinished => _entries.TrueForAll(entry => entry.Finished);

    /// <summary><c>cubism_CubismMotionQueueManager_start_motion@0x567f60</c>: each queued entry is asked to fade out
    /// over its own motion's fade-out, and the motion joins the queue's end.</summary>
    public void Start(Motion3Playback motion)
    {
        foreach (Entry entry in _entries)
        {
            // cubism_queue_entry_request_fade_out@0x57d640
            entry.FadeOutSeconds = entry.Motion.FadeOutTime;
            entry.FadeOutRequested = true;
        }
        _entries.Add(new Entry(motion));
    }

    /// <summary><c>cubism_CubismMotionQueueManager_stop_all_motions@0x568110</c>: every entry deleted at
    /// once.</summary>
    public void StopAll() => _entries.Clear();

    /// <summary><c>cubism_CubismMotionManager_update_motion@0x5682c0</c>: the step added to the queue's time, then each
    /// entry updated at that time, oldest first (<c>cubism_CubismMotionQueueManager_do_update_motion@0x567a80</c>). An
    /// entry is deleted after the update that finished it; one asked to fade out that has no end yet gets one. True
    /// when an entry updated.</summary>
    public bool Update(Moc3Pose pose, float step)
    {
        float time = step + Time;
        Time = time;
        bool updated = false;
        for (int i = 0; i < _entries.Count;)
        {
            Entry entry = _entries[i];
            UpdateEntry(pose, entry, time);
            updated = true;
            if (entry.Finished)
            {
                _entries.RemoveAt(i);
                continue;
            }
            // cubism_queue_entry_fade_out_pending@0x57d5e0 (asked, with no end yet: an end below 0), then
            // cubism_queue_entry_set_end_for_fade_out@0x57d6d0. The length it is given is whether the entry's fade-out
            // is not 0, as a float (cubism_queue_entry_has_fade_out@0x57d520 returns that bool), not the fade-out.
            if (entry.FadeOutRequested && 0f > entry.End)
            {
                float end = (entry.FadeOutSeconds != 0f ? 1f : 0f) + time;
                if (entry.End < 0f || end < entry.End) entry.End = end;
            }
            i++;
        }
        return updated;
    }

    // cubism_ACubismMotion_update_parameters@0x5673f0: the first update starts the entry (its start the time less the
    // offset, its fade-in from now, its end the start plus a duration above 0, else -1); the fade-in and fade-out
    // weights; the motion's update; an end above 0 that the time has passed finishes the entry.
    private static void UpdateEntry(Moc3Pose pose, Entry entry, float time)
    {
        if (entry.Finished) return;
        Motion3Playback motion = entry.Motion;
        if (!entry.Started)
        {
            entry.Started = true;
            entry.Start = time - motion.Offset;
            entry.FadeInStart = time;
            float duration = motion.Duration;
            if (entry.End < 0f) entry.End = 0f < duration ? entry.Start + duration : -1f;
        }
        float fadeIn = motion.FadeInTime == 0f ? 1f : Ease((time - entry.FadeInStart) / motion.FadeInTime);
        float fadeOut = motion.FadeOutTime != 0f && 0f <= entry.End
            ? Motion3.EaseSine((entry.End - time) / motion.FadeOutTime)
            : 1f;
        float weight = fadeIn * motion.Weight * fadeOut;
        DoUpdate(pose, entry, time, weight);
        if (0f < entry.End && entry.End < time) entry.Finished = true;
    }

    // cubism_CubismMotion_do_update_parameters@0x56f950: the time since the start (at least 0), less the duration while
    // it is longer for a looping motion; the curves in the file's order, each kind's run in turn (the model's, the
    // parameters', the part opacities'), each run ending at the first curve of another kind. A parameter curve writes
    // (value - current) × weight + current, or with its own fades (value - current) × the motion's weight × fade-in ×
    // fade-out + current; a part opacity curve writes its value to the parameter of that id, unweighted. At the
    // duration a one-shot motion finishes and a looping one starts again from the time (and its fade-in, when it fades
    // in again).
    private static void DoUpdate(Moc3Pose pose, Entry entry, float time, float weight)
    {
        Motion3Playback motion = entry.Motion;
        Motion3 data = motion.Data;
        float elapsed = time - entry.Start;
        if (!(0f <= elapsed)) elapsed = 0f;
        // The motion's own fades, which a curve with one fade of its own takes for the other.
        float fadeIn = 1f;
        if (0f < motion.FadeInTime) fadeIn = Ease((time - entry.FadeInStart) / motion.FadeInTime);
        float fadeOut = 1f;
        if (!(motion.FadeOutTime <= 0f) && !(entry.End < 0f)) fadeOut = Ease((entry.End - time) / motion.FadeOutTime);
        float at = elapsed;
        if (motion.Loop)
            while (data.Duration < at) at -= data.Duration;

        Motion3Curve[] curves = data.Curves;
        int c = 0;
        while (c < curves.Length && curves[c].Target == Motion3Target.Model) c++;  // the eye blink and lip sync: none
        for (; c < curves.Length && curves[c].Target == Motion3Target.Parameter; c++)
        {
            Motion3Curve curve = curves[c];
            int index = pose.ParameterIndex(curve.Id);
            float current = pose.GetParameter(index);
            float value = data.Evaluate(curve, at);
            float delta;
            if (0f <= curve.FadeInTime)
            {
                float curveIn = curve.FadeInTime == 0f ? 1f : Ease((time - entry.FadeInStart) / curve.FadeInTime);
                delta = (value - current) * motion.Weight * curveIn * CurveFadeOut(curve, entry, time, fadeOut);
            }
            else if (0f < curve.FadeOutTime || curve.FadeOutTime == 0f)
                delta = (value - current) * motion.Weight * fadeIn * CurveFadeOut(curve, entry, time, fadeOut);
            else
                delta = (value - current) * weight;
            pose.SetParameter(index, delta + current);
        }
        for (; c < curves.Length && curves[c].Target == Motion3Target.PartOpacity; c++)
        {
            Motion3Curve curve = curves[c];
            pose.SetParameter(pose.ParameterIndex(curve.Id), data.Evaluate(curve, at));
        }
        if (data.Duration <= elapsed)
        {
            if (!motion.Loop) entry.Finished = true;
            else
            {
                entry.Start = time;
                if (motion.LoopFadeIn) entry.FadeInStart = time;
            }
        }
    }

    // A curve's fade-out: the motion's when the curve has none, else 1 when it is 0 or the entry has no end, else its
    // eased share of it before the end.
    private static float CurveFadeOut(Motion3Curve curve, Entry entry, float time, float motionFadeOut)
    {
        if (!(0f <= curve.FadeOutTime)) return motionFadeOut;
        if (curve.FadeOutTime == 0f || !(0f <= entry.End)) return 1f;
        return Ease((entry.End - time) / curve.FadeOutTime);
    }

    // The sine ease the compiler inlined where these fades are taken: 0 unless the share is at least 0 (so for NaN
    // too), 1 above 1, else as Motion3.EaseSine.
    private static float Ease(float x) => 0f <= x ? Motion3.EaseSine(x) : 0f;
}
