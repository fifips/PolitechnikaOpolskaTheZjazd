using System;
using TheZjazd.Game;
using UnityEngine;

namespace TheZjazd.ExamSupervisor
{
    /// <summary>
    /// Quest entry point. Integration: call <see cref="StartExam"/>; listen to <see cref="Finished"/>.
    /// ECTS is paid out once, at the end, into the game's ECTS counter (<see cref="GameSession"/>).
    /// While the exam runs, the HUD shows its countdown and the remaining pool (Pula).
    /// </summary>
    public class ExamSupervisorQuest : MonoBehaviour
    {
        [SerializeField] ExamConfig config = new ExamConfig();
        [SerializeField] ClassroomLayout classroom;
        [SerializeField] ExamUI ui;
        [SerializeField] PlayerControls player;
        [SerializeField] bool startOnPlay = true;
        [SerializeField] RulerSwing ruler;
        [SerializeField] Transform classroomEntry;
        [SerializeField] Transform classroomExit;
        [SerializeField] float interventionRange = 1.2f;
        // 0.7 = the student must be within about 45 degrees of where the player is facing.
        [SerializeField] float minFacingDot = 0.7f;

        ExamSession _session;
        bool _showingResult;
        // Values from before the summary froze the game, restored when it closes.
        float _savedTimeScale = 1f;
        bool _savedInputEnabled = true;

        public event Action<ExamResult> Finished;
        /// <summary>The summary was closed and the player can move again (e.g. the lecturer NPC comes back).</summary>
        public event Action ResultClosed;
        public bool IsRunning => _session != null && _session.State == ExamState.Running;
        static IEctsWallet Wallet => GameSession.Instance.Wallet;
        static Hud Hud => GameSession.Instance.Hud;

        void OnEnable() { if (player != null) player.Interacted += OnPlayerInteracted; }

        void OnDisable()
        {
            if (player != null) player.Interacted -= OnPlayerInteracted;
            // Don't leave the game frozen if the quest is removed while the summary is shown.
            if (_showingResult) Time.timeScale = _savedTimeScale;
            // Don't leave the countdown stuck on the HUD, which outlives this scene.
            // (When Play mode stops, the GameSession may already be gone.)
            if (GameSession.Instance != null) Hud.HideTask();
        }

        void Start()
        {
            // Students sit at their desks from the start, not only during the exam.
            SeatStudents();
            if (startOnPlay) StartExam();
        }

        // Creates the students if they aren't there yet; otherwise just clears any cheating marker.
        // The same students are reused before, during and after the exam.
        void SeatStudents()
        {
            if (classroom.Students.Count != config.studentCount)
            {
                classroom.Build(config.studentCount);
                return;
            }
            foreach (var student in classroom.Students) student.SetCheating(false);
        }

        // E pressed by the player: hits a student during the exam, closes the summary afterwards.
        void OnPlayerInteracted()
        {
            if (_showingResult) CloseResult();
            // The swing has a cooldown: pressing E during it neither swings nor hits anyone.
            else if (IsRunning && (ruler == null || ruler.TrySwing(player.Facing))) Intervene();
        }

        public void StartExam()
        {
            if (IsRunning) return;
            SeatStudents();
            _session = new ExamSession(config, new System.Random());
            _session.CheaterStarted += id => classroom.Get(id)?.SetCheating(true);
            _session.CheaterCaught += id => { var s = classroom.Get(id); s?.SetCheating(false); s?.PlayHit(); };
            _session.CheaterMissed += id => classroom.Get(id)?.SetCheating(false);
            _session.WrongHit += id => classroom.Get(id)?.PlayHit();
            _session.Finished += OnFinished;

            player.transform.position = classroomEntry.position;
            _session.Start();
        }

        void Update()
        {
            if (_showingResult || !IsRunning) return;

            _session.Tick(Time.deltaTime);
            // The tick may have just finished the exam; OnFinished has hidden the countdown then.
            if (IsRunning) ShowCountdown();
        }

        // Hits the closest student the player is actually facing.
        // Measured from the player's feet collider (the sprite centre is a whole body above the floor),
        // and a student only counts if he is within ~45 degrees of the facing direction.
        void Intervene()
        {
            var feet = player.GetComponent<Collider2D>();
            Vector2 origin = feet != null ? (Vector2)feet.bounds.center : (Vector2)player.transform.position;
            Student best = null;
            float bestDist = float.MaxValue;
            foreach (var col in Physics2D.OverlapCircleAll(origin, interventionRange))
            {
                var s = col.GetComponent<Student>();
                if (s == null) continue;

                Vector2 toStudent = col.ClosestPoint(origin) - origin;
                float d = toStudent.magnitude;
                if (d > 0.001f && Vector2.Dot(toStudent / d, player.Facing) < minFacingDot) continue;

                if (d < bestDist) { best = s; bestDist = d; }
            }
            _session.Intervene(best != null ? best.Id : (int?)null);
        }

        void OnFinished(ExamResult r)
        {
            Wallet.AddEcts(r.Ects);
            Hud.HideTask();
            // The summary freezes the whole game; E still works because Update keeps running.
            _savedInputEnabled = player.InputEnabled;
            _savedTimeScale = Time.timeScale;
            player.InputEnabled = false;
            Time.timeScale = 0f;
            _showingResult = true;
            ui.ShowResult($"Koniec egzaminu\nZdobyte ECTS: {HudFormat.FormatNumber(r.Ects)}\nPrzyłapani: {r.Caught}  Spóźnienia: {r.Missed}  Pomyłki: {r.WrongHits}\n\n[E] zamknij");
            Finished?.Invoke(r);
        }

        void CloseResult()
        {
            _showingResult = false;
            ui.HideResult();
            // Students stay seated after the exam; only the "!" of an unfinished cheater is cleared.
            SeatStudents();
            player.transform.position = classroomExit.position;
            player.InputEnabled = _savedInputEnabled;
            Time.timeScale = _savedTimeScale;
            _session = null;
            ResultClosed?.Invoke();
        }

        // Hourglass with the time left, and under it the faded ECTS badge with what is left of the pool.
        void ShowCountdown()
        {
            Hud.ShowTask(_session.TimeRemaining, Hud.EctsIcon, HudFormat.FormatNumber(_session.Pool.Current));
        }
    }
}
