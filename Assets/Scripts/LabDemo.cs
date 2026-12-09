using System.Collections;
using UnityEngine;

public sealed class LabDemo : MonoBehaviour
{
    [SerializeField] private Rigidbody ball;
    [SerializeField] private Rigidbody[] blocks;
    [SerializeField, Min(0f)] private float startingDelay = 1.25f;

    private Vector3 ballStart;
    private Quaternion ballRotation;
    private Vector3[] blockStarts;
    private Quaternion[] blockRotations;
    private Coroutine sequence;
    private bool released;
    private float releaseTime;
    private GUIStyle title;
    private GUIStyle subtitle;
    private GUIStyle status;
    private GUIStyle button;
    private Texture2D overlay;

    private void Awake()
    {
        ballStart = ball.position;
        ballRotation = ball.rotation;
        blockStarts = new Vector3[blocks.Length];
        blockRotations = new Quaternion[blocks.Length];
        for (int i = 0; i < blocks.Length; i++)
        {
            blockStarts[i] = blocks[i].position;
            blockRotations[i] = blocks[i].rotation;
        }
    }

    private void Start()
    {
        Restart(startingDelay);
    }

    private void Restart(float delay)
    {
        if (sequence != null)
            StopCoroutine(sequence);

        released = false;
        ball.isKinematic = false;
        ResetBody(ball, ballStart, ballRotation);
        ball.isKinematic = true;
        for (int i = 0; i < blocks.Length; i++)
            ResetBody(blocks[i], blockStarts[i], blockRotations[i]);

        Physics.SyncTransforms();
        sequence = StartCoroutine(ReleaseAfter(delay));
    }

    private static void ResetBody(Rigidbody body, Vector3 position, Quaternion rotation)
    {
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.position = position;
        body.rotation = rotation;
        body.Sleep();
    }

    private IEnumerator ReleaseAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        ball.isKinematic = false;
        ball.WakeUp();
        releaseTime = Time.time;
        released = true;
        sequence = null;
    }

    private void OnGUI()
    {
        if (overlay == null)
            CreateStyles();

        float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
        float width = Screen.width / scale;
        float height = Screen.height / scale;

        GUI.DrawTexture(new Rect(0, 0, width, 96), overlay);
        GUI.Label(new Rect(24, 12, width - 48, 40), "Task 2 / Physics Interaction", title);
        GUI.Label(new Rect(26, 58, width - 52, 22),
            "Gravity, collisions, friction and bounce", subtitle);

        GUI.DrawTexture(new Rect(0, height - 53, width, 53), overlay);
        string state = released
            ? $"Simulation   {Time.time - releaseTime:0.0}s"
            : "Preparing to release the ball";
        GUI.Label(new Rect(26, height - 43, width - 205, 32), state, status);
        if (GUI.Button(new Rect(width - 162, height - 42, 136, 31), "Replay physics", button))
            Restart(0.35f);

        GUI.matrix = previousMatrix;
    }

    private void CreateStyles()
    {
        overlay = new Texture2D(1, 1);
        overlay.SetPixel(0, 0, new Color(0.025f, 0.05f, 0.085f, 0.96f));
        overlay.Apply();
        title = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
        subtitle = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        subtitle.normal.textColor = new Color(0.70f, 0.81f, 0.90f);
        status = new GUIStyle(subtitle) { alignment = TextAnchor.MiddleLeft };
        button = new GUIStyle(GUI.skin.button) { fontSize = 14 };
    }

    private void OnDestroy()
    {
        if (overlay != null)
            Destroy(overlay);
    }
}
