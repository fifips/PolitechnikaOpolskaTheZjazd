using UnityEngine;

namespace TheZjazd.Dialogue
{
    /// <summary>
    /// Lives on the player. When E is pressed, picks the NPC the player is close to and facing,
    /// and opens its conversation. Only one NPC can respond at a time.
    /// </summary>
    [RequireComponent(typeof(PlayerControls))]
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] DialogueRunner dialogueRunner;
        [SerializeField] PlayerProgress playerProgress;
        // Same reach and facing rule as the ruler hit in the exam quest (ExamSupervisorQuest.Intervene).
        [SerializeField] float interactionRange = 1.2f;
        // 0.7 = the NPC must be within about 45 degrees of where the player is facing.
        [SerializeField] float minFacingDot = 0.7f;

        PlayerControls _player;
        Collider2D _feet;

        void Awake()
        {
            _player = GetComponent<PlayerControls>();
            _feet = GetComponent<Collider2D>();
        }

        void OnEnable() => _player.Interacted += OnInteracted;
        void OnDisable() => _player.Interacted -= OnInteracted;

        void OnInteracted()
        {
            // The runner handles E while the box is open, and the E press that closed it must not reopen it.
            if (dialogueRunner.IsOpen || dialogueRunner.ClosedThisFrame) return;

            var npc = FindTarget();
            // An NPC that appeared on this very frame (e.g. the lecturer after E closed the exam summary) is skipped.
            if (npc == null || npc.EnabledFrame == Time.frameCount) return;

            var conversation = npc.PickConversation(playerProgress.IsQuestDone);
            if (conversation == null) return;

            dialogueRunner.Open(npc, conversation, playerProgress.IsQuestDone);
        }

        // Closest NPC in range that the player faces, measured from the feet collider (the pivot is at the feet).
        Npc FindTarget()
        {
            Vector2 origin = _feet != null ? (Vector2)_feet.bounds.center : (Vector2)transform.position;
            Npc best = null;
            float bestDistance = float.MaxValue;

            foreach (var collider in Physics2D.OverlapCircleAll(origin, interactionRange))
            {
                var npc = collider.GetComponentInParent<Npc>();
                if (npc == null) continue;

                Vector2 toNpc = collider.ClosestPoint(origin) - origin;
                float distance = toNpc.magnitude;
                if (distance > 0.001f && Vector2.Dot(toNpc / distance, _player.Facing) < minFacingDot) continue;

                if (distance < bestDistance)
                {
                    best = npc;
                    bestDistance = distance;
                }
            }
            return best;
        }
    }
}
