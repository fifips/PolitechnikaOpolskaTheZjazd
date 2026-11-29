using TheZjazd.ExamSupervisor;
using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// Lecturer who offers the exam supervision quest (#11).
    /// Accept: records the quest, disappears and starts the exam. Decline: nothing happens.
    /// Comes back when the exam summary is closed; then the "already done" conversation plays.
    /// </summary>
    public class LecturerNpc : Npc
    {
        public const string ExamQuestId = "exam_supervision";
        const string AcceptAnswerId = "accept";

        [SerializeField] ExamSupervisorQuest examQuest;
        [SerializeField] PlayerProgress playerProgress;

        protected override void Awake()
        {
            base.Awake();
            // Subscribed in Awake (not OnEnable) so the lecturer hears the event while hidden.
            if (examQuest != null) examQuest.ResultClosed += OnExamResultClosed;
        }

        void OnDestroy()
        {
            if (examQuest != null) examQuest.ResultClosed -= OnExamResultClosed;
        }

        public override void OnAnswerChosen(string answerId)
        {
            if (answerId != AcceptAnswerId) return;

            playerProgress.MarkQuestDone(ExamQuestId);
            gameObject.SetActive(false);
            examQuest.StartExam();
        }

        void OnExamResultClosed()
        {
            gameObject.SetActive(true);
        }
    }
}
